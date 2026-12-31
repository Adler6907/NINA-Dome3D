// Optional view through each telescope onto the dome or roof, below the scene.
// Reads the camera and optics of the active profile. No equipment commands.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NINA.Core.Utility;
using NINA.Dome3D.Classes;
using NINA.Equipment.Interfaces.Mediator;

namespace NINA.Dome3D.TelescopeModel {
    public sealed record ObstacleLabel(string Text, Brush Brush);

    public sealed record TelescopeView(string Name, ImageSource Image, string Light, string Optics,
        Brush Ring, IReadOnlyList<ObstacleLabel> Obstacles);

    public partial class DomeModelVM {
        private readonly ICameraMediator _cameraMediator;
        private bool _hasTelescopePosition;
        private object _viewState;

        public IReadOnlyList<TelescopeView> TelescopeViews { get; private set; } = Array.Empty<TelescopeView>();
        public string TelescopeViewLabel => LocalText["TelescopeView"];
        public bool ShowTelescopeView {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeTelescopeView, false);
            set {
                if (value == ShowTelescopeView) return;
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeTelescopeView, value);
                RaisePropertyChanged(nameof(ShowTelescopeView));
                UpdateViews();
            }
        }

        // Aperture and field in millimetres and degrees. Estimated marks a
        // tube diameter used in place of an unknown aperture.
        private (double Aperture,bool Estimated,double Field) ReadOptics(int index,double drawn) {
            string aperture=index switch { 0=>DomePreviewOptions.DomeAperture, 1=>DomePreviewOptions.DomeOta2Aperture, _=>DomePreviewOptions.DomePiggyAperture };
            string field=index switch { 0=>DomePreviewOptions.DomeField, 1=>DomePreviewOptions.DomeOta2Field, _=>DomePreviewOptions.DomePiggyField };
            double mm=PreviewValue(aperture,0,0,3000), degrees=PreviewValue(field,0,0,60);
            if (index==0 && (mm<=0 || degrees<=0)) {
                var profile=_profileService.ActiveProfile;
                double focal=profile?.TelescopeSettings?.FocalLength ?? double.NaN;
                double ratio=profile?.TelescopeSettings?.FocalRatio ?? double.NaN;
                if (mm<=0 && focal>0 && ratio>0 && double.IsFinite(focal/ratio)) mm=focal/ratio;
                if (degrees<=0) {
                    // The connected camera, otherwise its last size in the framing assistant.
                    var camera=_cameraMediator?.GetInfo();
                    double pixel=profile?.CameraSettings?.PixelSize ?? double.NaN;
                    if (camera?.Connected==true && camera.PixelSize>0) pixel=camera.PixelSize;
                    degrees=camera?.Connected==true && camera.XSize>0
                        ? ApertureView.Field(camera.XSize,camera.YSize,pixel,focal)
                        : ApertureView.Field(profile?.FramingAssistantSettings?.CameraWidth ?? 0,
                            profile?.FramingAssistantSettings?.CameraHeight ?? 0,pixel,focal);
                }
            }
            if (!(degrees>0)) degrees=0;
            return mm>0 ? (mm,false,degrees) : (drawn,true,degrees);
        }

        // Called on the WPF dispatcher after the equipment or the dome changed.
        private void UpdateViews() {
            if (_domeDisposed) return;
            try {
                var scene=_domeScene;
                bool show=ShowTelescopeView && scene != null && _hasTelescopePosition &&
                    _mountCalibration.HasValue && _shown.HasValue;
                if (!show) {
                    _viewState=null;
                    ShowViews(Array.Empty<TelescopeView>());
                    return;
                }
                var t=LocalText;
                var axes=_equipment.Axes;
                var optics=axes.Select((a,i)=>ReadOptics(i==1 && !_shown.Value.Side.HasValue ? 2 : i,a.Diameter)).ToArray();
                // Tracking moves the axes slowly. Skip changes nobody could see.
                double dec=Math.Round(XAxis,2), ra=Math.Round(YAxis,2);
                var state=(scene,scene.State,dec,ra,RigTilt,MountTranslation,_shown,t.Culture.Name,string.Join("|",optics));
                if (state.Equals(_viewState)) return;
                var views=new List<TelescopeView>();
                for (int i=0;i<axes.Count;i++) {
                    var (aperture,estimated,field)=optics[i];
                    var view=ApertureView.Render(scene,axes[i],MountTranslation,dec,ra,RigTilt,aperture,field);
                    var image=BitmapSource.Create(ApertureView.Size,ApertureView.Size,96,96,PixelFormats.Bgra32,null,view.Pixels,ApertureView.Size*4);
                    image.Freeze();
                    // Never round a small obstruction up to 100 %.
                    string Percent(double part) => Math.Floor(part*100+1e-9).ToString("0",t.Culture)+" %";
                    string light=t["ImageCentre"]+" "+Percent(view.Centre);
                    if (field>0) light+="  ·  "+t["ImageCorner"]+" "+Percent(view.Corner);
                    if (scene.Symbolic) light+=" ("+t["Symbolic"]+")";
                    string size=(estimated ? "≈ " : "")+aperture.ToString("0",t.Culture)+" mm";
                    if (field>0) size+="  ·  "+field.ToString("0.0#",t.Culture)+"°";
                    var names=new[]{"","Wall",scene is RoofScene ? "RollOffRoof" : "Dome","Shutter"};
                    var found=Enumerable.Range(1,3).Where(k=>view.Blocked[k])
                        .Select(k=>new ObstacleLabel(t[names[k]],Solid(k))).ToArray();
                    // The third axis is the piggyback one, also without a second telescope.
                    string name=i==0 ? "MainTelescope" : i==1 && _shown.Value.Side.HasValue ? "SecondTube" : "Piggyback";
                    views.Add(new TelescopeView(t[name],image,light,size,
                        found.Length==0 ? ClearRing : found[0].Brush,found));
                }
                ShowViews(views);
                _viewState=state;
            } catch (Exception ex) {
                // Retry a failed refresh even if the mount is still parked.
                _viewState=null;
                Logger.Error(ex);
                ShowViews(Array.Empty<TelescopeView>());
            }
        }

        private void ShowViews(IReadOnlyList<TelescopeView> views) {
            if (views.Count==0 && TelescopeViews.Count==0) return;
            TelescopeViews=views;
            RaisePropertyChanged(nameof(TelescopeViews));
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
