// Optional view through each telescope onto the dome or roof.
// Reads the camera and optics of the active profile. No equipment commands.
using System;
using System.Collections.Generic;
using System.Linq;
using NINA.Profile;
using NINA.Profile.Interfaces;
using NINA.Core.Utility;
using NINA.Dome3D.Classes;
using NINA.Equipment.Interfaces.Mediator;

namespace NINA.Dome3D.TelescopeModel {
    public partial class DomeModelVM {
        private readonly ICameraMediator _cameraMediator;
        private bool _hasTelescopePosition;
        private object _viewState;

        public IReadOnlyList<TelescopeView> TelescopeViews { get; private set; } = Array.Empty<TelescopeView>();
        public string TelescopeViewLabel => LocalText["TelescopeView"];
        public bool ShowTelescopeSwitch => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowTelescopeSwitch, true);
        private bool CanRenderView => _domeScene != null && _hasTelescopePosition &&
            _mountCalibration.HasValue && _shown.HasValue;

        internal void ToggleTelescopeView() {
            if (CanRenderView || TelescopeViews.Count > 0) ShowTelescopeView = !ShowTelescopeView;
        }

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
            return ResolveOptics(index,drawn,mm,degrees,_profileService.ActiveProfile,_cameraMediator);
        }

        // Settings use the same profile defaults without polling a camera.
        internal static (double Aperture,bool Estimated,double Field) ResolveOptics(
                int index,double drawn,double mm,double degrees,IProfile profile,ICameraMediator mediator=null) {
            if (index==0 && (mm<=0 || degrees<=0)) {
                double focal=profile?.TelescopeSettings?.FocalLength ?? double.NaN;
                double ratio=profile?.TelescopeSettings?.FocalRatio ?? double.NaN;
                if (mm<=0 && focal>0 && ratio>0 && double.IsFinite(focal/ratio)) mm=focal/ratio;
                if (degrees<=0) {
                    // The connected camera, otherwise its last size in the framing assistant.
                    var camera=mediator?.GetInfo();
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
                if (!ShowTelescopeView || !CanRenderView) {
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
                ShowViews(TelescopeViewRenderer.Build(scene,axes,_shown.Value.Side.HasValue,MountTranslation,
                    dec,ra,RigTilt,optics,t.Culture,key=>t[key]));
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
    }
}
