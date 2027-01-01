// Dome3D 0.0.3.7 - read-only NINA dome integration.
// All WPF scene creation and modification takes place on the UI dispatcher.
using NINA.Core.Utility;
using NINA.Equipment.Equipment.MyDome;
using NINA.Equipment.Interfaces.Mediator;
using NINA.Profile.Interfaces;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media.Media3D;
using NINA.Dome3D.Classes;
using NINA.Dome3D.Helpers;

namespace NINA.Dome3D.TelescopeModel {
    public partial class DomeModelVM : IDomeConsumer {
        private IDomeMediator _domeMediator;
        private IDomeSettings _observedDomeSettings;
        private EnclosureScene _domeScene;
        private volatile bool _domeDisposed;
        private Model3DGroup _domeModel;
        private string _domeStatusText = "";
        private bool _showDomeStatus = true;

        public Model3DGroup DomeModel {
            get => _domeModel;
            private set {
                if (ReferenceEquals(_domeModel, value)) {
                    return;
                }
                _domeModel = value;
                RaisePropertyChanged(nameof(DomeModel));
                RaisePropertyChanged(nameof(DomeGroundCompass));
            }
        }

        private double DomeFrontFade => PreviewValue(DomePreviewOptions.DomeFrontFade, 0, 0, 100);

        public GeometryModel3D DomeGroundCompass =>
            _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowGroundCompass, true)
                ? CompassDisc.Create(Compass, _domeScene?.FloorRadius ?? double.PositiveInfinity)
                : null;

        public string DomeStatusText {
            get => _showDomeStatus ? _domeStatusText : "";
            private set {
                if (_domeStatusText == value) {
                    return;
                }
                _domeStatusText = value;
                RaisePropertyChanged(nameof(DomeStatusText));
            }
        }

        private void InitializeDome(IDomeMediator domeMediator) {
            _domeMediator = domeMediator;
            _profileService.ProfileChanged += DomeProfileChanged;
            _profileService.LocaleChanged += DomeLocaleChanged;
            ObserveDomeSettings();
            _domeMediator.RegisterConsumer(this);
        }

        private void DisposeDome() {
            if (_domeDisposed) {
                return;
            }
            _domeDisposed = true;
            _domeMediator?.RemoveConsumer(this);
            _profileService.ProfileChanged -= DomeProfileChanged;
            _profileService.LocaleChanged -= DomeLocaleChanged;
            var scene = _domeScene;
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher != null && !dispatcher.HasShutdownStarted) {
                if (dispatcher.CheckAccess()) scene?.StopBlink();
                else dispatcher.BeginInvoke(new Action(() => scene?.StopBlink()));
            }
            if (_observedDomeSettings != null) {
                _observedDomeSettings.PropertyChanged -= DomeSettingsChanged;
                _observedDomeSettings = null;
            }
        }

        private void ObserveDomeSettings() {
            if (_observedDomeSettings != null) {
                _observedDomeSettings.PropertyChanged -= DomeSettingsChanged;
            }
            _observedDomeSettings = _profileService.ActiveProfile?.DomeSettings;
            if (_observedDomeSettings != null) {
                _observedDomeSettings.PropertyChanged += DomeSettingsChanged;
            }
        }

        private void DomeLocaleChanged(object sender, EventArgs e) {
            RaisePropertyChanged(nameof(DomeText));
            RaisePropertyChanged(nameof(TelescopeViewLabel));
            RefreshDomeFromMediator();
        }

        public DomeStrings DomeText => LocalText;
        private DomeStrings LocalText => new DomeStrings(_profileService.ActiveProfile?.ApplicationSettings?.Language);

        private void DomeProfileChanged(object sender, EventArgs e) {
            if (_domeDisposed) {
                return;
            }
            ObserveDomeSettings();
            RaisePropertyChanged(nameof(DomeText));
            RaisePropertyChanged(nameof(TelescopeViewLabel));
            RaisePropertyChanged(nameof(ShowTelescopeView));
            RefreshDomeFromMediator();
        }

        private void DomeSettingsChanged(object sender, PropertyChangedEventArgs e) {
            if (string.IsNullOrEmpty(e.PropertyName) ||
                e.PropertyName == nameof(IDomeSettings.DomeRadius_mm) ||
                e.PropertyName == nameof(IDomeSettings.ScopePositionEastWest_mm) ||
                e.PropertyName == nameof(IDomeSettings.ScopePositionNorthSouth_mm) ||
                e.PropertyName == nameof(IDomeSettings.ScopePositionUpDown_mm) ||
                e.PropertyName == nameof(IDomeSettings.GemAxis_mm) ||
                e.PropertyName == "LateralAxis_mm" || e.PropertyName == "MountType") {
                RefreshDomeFromMediator();
            }
        }

        private void RefreshViewOptions(bool includeCompass=false) {
            var dispatcher = Application.Current?.Dispatcher;
            if (_domeDisposed || dispatcher == null || dispatcher.HasShutdownStarted) return;
            void RefreshDisplay() {
                if (_domeDisposed) return;
                RaisePropertyChanged(nameof(ShowTelescopeSwitch));
                if (includeCompass) RaisePropertyChanged(nameof(DomeGroundCompass));
                if (_domeScene != null) _domeScene.Fade = DomeFrontFade;
            }
            if (dispatcher.CheckAccess()) RefreshDisplay();
            else dispatcher.BeginInvoke(new Action(RefreshDisplay));
        }

        private void RefreshDomeFromMediator() {
            if (_domeDisposed) return;
            RefreshViewOptions(includeCompass:true);
            if (_domeMediator == null) return;
            try {
                UpdateDeviceInfo(_domeMediator.GetInfo());
            } catch (Exception ex) {
                Logger.Error(ex);
            }
        }

        // Separate overload from ITelescopeConsumer.UpdateDeviceInfo(TelescopeInfo).
        public void UpdateDeviceInfo(DomeInfo deviceInfo) {
            if (_domeDisposed) {
                return;
            }

            // Copy scalars: DomeInfo is mutable and can be updated by NINA again.
            bool connected = deviceInfo != null && deviceInfo.Connected;
            double azimuth = connected ? deviceInfo.Azimuth : double.NaN;
            string shutter = connected ? deviceInfo.ShutterStatus.ToString() : "ShutterNone";
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted) {
                return;
            }

            dispatcher.BeginInvoke(new Action(() => {
                if (_domeDisposed) {
                    return;
                }
                try {
                    ApplyDomeState(connected, azimuth, shutter);
                } catch (Exception ex) {
                    HideDome(connected ? LocalText["Dome"] + ": " + LocalText["Error"] : "");
                    Logger.Error(ex);
                }
                // Applies the pier position in the building at once.
                try { UpdateEquipment(); }
                catch (Exception ex) { Logger.Error(ex); }
                UpdateViews();
            }));
        }

        private double PreviewValue(string key, double fallback, double min, double max) {
            double value = _pluginOptions.GetValueDouble(key, fallback);
            return double.IsFinite(value) && value >= min && value <= max ? value : fallback;
        }

        private void HideDome(string status) {
            _domeScene?.StopBlink();
            _domeScene = null;
            DomeModel = null;
            SetMountCalibration(null);
            DomeStatusText = status;
        }

        // Null shows the round dome.
        private RoofSettings? ReadRoof() {
            if (!_pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRollOffRoof,false)) return null;
            return new RoofSettings(PreviewValue(DomePreviewOptions.DomeRoofLength,3000,1000,20000),
                PreviewValue(DomePreviewOptions.DomeRoofWidth,3000,1000,20000),
                PreviewValue(DomePreviewOptions.DomeRoofWall,1200,100,10000),_pluginOptions.GetValueEnum(DomePreviewOptions.DomeRoofForm,RoofType.Gable),
                PreviewValue(DomePreviewOptions.DomeRoofPitch,25,0,60),
                PreviewValue(DomePreviewOptions.DomeRoofSide,150,0,3000),
                PreviewValue(DomePreviewOptions.DomeRoofOverhang,200,0,1000),
                PreviewValue(DomePreviewOptions.DomeRoofThickness,80,20,500),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoofTurned,false),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoofReversed,false),
                PreviewValue(DomePreviewOptions.DomeRoofAzimuth,0,0,360),
                PreviewValue(DomePreviewOptions.DomeRoofTravel,3000,0,20000),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoofTrack,true),
                PreviewValue(DomePreviewOptions.DomeRoofTrackLength,0,0,20000),
                (int)Math.Round(PreviewValue(DomePreviewOptions.DomeRoofPosts,2,0,10)),
                PreviewValue(DomePreviewOptions.DomeRoofBeam,100,40,400),
                _pluginOptions.GetValueColor(DomePreviewOptions.DomeRoofColor,DomePreviewOptions.DefaultRoofColor),
                PreviewValue(DomePreviewOptions.DomeRoofPierAlong,0,-10000,10000),
                PreviewValue(DomePreviewOptions.DomeRoofPierAcross,0,-10000,10000));
        }

        private void ApplyDomeState(bool connected, double azimuth, string shutter) {
            bool showStatus = _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowStatus,true);
            if (_showDomeStatus != showStatus) {
                _showDomeStatus = showStatus;
                RaisePropertyChanged(nameof(DomeStatusText));
            }
            if (!connected) {
                if (_domeScene != null) Logger.Info("Dome3D: dome disconnected, scene hidden.");
                HideDome("");
                return;
            }
            var t = LocalText;
            var settings = _profileService.ActiveProfile?.DomeSettings;
            double radius = settings?.DomeRadius_mm ?? double.NaN;
            // A roll-off roof has neither a radius nor an azimuth to follow.
            var roof = ReadRoof();
            if (roof.HasValue) {
                radius = roof.Value.Reach;
                azimuth = 0;
            }
            if (!double.IsFinite(radius) || radius <= 0 || radius > 50000) {
                HideDome(t.InvalidField("Radius"));
                return;
            }
            if (!double.IsFinite(azimuth) || azimuth < 0 || azimuth > 360) {
                HideDome(t.InvalidField("Azimuth"));
                return;
            }
            bool south = _isSouthernHem ?? (_profileService.ActiveProfile.AstrometrySettings.Latitude < 0);
            var appearance = new DomeAppearance(
                roof?.Wall ?? PreviewValue(DomePreviewOptions.DomeWallHeight, 1000, 100, 10000),
                PreviewValue(DomePreviewOptions.DomeSlitWidth, 700, 50, 10000),
                PreviewValue(DomePreviewOptions.DomeSlitEnd, 15, -85, 85),
                PreviewValue(DomePreviewOptions.DomeWallOpacity, 14, 0, 100),
                PreviewValue(DomePreviewOptions.DomeOpacity, 18, 0, 100),
                PreviewValue(DomePreviewOptions.DomeShutterOpacity, 50, 0, 100),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowCardinals,true),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowAzimuthTicks,true), south,
                _pluginOptions.GetValueColor(DomePreviewOptions.DomeObservatoryColor, DomePreviewOptions.DefaultObservatoryColor),
                DomeWallTypography.ResolveFamily(_pluginOptions.GetValueString(
                    DomePreviewOptions.DomeWallFontFamily,DomeWallTypography.DefaultFamily)),
                PreviewValue(DomePreviewOptions.DomeWallLetterHeight,DomeWallTypography.DefaultHeight,
                    DomeWallTypography.MinHeight,DomeWallTypography.MaxHeight),
                roof.HasValue ? 0 : PreviewValue(DomePreviewOptions.DomeSlitBottom, 0, 0, 3000));
            if (!roof.HasValue && appearance.SlitWidth >= 2.0*radius*Math.Cos(0.012)) {
                HideDome(t.InvalidField("SlitWidth"));
                return;
            }
            if (!roof.HasValue && appearance.SlitBottom > DomeScene.MaxSlitBottom(
                    radius, appearance.SlitWidth, appearance.SlitBeyondZenith)) {
                HideDome(t.InvalidField("SlitBottom"));
                return;
            }
            bool current = _domeScene != null && _domeScene.Appearance == appearance && (roof.HasValue
                ? _domeScene is RoofScene building && building.Settings == roof.Value
                : _domeScene is DomeScene round && Math.Abs(round.Radius - radius) <= 0.001);
            if (!current) {
                _domeScene?.StopBlink();
                _domeScene = roof.HasValue ? new RoofScene(roof.Value, appearance) : new DomeScene(radius, appearance);
                _domeScene.ViewFrom(Position);
                _domeScene.Fade = DomeFrontFade;
                _domeScene.Update(azimuth, shutter);
                DomeModel = _domeScene.Model;
                if (roof.HasValue)
                    Logger.Info($"Dome3D: roll-off roof {roof.Value.Length:F0} x {roof.Value.Width:F0} mm, wall={appearance.WallHeight:F0} mm, opening={roof.Value.Travel:F0} mm.");
                else Logger.Info($"Dome3D: scene radius={radius:F1} mm, wall={appearance.WallHeight:F1} mm, slit={appearance.SlitWidth:F1} mm, bottom={appearance.SlitBottom:F1} mm above ring.");
            } else {
                _domeScene.Fade = DomeFrontFade;
                _domeScene.Update(azimuth, shutter);
            }

            var mount=PreviewMountGeometry.Read(settings,appearance.WallHeight,south);
            string geometryNote = "";
            if (!mount.IsValid(radius)) {
                SetMountCalibration(null);
                geometryNote = t.InvalidField("Geometry");
            } else {
                SetMountCalibration(mount);
                if (!mount.IsGem) geometryNote = t["Mount"] + " (≠ GEM)";
                else if (mount.GemAxis <= 0) geometryNote = t.InvalidField("Gem");
            }
            string shutterText = shutter switch {
                "ShutterOpen" => t["Open"],
                "ShutterClosed" => t["Closed"],
                "ShutterOpening" => t["Opening"],
                "ShutterClosing" => t["Closing"],
                "ShutterError" => t["Error"],
                _ => t["Unknown"]
            };
            if (shutter != "ShutterOpen" && shutter != "ShutterClosed")
                shutterText += " (50% – " + t["Symbolic"] + ")";
            string status = $"{t["Dome"]}: {(azimuth % 360).ToString("F1",t.Culture)}°  |  {t["Shutter"]}: {shutterText}";
            if (roof.HasValue) {
                status = $"{t["RollOffRoof"]}: {shutterText}";
                if (shutter == "ShutterOpen") status += "  |  " + t.ClearOpening(roof.Value.ClearOpening,roof.Value.ClearPercent);
            }
            DomeStatusText = status + (string.IsNullOrEmpty(geometryNote) ? "" : "  |  " + geometryNote);
        }
    }
}