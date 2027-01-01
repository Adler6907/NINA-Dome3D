using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;

namespace NINA.Dome3D.TelescopeModel {
    public sealed record ObstacleLabel(string Text, Brush Brush);

    public sealed record TelescopeView(string Name, ImageSource Image, string Light, string Optics,
        Brush Ring, IReadOnlyList<ObstacleLabel> Obstacles);

    // Purely visual. Both scenes supply their own axes, shutter state and pose.
    internal static class TelescopeViewRenderer {
        internal static IReadOnlyList<TelescopeView> Build(EnclosureScene scene,IReadOnlyList<OpticalAxis> axes,
                bool hasSide,Vector3D pivot,double dec,double ra,double tilt,
                (double Aperture,bool Estimated,double Field)[] optics,CultureInfo culture,Func<string,string> text) {
            var views=new List<TelescopeView>();
            for (int i=0;i<axes.Count;i++) {
                var (aperture,estimated,field)=optics[i];
                var view=ApertureView.Render(scene,axes[i],pivot,dec,ra,tilt,aperture,field);
                var image=BitmapSource.Create(ApertureView.Size,ApertureView.Size,96,96,PixelFormats.Bgra32,null,view.Pixels,ApertureView.Size*4);
                image.Freeze();
                // Never round a small obstruction up to 100 %.
                string Percent(double part) => Math.Floor(part*100+1e-9).ToString("0",culture)+" %";
                string light=text("ImageCentre")+" "+Percent(view.Centre);
                if (field>0) light+="  ·  "+text("ImageCorner")+" "+Percent(view.Corner);
                if (scene.Symbolic) light+=" ("+text("Symbolic")+")";
                string size=(estimated ? "≈ " : "")+aperture.ToString("0",culture)+" mm";
                if (field>0) size+="  ·  "+field.ToString("0.0#",culture)+"°";
                var names=new[]{"","Wall",scene is RoofScene ? "RollOffRoof" : "Dome","Shutter"};
                var found=Enumerable.Range(1,3).Where(k=>view.Blocked[k])
                    .Select(k=>new ObstacleLabel(text(names[k]),Solid(k))).ToArray();
                // The third axis is the piggyback one, also without a second telescope.
                string name=i==0 ? "MainTelescope" : i==1 && hasSide ? "SecondTube" : "Piggyback";
                views.Add(new TelescopeView(text(name),image,light,size,
                    found.Length==0 ? ClearRing : found[0].Brush,found));
            }
            return views;
        }

        private static readonly Brush ClearRing=Frozen(Color.FromRgb(90,200,120));
        private static Brush Frozen(Color color) {
            var brush=new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
        private static Brush Solid(int obstacle) {
            var c=ApertureView.Colors[obstacle];
            return Frozen(Color.FromRgb(c.R,c.G,c.B));
        }
    }
}
