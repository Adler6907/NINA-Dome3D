// Dome3D 0.0.3.7 - profile-specific appearance and model dimensions.
using System;
using System.Windows.Media;
using NINA.Dome3D.Helpers;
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
        internal const string DomeSlitBottom = "DomeSlitBottom";
        internal const string DomeSlitEnd = "DomeSlitEnd";
        internal const string DomeWallOpacity = "DomeWallOpacity";
        internal const string DomeOpacity = "DomeOpacity";
        internal const string DomeShutterOpacity = "DomeShutterOpacity";
        internal const string DomeOtaLength = "DomeOtaLength";
        internal const string DomeOtaDiameter = "DomeOtaDiameter";
        internal const string DomeSideBySide = "DomeSideBySide";
        internal const string DomeSideSwap = "DomeSideSwap";
        internal const string DomeOta2Style = "DomeOta2Style";
        internal const string DomeOta2Color = "DomeOta2Color";
        internal const string DomeOtaOffset = "DomeOtaOffset";
        internal const string DomeOta2Offset = "DomeOta2Offset";
        internal const string DomeOta2Length = "DomeOta2Length";
        internal const string DomeOta2Diameter = "DomeOta2Diameter";
        internal const string DomeOta2Camera = "DomeOta2Camera";
        internal const string DomeOtaShift = "DomeOtaShift";
        internal const string DomeTrainLength = "DomeTrainLength";
        internal const string DomeTrainAngle = "DomeTrainAngle";
        internal const string DomeOta2Shift = "DomeOta2Shift";
        internal const string DomeOta2Train = "DomeOta2Train";
        internal const string DomeOta2TrainAngle = "DomeOta2TrainAngle";
        internal const string DomePiggyback = "DomePiggyback";
        internal const string DomePiggyOnSecond = "DomePiggyOnSecond";
        internal const string DomePiggyAngle = "DomePiggyAngle";
        internal const string DomePiggyStyle = "DomePiggyStyle";
        internal const string DomePiggyColor = "DomePiggyColor";
        internal const string DomePiggyLength = "DomePiggyLength";
        internal const string DomePiggyDiameter = "DomePiggyDiameter";
        internal const string DomePiggyCamera = "DomePiggyCamera";
        internal const string DomePiggyShift = "DomePiggyShift";
        internal const string DomePiggyTrain = "DomePiggyTrain";
        internal const string DomePiggyTrainAngle = "DomePiggyTrainAngle";
        internal const string DomeRollOffRoof = "DomeRollOffRoof";
        internal const string DomeRoofTurned = "DomeRoofTurned";
        internal const string DomeRoofReversed = "DomeRoofReversed";
        internal const string DomeRoofTrack = "DomeRoofTrack";
        internal const string DomeRoofForm = "DomeRoofForm";
        internal const string DomeRoofColor = "DomeRoofColor";
        internal const string DomeRoofLength = "DomeRoofLength";
        internal const string DomeRoofWidth = "DomeRoofWidth";
        internal const string DomeRoofWall = "DomeRoofWall";
        internal const string DomeRoofAzimuth = "DomeRoofAzimuth";
        internal const string DomeRoofTravel = "DomeRoofTravel";
        internal const string DomeRoofPitch = "DomeRoofPitch";
        internal const string DomeRoofSide = "DomeRoofSide";
        internal const string DomeRoofOverhang = "DomeRoofOverhang";
        internal const string DomeRoofThickness = "DomeRoofThickness";
        internal const string DomeRoofTrackLength = "DomeRoofTrackLength";
        internal const string DomeRoofPosts = "DomeRoofPosts";
        internal const string DomeRoofBeam = "DomeRoofBeam";
        internal const string DomeRoofPierAlong = "DomeRoofPierAlong";
        internal const string DomeRoofPierAcross = "DomeRoofPierAcross";
        internal static readonly Color DefaultRoofColor = Color.FromRgb(128,134,140);
        internal static readonly Color DefaultSecondColor = Colors.White;
        internal const string DomeFrontFade = "DomeFrontFade";
        internal const string DomeShowTelescopeSwitch = "DomeShowTelescopeSwitch";
        internal const string DomeTelescopeView = "DomeTelescopeView";
        internal const string DomeAperture = "DomeAperture";
        internal const string DomeField = "DomeField";
        internal const string DomeOta2Aperture = "DomeOta2Aperture";
        internal const string DomeOta2Field = "DomeOta2Field";
        internal const string DomePiggyAperture = "DomePiggyAperture";
        internal const string DomePiggyField = "DomePiggyField";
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
        public object OptionsProfileKey => PreviewProfile;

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

        // Vertical distance above the rotation ring, in mm. Existing profiles start at the ring.
        public double DomeSlitBottom {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeSlitBottom, 0);
            set => SetDomeOption(DomePreviewOptions.DomeSlitBottom, value, 0, 3000);
        }

        // Negative if the shutter stops before the zenith.
        public double DomeSlitEnd {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeSlitEnd, 15);
            set => SetDomeOption(DomePreviewOptions.DomeSlitEnd, value, -85, 85);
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
        // Optics for the telescope view. 0 is automatic.
        public double DomeAperture {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeAperture, 0);
            set => SetDomeOption(DomePreviewOptions.DomeAperture, value, 0, 3000);
        }

        public double DomeField {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeField, 0);
            set => SetDomeOption(DomePreviewOptions.DomeField, value, 0, 60);
        }

        public double DomeOta2Aperture {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Aperture, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Aperture, value, 0, 3000);
        }

        public double DomeOta2Field {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Field, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Field, value, 0, 60);
        }

        public double DomePiggyAperture {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyAperture, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyAperture, value, 0, 3000);
        }

        public double DomePiggyField {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyField, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyField, value, 0, 60);
        }

        public bool DomeSideBySide {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeSideBySide, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeSideBySide, value);
                RaisePropertyChanged();
            }
        }

        public bool DomeSideSwap {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeSideSwap, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeSideSwap, value);
                RaisePropertyChanged();
            }
        }

        public Model3DType DomeOta2Style {
            get => _pluginOptions.GetValueEnum(DomePreviewOptions.DomeOta2Style, Model3DType.Refractor);
            set {
                _pluginOptions.SetValueEnum(DomePreviewOptions.DomeOta2Style, value);
                RaisePropertyChanged();
            }
        }

        public double DomeOtaOffset {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOtaOffset, 150);
            set => SetDomeOption(DomePreviewOptions.DomeOtaOffset, value, 0, 2000);
        }

        public double DomeOta2Offset {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Offset, 270);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Offset, value, 0, 2000);
        }

        public double DomeOta2Length {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Length, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Length, value, 0, 10000);
        }

        public double DomeOta2Diameter {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Diameter, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Diameter, value, 0, 10000);
        }

        public double DomeOta2Camera {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Camera, 110);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Camera, value, 40, 220);
        }

        public double DomeOtaShift {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOtaShift, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOtaShift, value, -1000, 1000);
        }

        public double DomeTrainLength {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeTrainLength, 245);
            set => SetDomeOption(DomePreviewOptions.DomeTrainLength, value, 100, 2000);
        }

        public double DomeTrainAngle {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeTrainAngle, 0);
            set => SetDomeOption(DomePreviewOptions.DomeTrainAngle, value, 0, 360);
        }

        public double DomeOta2Shift {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Shift, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Shift, value, -1000, 1000);
        }

        public double DomeOta2Train {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2Train, 245);
            set => SetDomeOption(DomePreviewOptions.DomeOta2Train, value, 100, 2000);
        }

        public double DomeOta2TrainAngle {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeOta2TrainAngle, 0);
            set => SetDomeOption(DomePreviewOptions.DomeOta2TrainAngle, value, 0, 360);
        }

        public bool DomePiggyback {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomePiggyback, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomePiggyback, value);
                RaisePropertyChanged();
            }
        }

        public bool DomePiggyOnSecond {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomePiggyOnSecond, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomePiggyOnSecond, value);
                RaisePropertyChanged();
            }
        }

        public double DomePiggyAngle {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyAngle, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyAngle, value, 0, 360);
        }

        public Model3DType DomePiggyStyle {
            get => _pluginOptions.GetValueEnum(DomePreviewOptions.DomePiggyStyle, Model3DType.Refractor);
            set {
                _pluginOptions.SetValueEnum(DomePreviewOptions.DomePiggyStyle, value);
                RaisePropertyChanged();
            }
        }

        public double DomePiggyLength {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyLength, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyLength, value, 0, 10000);
        }

        public double DomePiggyDiameter {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyDiameter, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyDiameter, value, 0, 10000);
        }

        public double DomePiggyCamera {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyCamera, 110);
            set => SetDomeOption(DomePreviewOptions.DomePiggyCamera, value, 40, 220);
        }

        public double DomePiggyShift {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyShift, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyShift, value, -1000, 1000);
        }

        public double DomePiggyTrain {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyTrain, 245);
            set => SetDomeOption(DomePreviewOptions.DomePiggyTrain, value, 100, 2000);
        }

        public double DomePiggyTrainAngle {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomePiggyTrainAngle, 0);
            set => SetDomeOption(DomePreviewOptions.DomePiggyTrainAngle, value, 0, 360);
        }

        public bool DomeRollOffRoof {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRollOffRoof, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeRollOffRoof, value);
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(DomeHasSlit));
            }
        }

        public bool DomeRoofTurned {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoofTurned, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeRoofTurned, value);
                RaisePropertyChanged();
            }
        }

        public bool DomeRoofReversed {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoofReversed, false);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeRoofReversed, value);
                RaisePropertyChanged();
            }
        }

        public bool DomeRoofTrack {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoofTrack, true);
            set {
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeRoofTrack, value);
                RaisePropertyChanged();
            }
        }

        // Wall height, slit and zenith opening of the round dome only.
        public bool DomeHasSlit => !DomeRollOffRoof;

        public RoofType DomeRoofForm {
            get => _pluginOptions.GetValueEnum(DomePreviewOptions.DomeRoofForm, RoofType.Gable);
            set {
                _pluginOptions.SetValueEnum(DomePreviewOptions.DomeRoofForm, value);
                RaisePropertyChanged();
            }
        }

        public double DomeRoofLength {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofLength, 3000);
            set => SetDomeOption(DomePreviewOptions.DomeRoofLength, value, 1000, 20000);
        }

        public double DomeRoofWidth {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofWidth, 3000);
            set => SetDomeOption(DomePreviewOptions.DomeRoofWidth, value, 1000, 20000);
        }

        public double DomeRoofWall {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofWall, 1200);
            set => SetDomeOption(DomePreviewOptions.DomeRoofWall, value, 100, 10000);
        }

        public double DomeRoofAzimuth {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofAzimuth, 0);
            set => SetDomeOption(DomePreviewOptions.DomeRoofAzimuth, value, 0, 360);
        }

        public double DomeRoofTravel {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofTravel, 3000);
            set => SetDomeOption(DomePreviewOptions.DomeRoofTravel, value, 0, 20000);
        }

        public double DomeRoofPitch {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofPitch, 25);
            set => SetDomeOption(DomePreviewOptions.DomeRoofPitch, value, 0, 60);
        }

        public double DomeRoofSide {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofSide, 150);
            set => SetDomeOption(DomePreviewOptions.DomeRoofSide, value, 0, 3000);
        }

        public double DomeRoofOverhang {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofOverhang, 200);
            set => SetDomeOption(DomePreviewOptions.DomeRoofOverhang, value, 0, 1000);
        }

        public double DomeRoofThickness {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofThickness, 80);
            set => SetDomeOption(DomePreviewOptions.DomeRoofThickness, value, 20, 500);
        }

        public double DomeRoofTrackLength {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofTrackLength, 0);
            set => SetDomeOption(DomePreviewOptions.DomeRoofTrackLength, value, 0, 20000);
        }

        public double DomeRoofPosts {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofPosts, 2);
            set => SetDomeOption(DomePreviewOptions.DomeRoofPosts, Math.Round(value), 0, 10);
        }

        public double DomeRoofPierAlong {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofPierAlong, 0);
            set => SetDomeOption(DomePreviewOptions.DomeRoofPierAlong, value, -10000, 10000);
        }

        public double DomeRoofPierAcross {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofPierAcross, 0);
            set => SetDomeOption(DomePreviewOptions.DomeRoofPierAcross, value, -10000, 10000);
        }

        public double DomeRoofBeam {
            get => _pluginOptions.GetValueDouble(DomePreviewOptions.DomeRoofBeam, 100);
            set => SetDomeOption(DomePreviewOptions.DomeRoofBeam, value, 40, 400);
        }

        public double DomeFrontFade {
            get {
                double value = _pluginOptions.GetValueDouble(DomePreviewOptions.DomeFrontFade, 0);
                return double.IsFinite(value) ? Math.Clamp(Math.Round(value), 0, 100) : 0;
            }
            set {
                if (!double.IsFinite(value)) return;
                value = Math.Clamp(Math.Round(value), 0, 100);
                if (value != DomeFrontFade) SetDomeOption(DomePreviewOptions.DomeFrontFade, value, 0, 100);
            }
        }

        public bool DomeShowTelescopeSwitch {
            get => _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeShowTelescopeSwitch, true);
            set {
                if (value == DomeShowTelescopeSwitch) return;
                _pluginOptions.SetValueBoolean(DomePreviewOptions.DomeShowTelescopeSwitch, value);
                RaisePropertyChanged();
            }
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
            RaisePropertyChanged(nameof(DomeFrontFade));
            RaisePropertyChanged(nameof(DomeShowTelescopeSwitch));
            RaisePropertyChanged(nameof(DomeShowStatus));
            RaisePropertyChanged(nameof(DomeShowCardinals));
            RaisePropertyChanged(nameof(DomeShowAzimuthTicks));
            RaisePropertyChanged(nameof(DomeWallHeight));
            RaisePropertyChanged(nameof(DomeSlitWidth));
            RaisePropertyChanged(nameof(DomeSlitBottom));
            RaisePropertyChanged(nameof(DomeSlitEnd));
            RaisePropertyChanged(nameof(DomeWallOpacity));
            RaisePropertyChanged(nameof(DomeOpacity));
            RaisePropertyChanged(nameof(DomeShutterOpacity));
            RaisePropertyChanged(nameof(DomeOtaLength));
            RaisePropertyChanged(nameof(DomeOtaDiameter));
            RaisePropertyChanged(nameof(DomeSideBySide));
            RaisePropertyChanged(nameof(DomeSideSwap));
            RaisePropertyChanged(nameof(DomeOta2Style));
            RaisePropertyChanged(nameof(DomeOtaOffset));
            RaisePropertyChanged(nameof(DomeOta2Offset));
            RaisePropertyChanged(nameof(DomeOta2Length));
            RaisePropertyChanged(nameof(DomeOta2Diameter));
            RaisePropertyChanged(nameof(DomeOta2Camera));
            RaisePropertyChanged(nameof(DomeOtaShift));
            RaisePropertyChanged(nameof(DomeTrainLength));
            RaisePropertyChanged(nameof(DomeTrainAngle));
            RaisePropertyChanged(nameof(DomeOta2Shift));
            RaisePropertyChanged(nameof(DomeOta2Train));
            RaisePropertyChanged(nameof(DomeOta2TrainAngle));
            NotifySecondColorChanged();
            RaisePropertyChanged(nameof(DomePiggyback));
            RaisePropertyChanged(nameof(DomePiggyOnSecond));
            RaisePropertyChanged(nameof(DomePiggyAngle));
            RaisePropertyChanged(nameof(DomePiggyStyle));
            RaisePropertyChanged(nameof(DomePiggyLength));
            RaisePropertyChanged(nameof(DomePiggyDiameter));
            RaisePropertyChanged(nameof(DomePiggyCamera));
            RaisePropertyChanged(nameof(DomePiggyShift));
            RaisePropertyChanged(nameof(DomePiggyTrain));
            RaisePropertyChanged(nameof(DomePiggyTrainAngle));
            NotifyPiggyColorChanged();
            RaisePropertyChanged(nameof(DomeAperture));
            RaisePropertyChanged(nameof(DomeField));
            RaisePropertyChanged(nameof(DomeOta2Aperture));
            RaisePropertyChanged(nameof(DomeOta2Field));
            RaisePropertyChanged(nameof(DomePiggyAperture));
            RaisePropertyChanged(nameof(DomePiggyField));
            RaisePropertyChanged(nameof(DomeRollOffRoof));
            RaisePropertyChanged(nameof(DomeRoofTurned));
            RaisePropertyChanged(nameof(DomeRoofReversed));
            RaisePropertyChanged(nameof(DomeRoofTrack));
            RaisePropertyChanged(nameof(DomeRoofForm));
            RaisePropertyChanged(nameof(DomeRoofLength));
            RaisePropertyChanged(nameof(DomeRoofWidth));
            RaisePropertyChanged(nameof(DomeRoofWall));
            RaisePropertyChanged(nameof(DomeRoofAzimuth));
            RaisePropertyChanged(nameof(DomeRoofTravel));
            RaisePropertyChanged(nameof(DomeRoofPitch));
            RaisePropertyChanged(nameof(DomeRoofSide));
            RaisePropertyChanged(nameof(DomeRoofOverhang));
            RaisePropertyChanged(nameof(DomeRoofThickness));
            RaisePropertyChanged(nameof(DomeRoofTrackLength));
            RaisePropertyChanged(nameof(DomeRoofPosts));
            RaisePropertyChanged(nameof(DomeRoofBeam));
            RaisePropertyChanged(nameof(DomeRoofPierAlong));
            RaisePropertyChanged(nameof(DomeRoofPierAcross));
            RaisePropertyChanged(nameof(DomeHasSlit));
            NotifyRoofColorChanged();
        }
    }
}