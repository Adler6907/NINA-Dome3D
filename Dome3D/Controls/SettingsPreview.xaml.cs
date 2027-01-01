using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using NINA.Dome3D.Classes;
using NINA.Dome3D.TelescopeModel;
using ModelFiles = NINA.Dome3D.Classes.Model3D;

namespace NINA.Dome3D.Controls {
    // One instance per visible options template. Never create an Imaging VM
    // here: that would register equipment consumers and persist camera edits.
    public partial class SettingsPreview : UserControl {
        private readonly SettingsScene scene=new SettingsScene();
        private readonly DispatcherTimer refresh=new DispatcherTimer(DispatcherPriority.Background) {
            Interval=TimeSpan.FromMilliseconds(50)
        };
        private Dome3DPlugin plugin;
        private INotifyPropertyChanged domeSettings,site;
        private object profile;
        private TextBox edit;
        private Material compass;
        private bool? southern;
        private string lastError;

        public SettingsPreview() {
            InitializeComponent();
            SceneView.DataContext=scene;
            SceneView.SizeChanged+=(s,e)=>scene.Resize(e.NewSize.Width,e.NewSize.Height);
            refresh.Tick+=RenderPreview;
            Azimuth.ValueChanged+=(s,e)=>Queue();
            Shutter.SelectionChanged+=(s,e)=>Queue();
            ShowDome.Checked+=(s,e)=>Queue();
            ShowDome.Unchecked+=(s,e)=>{ PreviewTelescope.IsChecked=false; Queue(); };
            PreviewTelescope.Checked+=(s,e)=>Queue();
            PreviewTelescope.Unchecked+=(s,e)=>Queue();
            Loaded+=(s,e)=>Connect();
            DataContextChanged+=(s,e)=>Connect();
            IsVisibleChanged+=(s,e)=>Connect();
            Unloaded+=(s,e)=>Disconnect();
        }

        private void Connect() {
            var next=IsLoaded && IsVisible ? DataContext as Dome3DPlugin : null;
            if (ReferenceEquals(plugin,next)) return;
            Disconnect();
            plugin=next;
            if (plugin==null) return;
            plugin.PropertyChanged+=Changed;
            Queue();
        }

        private void Observe(ref INotifyPropertyChanged subscribed,object source) {
            var next=source as INotifyPropertyChanged;
            if (ReferenceEquals(next,subscribed)) return;
            if (subscribed!=null) subscribed.PropertyChanged-=Changed;
            subscribed=next;
            if (subscribed!=null) subscribed.PropertyChanged+=Changed;
        }

        private void Disconnect() {
            refresh.Stop();
            if (plugin!=null) plugin.PropertyChanged-=Changed;
            plugin=null;
            Observe(ref domeSettings,null);
            Observe(ref site,null);
            profile=null;
            edit=null;
            scene.Stop();
        }

        private void Changed(object sender,PropertyChangedEventArgs args) => Queue();
        private void Queue() {
            if (Dispatcher.HasShutdownStarted) return;
            if (!Dispatcher.CheckAccess()) {
                Dispatcher.BeginInvoke(new Action(Queue));
                return;
            }
            // Throttle, don't debounce: show intermediate values even during
            // a long drag without writing transient values to the N.I.N.A. profile.
            if (plugin!=null && !refresh.IsEnabled) refresh.Start();
        }

        internal void Edited(TextBox field) {
            var binding=field.GetBindingExpression(TextBox.TextProperty)?.ParentBinding;
            if (binding==null || (!(binding.Converter is DomeNumberConverter) &&
                !(binding.Path?.Path?.EndsWith("Hex",StringComparison.Ordinal) ?? false))) return;
            edit=field;
            Queue();
        }

        private void ToggleView(object sender,EventArgs args) {
            if (ShowDome.IsChecked==true) PreviewTelescope.IsChecked=PreviewTelescope.IsChecked!=true;
        }

        private void FitView(object sender,RoutedEventArgs e) {
            PreviewTelescope.IsChecked=false;
            scene.ResetView();
        }

        private void RenderPreview(object sender,EventArgs args) {
            refresh.Stop();
            if (plugin==null || !IsVisible || !IsLoaded) return;
            try {
                RenderOptions(plugin);
                lastError=null;
            } catch (Exception ex) {
                scene.ShowViews(Array.Empty<TelescopeView>());
                if (ex.Message!=lastError) NINA.Core.Utility.Logger.Error(ex);
                lastError=ex.Message;
                Note.Text=plugin.DomeText["Error"]+" · "+ex.Message;
            }
        }

        private void RenderOptions(Dome3DPlugin p) {
            var active=p.PreviewProfile;
            bool newProfile=!ReferenceEquals(active,profile);
            if (newProfile) {
                profile=active;
                edit=null;
            }
            var calibration=active?.DomeSettings;
            Observe(ref domeSettings,calibration);
            Observe(ref site,active?.AstrometrySettings);
            var text=p.DomeText;

            // Read only a valid pending edit. Enter, Escape, profile updates
            // and focus changes still use the original text-box bindings.
            var field=edit;
            var bound=field?.GetBindingExpression(TextBox.TextProperty);
            string key=field!=null && field.IsVisible && field.DataContext==p &&
                (field.IsKeyboardFocusWithin || bound?.IsDirty==true || System.Windows.Input.Mouse.LeftButton==System.Windows.Input.MouseButtonState.Pressed)
                ? bound?.ParentBinding.Path?.Path : null;
            double Number(string name,double saved,double lo,double hi,bool auto=false) {
                if (key==name && DomeNumberConverter.TryNumber(field.Text,text.Culture,out var n)
                    && ((n>=lo && n<=hi) || (auto && n==0))) return n;
                if (auto && saved==0) return 0;
                return double.IsFinite(saved) ? Math.Clamp(saved,lo,hi) : lo;
            }
            Color Paint(string name,Color saved) {
                if (key!=name) return saved;
                var hex=field.Text.Trim();
                if (hex.StartsWith("#",StringComparison.Ordinal)) hex=hex.Substring(1);
                if (hex.Length!=6 || !uint.TryParse(hex,NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out uint rgb)) return saved;
                return Color.FromRgb((byte)(rgb>>16),(byte)((rgb>>8)&255),(byte)(rgb&255));
            }

            double lat=active?.AstrometrySettings?.Latitude ?? double.NaN;
            if (!double.IsFinite(lat) || Math.Abs(lat)>90) lat=51;
            bool south=lat<0;
            double radius=calibration?.DomeRadius_mm ?? double.NaN;
            bool exampleRadius=!double.IsFinite(radius) || radius<=0 || radius>50000;
            if (exampleRadius) radius=1400;
            bool rollOff=p.DomeRollOffRoof;
            double wall=rollOff ? Number(nameof(p.DomeRoofWall),p.DomeRoofWall,100,10000)
                : Number(nameof(p.DomeWallHeight),p.DomeWallHeight,100,10000);
            RoofSettings? roof=null;
            if (rollOff) {
                roof=new RoofSettings(Number(nameof(p.DomeRoofLength),p.DomeRoofLength,1000,20000),
                Number(nameof(p.DomeRoofWidth),p.DomeRoofWidth,1000,20000),
                wall,p.DomeRoofForm,
                Number(nameof(p.DomeRoofPitch),p.DomeRoofPitch,0,60),
                Number(nameof(p.DomeRoofSide),p.DomeRoofSide,0,3000),
                Number(nameof(p.DomeRoofOverhang),p.DomeRoofOverhang,0,1000),
                Number(nameof(p.DomeRoofThickness),p.DomeRoofThickness,20,500),
                p.DomeRoofTurned,
                p.DomeRoofReversed,
                Number(nameof(p.DomeRoofAzimuth),p.DomeRoofAzimuth,0,360),
                Number(nameof(p.DomeRoofTravel),p.DomeRoofTravel,0,20000),
                p.DomeRoofTrack,
                Number(nameof(p.DomeRoofTrackLength),p.DomeRoofTrackLength,0,20000),
                (int)Math.Round(Number(nameof(p.DomeRoofPosts),p.DomeRoofPosts,0,10)),
                Number(nameof(p.DomeRoofBeam),p.DomeRoofBeam,40,400),
                Paint(nameof(p.DomeRoofHex),p.DomeRoofColor),
                Number(nameof(p.DomeRoofPierAlong),p.DomeRoofPierAlong,-10000,10000),
                Number(nameof(p.DomeRoofPierAcross),p.DomeRoofPierAcross,-10000,10000));
                // The building replaces the dome radius of the profile.
                exampleRadius=false;
                radius=roof.Value.Reach;
            }
            double slit=Number(nameof(p.DomeSlitWidth),p.DomeSlitWidth,50,10000);
            bool invalidSlit=slit>=2*radius*Math.Cos(.012);
            if (invalidSlit) slit=Math.Min(700,radius);
            double end=Number(nameof(p.DomeSlitEnd),p.DomeSlitEnd,-85,85);
            double bottom=rollOff ? 0 : Number(nameof(p.DomeSlitBottom),p.DomeSlitBottom,0,3000);
            double maxBottom=DomeScene.MaxSlitBottom(radius,slit,end);
            var appearance=new DomeAppearance(wall,slit,end,
                Number(nameof(p.DomeWallOpacity),p.DomeWallOpacity,0,100),
                Number(nameof(p.DomeOpacity),p.DomeOpacity,0,100),
                Number(nameof(p.DomeShutterOpacity),p.DomeShutterOpacity,0,100),
                p.DomeShowCardinals,p.DomeShowAzimuthTicks,south,
                Paint(nameof(p.DomeObservatoryHex),p.DomeObservatoryColor),p.DomeWallFontFamily,
                Number(nameof(p.DomeWallLetterHeight),p.DomeWallLetterHeight,DomeWallTypography.MinHeight,DomeWallTypography.MaxHeight),
                Math.Min(bottom,maxBottom));

            PreviewMountGeometry? m=null;
            if (calibration!=null && !exampleRadius) {
                var mount=PreviewMountGeometry.Read(calibration,wall,south);
                if (mount.IsValid(radius)) m=mount;
            }
            double rise=Number(nameof(p.DomeMountRise),p.DomeMountRise,260,650);
            double requested=Number(nameof(p.DomePierHeight),p.DomePierHeight,300,5000,true);
            double polar=p.DomePolarAuto ? Math.Abs(lat) : Number(nameof(p.DomePolarAltitude),p.DomePolarAltitude,0,90);
            double tilt=-polar+Number(nameof(p.ZOffset),p.ZOffset,double.MinValue,double.MaxValue)%360;
            double arm=p.DomeBentPier ? Number(nameof(p.DomePierArm),p.DomePierArm,300,3000) : 0;
            var layout=PreviewMountGeometry.Place(m,requested,rise,tilt,arm);
            if (roof.HasValue) layout.Pivot+=roof.Value.PierShift(south);
            SideTube? side=null;
            if (p.DomeSideBySide)
                side=SideTube.Place(ModelFiles.GetModelFile(p.DomeOta2Style),
                    Paint(nameof(p.DomeOta2Hex),p.DomeOta2Color),
                    Number(nameof(p.DomeOta2Length),p.DomeOta2Length,0,10000),
                    Number(nameof(p.DomeOta2Diameter),p.DomeOta2Diameter,0,10000),
                    Number(nameof(p.DomeOta2Camera),p.DomeOta2Camera,40,220),
                    Number(nameof(p.DomeOtaOffset),p.DomeOtaOffset,0,2000),
                    Number(nameof(p.DomeOta2Offset),p.DomeOta2Offset,0,2000),p.DomeSideSwap,
                    Number(nameof(p.DomeOta2Shift),p.DomeOta2Shift,-1000,1000),
                    Number(nameof(p.DomeOta2Train),p.DomeOta2Train,100,2000),
                    Number(nameof(p.DomeOta2TrainAngle),p.DomeOta2TrainAngle,0,360));
            PiggyTube? piggy=null;
            if (p.DomePiggyback)
                piggy=new PiggyTube(ModelFiles.GetModelFile(p.DomePiggyStyle),
                    Paint(nameof(p.DomePiggyHex),p.DomePiggyColor),
                    Number(nameof(p.DomePiggyLength),p.DomePiggyLength,0,10000),
                    Number(nameof(p.DomePiggyDiameter),p.DomePiggyDiameter,0,10000),
                    Number(nameof(p.DomePiggyCamera),p.DomePiggyCamera,40,220),
                    Number(nameof(p.DomePiggyShift),p.DomePiggyShift,-1000,1000),
                    Number(nameof(p.DomePiggyTrain),p.DomePiggyTrain,100,2000),p.DomePiggyOnSecond,
                    Number(nameof(p.DomePiggyAngle),p.DomePiggyAngle,0,360),
                    Number(nameof(p.DomePiggyTrainAngle),p.DomePiggyTrainAngle,0,360));
            var rig=new RigSettings(layout.Height,
                Number(nameof(p.DomePierTop),p.DomePierTop,240,600),
                Number(nameof(p.DomePierFoot),p.DomePierFoot,240,2000,true),rise,
                Number(nameof(p.DomeCameraDiameter),p.DomeCameraDiameter,40,220),
                Number(nameof(p.DomeOtaLength),p.DomeOtaLength,0,10000),
                Number(nameof(p.DomeOtaDiameter),p.DomeOtaDiameter,0,10000),
                layout.Axis,layout.Lateral,tilt,Paint(nameof(p.DomeTubeHex),p.ModelColor),
                Paint(nameof(p.DomePierHex),p.DomePierColor),ModelFiles.GetModelFile(p.OTAStyle),
                arm,Number(nameof(p.DomePierArmWidth),p.DomePierArmWidth,160,600),p.DomeRoundPier,side,
                Number(nameof(p.DomeOtaShift),p.DomeOtaShift,-1000,1000),
                Number(nameof(p.DomeTrainLength),p.DomeTrainLength,100,2000),piggy,
                Number(nameof(p.DomeTrainAngle),p.DomeTrainAngle,0,360));
            double x=-52+Number(nameof(p.XOffset),p.XOffset,double.MinValue,double.MaxValue)%360;
            double y=45+Number(nameof(p.YOffset),p.YOffset,double.MinValue,double.MaxValue)%360;
            if (p.DomeShowGroundCompass && (compass==null || southern!=south)) {
                compass=HelixToolkit.Wpf.MaterialHelper.CreateImageMaterial(ModelFiles.GetCompassFile(south),100);
                southern=south;
            }

            bool show=ShowDome.IsChecked==true;
            string state=Shutter.SelectedIndex switch { 1=>"Open", 2=>"Opening", 3=>"Closing", 4=>"Error", _=>"Closed" };
            double az=Azimuth.Value;
            Azimuth.IsEnabled=!rollOff;
            EnclosureLabel.Text=text[rollOff ? "RollOffRoof" : "Dome"];
            string status=show && p.DomeShowStatus ? rollOff ? text["RollOffRoof"]+" "+text[state] :
                text["Dome"]+" "+az.ToString("F1",text.Culture)+"°  |  "+text["Shutter"]+" "+text[state] : "";
            scene.Apply(rig,layout.Pivot,x,y,appearance,rollOff ? Math.Min(roof.Value.Length,roof.Value.Width)/2 : radius,show,az,"Shutter"+state,
                p.DomeShowGroundCompass ? compass : null,status,roof,p.DomeFrontFade);
            if (PreviewTelescope.IsChecked==true && scene.Enclosure!=null) {
                // A piggyback tube may be the second optical axis.
                (double Aperture,bool Estimated,double Field) ReadOptics(OpticalAxis axis,int i) {
                    int index=i==1 && !side.HasValue ? 2 : i;
                    double aperture=index switch {
                        0=>Number(nameof(p.DomeAperture),p.DomeAperture,0,3000),
                        1=>Number(nameof(p.DomeOta2Aperture),p.DomeOta2Aperture,0,3000),
                        _=>Number(nameof(p.DomePiggyAperture),p.DomePiggyAperture,0,3000)
                    };
                    double degrees=index switch {
                        0=>Number(nameof(p.DomeField),p.DomeField,0,60),
                        1=>Number(nameof(p.DomeOta2Field),p.DomeOta2Field,0,60),
                        _=>Number(nameof(p.DomePiggyField),p.DomePiggyField,0,60)
                    };
                    return DomeModelVM.ResolveOptics(index,axis.Diameter,aperture,degrees,active);
                }
                scene.ShowViews(TelescopeViewRenderer.Build(scene.Enclosure,scene.Axes,side.HasValue,
                    scene.MountTranslation,scene.XAxis,scene.YAxis,scene.RigTilt,scene.Axes.Select(ReadOptics).ToArray(),
                    text.Culture,label=>text[label]));
            } else {
                scene.ShowViews(Array.Empty<TelescopeView>());
            }
            if (newProfile) scene.ResetView();

            double foot=EquipmentScene.BaseWidth(rig);
            string Mm(double value) => value.ToString("0.#",text.Culture)+" mm";
            Note.Text=(rollOff
                ? text.ClearOpening(roof.Value.ClearOpening,roof.Value.ClearPercent)
                : text["Radius"]+" "+Mm(radius)+(exampleRadius ? " ("+text["Default"]+")" : ""))+
                "   ·   "+text["PierHeight"]+" "+Mm(rig.Height)+"   ·   "+text["PierFoot"]+" "+Mm(foot);
            if (arm>0) Note.Text+="   ·   "+text["PivotHeight"]+" "+Mm(layout.Pivot.Z);
            if (side.HasValue) {
                double gap=scene.TubeGap(rig);
                Note.Text+="   ·   "+(gap<0 ? text.InvalidField("TubeGap") : text["TubeGap"])+" "+Mm(gap);
            }
            if (rollOff && roof.Value.Track && roof.Value.Outrigger<roof.Value.Travel)
                Note.Text+="   ·   "+text["RoofTrackLength"]+" < "+text["RoofTravel"];
            if (rollOff && !roof.Value.ContainsPierCentre(layout.Pivot,rig,south))
                Note.Text+="   ·   "+text.InvalidField("RoofPierAlong")+" / "+text["RoofPierAcross"];
            if (!rollOff && invalidSlit && show) Note.Text+="   ·   "+text.InvalidField("SlitWidth")+" → "+Mm(slit);
            if (!rollOff && bottom>maxBottom)
                Note.Text+="   ·   "+text.InvalidField("SlitBottom")+" → "+Mm(maxBottom);
            if (!exampleRadius && !m.HasValue) Note.Text+="   ·   "+text.InvalidField("Geometry");
        }
    }
}
