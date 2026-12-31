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

namespace NINA.Dome3D.TelescopeModel {
    public partial class DomeModelVM : IDomeConsumer {
        private IDomeMediator _domeMediator;
        private IDomeSettings _observedDomeSettings;
        private DomeScene _domeScene;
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

        public GeometryModel3D DomeGroundCompass =>
            _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowGroundCompass, true)
                ? CompassDisc.Create(Compass, _domeScene?.Radius ?? double.PositiveInfinity)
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

        private void DomeLocaleChanged(object sender, EventArgs e) => RefreshDomeFromMediator();

        private DomeStrings LocalText => new DomeStrings(_profileService.ActiveProfile?.ApplicationSettings?.Language);

        private void DomeProfileChanged(object sender, EventArgs e) {
            if (_domeDisposed) {
                return;
            }
            ObserveDomeSettings();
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

        private void RefreshDomeFromMediator() {
            if (_domeDisposed) return;
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher != null && !dispatcher.HasShutdownStarted) {
                if (dispatcher.CheckAccess()) RaisePropertyChanged(nameof(DomeGroundCompass));
                else dispatcher.BeginInvoke(new Action(() => {
                    if (!_domeDisposed) RaisePropertyChanged(nameof(DomeGroundCompass));
                }));
            }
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
                PreviewValue(DomePreviewOptions.DomeWallHeight, 1000, 100, 10000),
                PreviewValue(DomePreviewOptions.DomeSlitWidth, 700, 50, 10000),
                PreviewValue(DomePreviewOptions.DomeSlitEnd, 15, 0, 85),
                PreviewValue(DomePreviewOptions.DomeWallOpacity, 14, 0, 100),
                PreviewValue(DomePreviewOptions.DomeOpacity, 18, 0, 100),
                PreviewValue(DomePreviewOptions.DomeShutterOpacity, 50, 0, 100),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowCardinals,true),
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowAzimuthTicks,true), south,
                _pluginOptions.GetValueColor(DomePreviewOptions.DomeObservatoryColor, DomePreviewOptions.DefaultObservatoryColor),
                DomeWallTypography.ResolveFamily(_pluginOptions.GetValueString(
                    DomePreviewOptions.DomeWallFontFamily,DomeWallTypography.DefaultFamily)),
                PreviewValue(DomePreviewOptions.DomeWallLetterHeight,DomeWallTypography.DefaultHeight,
                    DomeWallTypography.MinHeight,DomeWallTypography.MaxHeight));
            if (appearance.SlitWidth >= 2.0*radius*Math.Cos(0.012)) {
                HideDome(t.InvalidField("SlitWidth"));
                return;
            }
            if (_domeScene == null || Math.Abs(_domeScene.Radius - radius) > 0.001 ||
                _domeScene.Appearance != appearance) {
                _domeScene?.StopBlink();
                _domeScene = new DomeScene(radius, appearance);
                _domeScene.Update(azimuth, shutter);
                DomeModel = _domeScene.Model;
                Logger.Info($"Dome3D: scene radius={radius:F1} mm, wall={appearance.WallHeight:F1} mm, slit={appearance.SlitWidth:F1} mm.");
            } else {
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
            DomeStatusText = status + (string.IsNullOrEmpty(geometryNote) ? "" : "  |  " + geometryNote);
        }
    }
}