// What a telescope sees of the dome or roof. Rays start at the real mirror or
// lens and pass through the drawn enclosure. Visual aid, not a clearance model.
using System;
using System.Linq;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal sealed class ApertureView {
        internal const int Size=96;
        // Blue, green, red. The sky and one colour for each obstacle.
        internal static readonly (byte B,byte G,byte R)[] Colors={(92,58,24),(168,120,150),(40,150,240),(60,60,225)};
        private const int Corners=8;

        // Bgra32, Size x Size. The visible part is the inscribed circle.
        internal byte[] Pixels { get; }=new byte[Size*Size*4];
        // Unobstructed share of the aperture for a star at the image centre
        // and at the worst place on the edge of the field, 0 to 1.
        internal double Centre { get; private set; }
        internal double Corner { get; private set; }
        internal bool[] Blocked { get; }=new bool[4];

        // Local point or direction of the telescope in the scene, with the same
        // order of rotations as the viewport: DEC, RA, polar altitude.
        internal static (double X,double Y,double Z) Turn(double x,double y,double z,double dec,double ra,double tilt) {
            double a=dec*Math.PI/180, b=ra*Math.PI/180, c=tilt*Math.PI/180;
            (x,y)=(x*Math.Cos(a)-y*Math.Sin(a),x*Math.Sin(a)+y*Math.Cos(a));
            (x,z)=(x*Math.Cos(b)+z*Math.Sin(b),z*Math.Cos(b)-x*Math.Sin(b));
            (y,z)=(y*Math.Cos(c)-z*Math.Sin(c),y*Math.Sin(c)+z*Math.Cos(c));
            return (x,y,z);
        }

        // Field is the diagonal of the camera image in degrees. Its circle
        // covers the corners at every camera rotation. Up in the picture is
        // towards the zenith, as seen from behind the telescope.
        internal static ApertureView Render(EnclosureScene scene,OpticalAxis axis,Vector3D pivot,
                double dec,double ra,double tilt,double aperture,double field) {
            var view=new ApertureView();
            var (cx,cy,cz)=Turn(axis.X,axis.Pupil,axis.Z,dec,ra,tilt);
            cx+=pivot.X; cy+=pivot.Y; cz+=pivot.Z;
            var (fx,fy,fz)=Turn(0,-1,0,dec,ra,tilt);
            // Right is horizontal. Close to the zenith the saddle defines it.
            double rx=fy, ry=-fx, rz=0, length=Math.Sqrt(rx*rx+ry*ry);
            if (length<1e-6) (rx,ry,rz)=Turn(-1,0,0,dec,ra,tilt);
            else { rx/=length; ry/=length; }
            double ux=ry*fz-rz*fy, uy=rz*fx-rx*fz, uz=rx*fy-ry*fx;

            // The image centre and points around the edge of the field.
            int count=field>0 ? Corners+1 : 1;
            double slope=Math.Tan(Math.Min(field,170)/2*Math.PI/180);
            var rays=new Vector3D[count];
            for (int i=0;i<count;i++) {
                double a=2*Math.PI*i/Corners, r=i==0 ? 0 : slope*Math.Cos(a), u=i==0 ? 0 : slope*Math.Sin(a);
                rays[i]=new Vector3D(fx+r*rx+u*ux,fy+r*ry+u*uy,fz+r*rz+u*uz);
            }
            var open=new int[count];
            int total=0;
            var hits=new int[4];
            for (int row=0;row<Size;row++) {
                for (int col=0;col<Size;col++) {
                    double x=(2*col+1.0)/Size-1, y=1-(2*row+1.0)/Size, r2=x*x+y*y;
                    // One pixel beyond the edge, for a smooth clip.
                    if (r2>1.05) continue;
                    double px=x*aperture/2, py=y*aperture/2;
                    var p=new Point3D(cx+px*rx+py*ux,cy+px*ry+py*uy,cz+px*rz+py*uz);
                    Array.Clear(hits);
                    if (r2<=1) total++;
                    for (int i=0;i<count;i++) {
                        int hit=(int)scene.Meet(p,rays[i]);
                        hits[hit]++;
                        if (r2>1) continue;
                        if (hit==0) open[i]++;
                        else view.Blocked[hit]=true;
                    }
                    // Partly blocked for the image: mix the colours.
                    double blue=0, green=0, red=0;
                    for (int i=0;i<4;i++) {
                        blue+=hits[i]*Colors[i].B; green+=hits[i]*Colors[i].G; red+=hits[i]*Colors[i].R;
                    }
                    int k=(row*Size+col)*4;
                    view.Pixels[k]=(byte)(blue/count);
                    view.Pixels[k+1]=(byte)(green/count);
                    view.Pixels[k+2]=(byte)(red/count);
                    view.Pixels[k+3]=255;
                }
            }
            view.Centre=open[0]/(double)total;
            view.Corner=open.Min()/(double)total;
            return view;
        }

        // Diagonal of the camera image. NaN if a value is missing.
        internal static double Field(double width,double height,double pixel,double focalLength) =>
            width>0 && height>0 && pixel>0 && focalLength>0 && double.IsFinite(focalLength)
                ? 2*Math.Atan(Math.Sqrt(width*width+height*height)*pixel/2000/focalLength)*180/Math.PI : double.NaN;
    }
}
