// Independent scene for the options tab. The same HelixViewport3D bindings,
// equipment, compass, dome and transforms are used in Imaging.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using NINA.Dome3D.TelescopeModel;
using System.Linq;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal sealed class SettingsScene : INotifyPropertyChanged {
        private readonly EquipmentScene equipment=new EquipmentScene();
        private RigSettings? built;
        private EnclosureScene dome;
        private Material compass;
        private double compassRadius;
        private bool fit=true;
        private double aspect=1;
        private Point3D position=new Point3D(-2100,-3850,2500);
        private Vector3D look=new Vector3D(2100,3850,-1200);
        private Vector3D up=new Vector3D(0,0,1);

        public event PropertyChangedEventHandler PropertyChanged;
        private void Notify(string name) => PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
        internal EnclosureScene Enclosure => DomeModel == null ? null : dome;
        internal IReadOnlyList<OpticalAxis> Axes => equipment.Axes;
        public IReadOnlyList<TelescopeView> TelescopeViews { get; private set; } = Array.Empty<TelescopeView>();
        internal void ShowViews(IReadOnlyList<TelescopeView> views) {
            if (views.Count == 0 && TelescopeViews.Count == 0) return;
            TelescopeViews = views;
            Notify(nameof(TelescopeViews));
        }

        public string Name => "";
        public bool CameraVis => false;
        public Model3DGroup SupportModel { get; private set; }
        public Model3DGroup DriveModel { get; private set; }
        public Model3DGroup Model { get; private set; }
        public Model3DGroup DomeModel { get; private set; }
        public GeometryModel3D DomeGroundCompass { get; private set; }
        public string DomeStatusText { get; private set; }="";
        public Vector3D MountTranslation { get; private set; }
        public double GroundZ { get; private set; }
        public double XAxis { get; private set; }
        public double YAxis { get; private set; }
        public double RigTilt { get; private set; }

        // Helix writes the camera back through two-way WPF bindings. Orbit and
        // zoom are private to this control and survive all subsequent edits.
        public Point3D Position {
            get => position;
            set { if (position!=value) { position=value; fit=false; dome?.ViewFrom(value); } }
        }
        public Vector3D LookDirection {
            get => look;
            set { if (look!=value) { look=value; fit=false; } }
        }
        public Vector3D UpDirection {
            get => up;
            set { if (up!=value) { up=value; fit=false; } }
        }

        internal void Resize(double w,double h) {
            if (w<=1 || h<=1 || !double.IsFinite(w/h)) return;
            aspect=w/h;
            Frame();
        }

        internal void ResetView() { fit=true; Frame(); }
        internal double TubeGap(RigSettings settings) => equipment.TubeGap(settings);
        internal void Stop() => dome?.StopBlink();

        internal void Apply(RigSettings settings,Vector3D pivot,double x,double y,
                DomeAppearance appearance,double radius,bool visible,double azimuth,string shutter,
                Material rose,string status,RoofSettings? roof=null,double fade=0) {
            if (built!=settings) {
                var parts=equipment.Build(settings);
                SupportModel=parts.Stand;
                DriveModel=parts.Drive;
                Model=parts.Tube;
                built=settings;
                Notify(nameof(SupportModel)); Notify(nameof(DriveModel)); Notify(nameof(Model));
            }
            if (MountTranslation!=pivot) { MountTranslation=pivot; Notify(nameof(MountTranslation)); }
            double ground=0;
            if (GroundZ!=ground) { GroundZ=ground; Notify(nameof(GroundZ)); }
            if (RigTilt!=settings.Tilt) { RigTilt=settings.Tilt; Notify(nameof(RigTilt)); }
            if (XAxis!=x) { XAxis=x; Notify(nameof(XAxis)); }
            if (YAxis!=y) { YAxis=y; Notify(nameof(YAxis)); }

            if (rose!=compass || compassRadius!=radius) {
                DomeGroundCompass=CompassDisc.Create(rose,radius);
                compassRadius=radius;
                compass=rose;
                Notify(nameof(DomeGroundCompass));
            }
            if (visible) {
                bool current=dome!=null && dome.Appearance==appearance && (roof.HasValue
                    ? dome is RoofScene building && building.Settings==roof.Value
                    : dome is DomeScene round && round.Radius==radius);
                if (!current) {
                    Stop();
                    dome=roof.HasValue ? new RoofScene(roof.Value,appearance) : new DomeScene(radius,appearance);
                    dome.ViewFrom(position);
                }
                dome.Fade=fade;
                dome.Update(azimuth,shutter);
            } else {
                Stop();
                ShowViews(Array.Empty<TelescopeView>());
            }
            var next=visible ? dome.Model : null;
            if (DomeModel!=next) { DomeModel=next; Notify(nameof(DomeModel)); }
            if (DomeStatusText!=status) { DomeStatusText=status; Notify(nameof(DomeStatusText)); }
            Frame();
        }

        private Rect3D Bounds(Model3DGroup part,bool ra,bool dec) {
            var transform=Matrix3D.Identity;
            if (dec) transform.Rotate(new Quaternion(new Vector3D(0,0,1),XAxis));
            if (ra) {
                transform.Rotate(new Quaternion(new Vector3D(0,1,0),YAxis));
                transform.Rotate(new Quaternion(new Vector3D(1,0,0),RigTilt));
            }
            transform.Translate(MountTranslation);
            return new MatrixTransform3D(transform).TransformBounds(part.Bounds);
        }

        // Support points in camera space account for WPF's horizontal field of
        // view. Ignore the 5 m grid so the actual equipment fills the viewport.
        private void Frame() {
            if (!fit || !built.HasValue) return;
            Rect3D[] parts={Bounds(SupportModel,false,false),Bounds(DriveModel,true,false),Bounds(Model,true,true)};
            var box=parts[0];
            box.Union(parts[1]); box.Union(parts[2]);
            var outline=DomeModel==null ? Array.Empty<Point3D>() : dome.Outline().ToArray();
            foreach (var p in outline) box.Union(p);
            var center=new Point3D(box.X+box.SizeX/2,box.Y+box.SizeY/2,box.Z+box.SizeZ/2);
            var back=new Vector3D(-.49,-.86,.28);
            back.Normalize();
            var right=Vector3D.CrossProduct(new Vector3D(0,0,1),back);
            right.Normalize();
            var vertical=Vector3D.CrossProduct(back,right);
            double east=double.NegativeInfinity, west=east, north=east, south=east;
            double k=Math.Sqrt(3);
            void Include(Point3D p) {
                Vector3D d=p-center;
                double lateral=Vector3D.DotProduct(d,right)*k;
                double height=Vector3D.DotProduct(d,vertical)*k*aspect;
                double z=Vector3D.DotProduct(d,back);
                east=Math.Max(east,z+lateral);
                west=Math.Max(west,z-lateral);
                north=Math.Max(north,z+height);
                south=Math.Max(south,z-height);
            }
            foreach (var b in parts) {
                for (int i=0;i<8;i++) Include(new Point3D(
                    b.X+((i&1)==0?0:b.SizeX), b.Y+((i&2)==0?0:b.SizeY), b.Z+((i&4)==0?0:b.SizeZ)));
            }
            foreach (var p in outline) Include(p);
            // Centre the projected bounds, including the near edge of the floor.
            center+=right*((east-west)/(2*k))+vertical*((north-south)/(2*k*aspect));
            double distance=Math.Max(100,Math.Max(east+west,north+south)*.5);
            var dest=center+back*(distance*1.10);
            if (dest==position && look==center-dest && up==vertical) return;
            position=dest;
            look=center-dest;
            up=vertical;
            dome?.ViewFrom(position);
            Notify(nameof(Position)); Notify(nameof(LookDirection)); Notify(nameof(UpDirection));
        }
    }
}
