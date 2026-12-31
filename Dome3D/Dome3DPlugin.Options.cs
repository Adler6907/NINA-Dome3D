// Dome3D 0.0.3.7 - profile-specific appearance and model dimensions.
using System;
using System.Windows.Media;
using NINA.Profile;
using NINA.Profile.Interfaces;
namespace NINA.Dome3D {
    internal static class DomePreviewOptions {
        internal const string DomePierColor = "DomePierColor";
        internal static readonly Color DefaultPierColor = Color.FromRgb(232,235,238);
        internal const string DomePierHeight = "DomePierHeight";
        internal const string DomePierTop = "DomePierTop";
        internal const string DomePierFoot = "DomePierFoot";
        internal const string DomeRoundPier = "DomeRoundPier";
        internal const string DomeBentPier = "DomeBentPier";
        internal const string DomePierArm = "DomePierArm";
        internal const string DomePierArmWidth = "DomePierArmWidth";
        internal const string DomeMountRise = "DomeMountRise";
        internal const string DomeCameraDiameter = "DomeCameraDiameter";
        internal const string DomeWallHeight = "DomeWallHeight";
        internal const string DomeSlitWidth = "DomeSlitWidth";
        internal const string DomeSlitEnd = "DomeSlitEnd";
        internal const string DomeWallOpacity = "DomeWallOpacity";
        internal const string DomeOpacity = "DomeOpacity";
        internal const string DomeShutterOpacity = "DomeShutterOpacity";
        internal const string DomeOtaLength = "DomeOtaLength";
        internal const string DomeOtaDiameter = "DomeOtaDiameter";
        internal const string DomeShowStatus = "DomeShowStatus";
        internal const string DomeShowCardinals = "DomeShowCardinals";
        internal const string DomeShowAzimuthTicks = "DomeShowAzimuthTicks";
        internal const string DomeShowGroundCompass = "DomeShowGroundCompass";
        internal const string DomeObservatoryColor = "DomeObservatoryColor";
        internal const string DomeWallFontFamily = "DomeWallFontFamily";
        internal const string DomeWallLetterHeight = "DomeWallLetterHeight";
        internal static readonly Color DefaultObservatoryColor = Color.FromRgb(118,167,193);
        internal static bool IsRelevantProperty(string name) {
            if (string.IsNullOrEmpty(name)) return true;
            return name.StartsWith(Dome3DPlugin.PluginGuid + "-Dome", StringComparison.OrdinalIgnoreCase)
                || name.StartsWith("Dome", StringComparison.Ordinal);
        }
    }
    public partial class Dome3DPlugin {
        // A simulation reads site and dome calibration only. No device mediator is needed.
        internal IProfile PreviewProfile => _profileService.ActiveProfile;

        public bool DomePolarAuto {
            get => _pluginOptions.GetValueBoolean("DomePolarAuto", true);
            set { _pluginOptions.SetValueBoolean("DomePolarAuto", value); RaisePropertyChanged(); RaisePropertyChanged(nameof(DomePolarManual)); }
        }
        public bool DomePolarManual => !DomePolarAuto;
        public double DomePolarAltitude {
            get => _pluginOptions.GetValueDouble("DomePolarAltitude", 51);
            set => SetDomeOption("DomePolarAltitude", value, 0, 90);
        }

        private void SetDomeOption(string key, double value, double minimum, double maximum) {
            if (!double.IsFinite(value) || value < minimum || value > maximum)
                throw new ArgumentOutOfRangeException(key, DomeText["Invalid"] + $" ({minimum}–{maximum})");
            _pluginOptions.SetValueDouble(key, value);
            RaisePropertyChanged(key);
        }

        public double DomePierHeight {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePierHeight, 1000);
            set => SetDomeOption(DomePreviewOptions.DomePierHeight, value, value == 0 ? 0 : 300, 5000);
        }

        public double DomePierTop {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePierTop, 300);
            set => SetDomeOption(DomePreviewOptions.DomePierTop, value, 240, 600);
        }

        public double DomePierFoot {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePierFoot, 0);
            set => SetDomeOption(DomePreviewOptions.DomePierFoot, value, value == 0 ? 0 : 240, 2000);
        }

        public bool DomeRoundPier {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoundPier, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeRoundPier, value);
                RaisePropertyChanged();
            }
        }

        public bool DomeBentPier {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeBentPier, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeBentPier, value);
                RaisePropertyChanged();
            }
        }

        public double DomePierArm {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePierArm, 600);
            set => SetDomeOption(DomePreviewOptions.DomePierArm, value, 300, 3000);
        }

        public double DomePierArmWidth {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePierArmWidth, 240);
            set => SetDomeOption(DomePreviewOptions.DomePierArmWidth, value, 160, 600);
        }

        public double DomeMountRise {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeMountRise, 330);
            set => SetDomeOption(DomePreviewOptions.DomeMountRise, value, 260, 650);
        }

        public double DomeCameraDiameter {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeCameraDiameter, 110);
            set => SetDomeOption(DomePreviewOptions.DomeCameraDiameter, value, 40, 220);
        }

        public double DomeWallHeight {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeWallHeight, 1000);
            set => SetDomeOption(DomePreviewOptions.DomeWallHeight, value, 100, 10000);
        }

        public double DomeSlitWidth {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeSlitWidth, 700);
            set => SetDomeOption(DomePreviewOptions.DomeSlitWidth, value, 50, 10000);
        }

        public double DomeSlitEnd {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeSlitEnd, 15);
            set => SetDomeOption(DomePreviewOptions.DomeSlitEnd, value, 0, 85);
        }

        public double DomeWallOpacity {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeWallOpacity, 14);
            set => SetDomeOption(DomePreviewOptions.DomeWallOpacity, value, 0, 100);
        }

        public double DomeOpacity {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOpacity, 18);
            set => SetDomeOption(DomePreviewOptions.DomeOpacity, value, 0, 100);
        }

        public double DomeShutterOpacity {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeShutterOpacity, 50);
            set => SetDomeOption(DomePreviewOptions.DomeShutterOpacity, value, 0, 100);
        }

        public double DomeOtaLength {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOtaLength, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOtaLength, value, 0, 10000);
        }

        public double DomeOtaDiameter {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOtaDiameter, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOtaDiameter, value, 0, 10000);
        }
        public bool DomeShowStatus {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowStatus, true);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeShowStatus, value);
                RaisePropertyChanged();
            }
        }
        public bool DomeShowCardinals {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowCardinals, true);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeShowCardinals, value);
                RaisePropertyChanged();
            }
        }
        public bool DomeShowAzimuthTicks {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowAzimuthTicks, true);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeShowAzimuthTicks, value);
                RaisePropertyChanged();
            }
        }
        public bool DomeShowGroundCompass {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowGroundCompass, true);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeShowGroundCompass, value);
                RaisePropertyChanged();
            }
        }
        // WPF enumerates installed TrueType/OpenType families on this Windows PC.
        public string[] DomeWallFontFamilies => DomeWallTypography.InstalledFamilies;

        public string DomeWallFontFamily {
            get => DomeWallTypography.ResolveFamily(_pluginOptions.GetValueString(
                DomePreviewOptions.DomeWallFontFamily,DomeWallTypography.DefaultFamily));
            set {
                // A null selection can occur while switching NINA profiles.
                if (string.IsNullOrWhiteSpace(value)) return;
                _pluginOptions.SetValueString(DomePreviewOptions.DomeWallFontFamily,
                    DomeWallTypography.ResolveFamily(value));
                RaisePropertyChanged();
            }
        }

        public double DomeWallLetterHeight {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeWallLetterHeight,
                DomeWallTypography.DefaultHeight);
            set => SetDomeOption(DomePreviewOptions.DomeWallLetterHeight,value,
                DomeWallTypography.MinHeight,DomeWallTypography.MaxHeight);
        }

        private void NotifyDomeOptionsChanged() {
            RaisePropertyChanged(nameof(DomePolarAuto));
            RaisePropertyChanged(nameof(DomePolarManual));
            RaisePropertyChanged(nameof(DomePolarAltitude));
            RaisePropertyChanged(nameof(DomePierHeight));
            RaisePropertyChanged(nameof(DomePierTop));
            RaisePropertyChanged(nameof(DomePierFoot));
            RaisePropertyChanged(nameof(DomeRoundPier));
            RaisePropertyChanged(nameof(DomeBentPier));
            RaisePropertyChanged(nameof(DomePierArm));
            RaisePropertyChanged(nameof(DomePierArmWidth));
            RaisePropertyChanged(nameof(DomeMountRise));
            RaisePropertyChanged(nameof(DomeCameraDiameter));
            RaisePropertyChanged(nameof(DomeWallFontFamily));
            RaisePropertyChanged(nameof(DomeWallLetterHeight));
            RaisePropertyChanged(nameof(DomeShowGroundCompass));
            NotifyObservatoryColorChanged();
            NotifyPierColorChanged();
            RaisePropertyChanged(nameof(DomeShowStatus));
            RaisePropertyChanged(nameof(DomeShowCardinals));
            RaisePropertyChanged(nameof(DomeShowAzimuthTicks));
            RaisePropertyChanged(nameof(DomeWallHeight));
            RaisePropertyChanged(nameof(DomeSlitWidth));
            RaisePropertyChanged(nameof(DomeSlitEnd));
            RaisePropertyChanged(nameof(DomeWallOpacity));
            RaisePropertyChanged(nameof(DomeOpacity));
            RaisePropertyChanged(nameof(DomeShutterOpacity));
            RaisePropertyChanged(nameof(DomeOtaLength));
            RaisePropertyChanged(nameof(DomeOtaDiameter));
        }
    }
}