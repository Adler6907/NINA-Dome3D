﻿// Dome3D 0.0.6.0 - visual mount calibration; not a clearance model.
using System;
using NINA.Dome3D.Classes;
using NINA.Profile;
using NINA.Profile.Interfaces;
using NINA.Dome3D.Helpers;
using System.Windows.Media;
using ModelFiles = NINA.Dome3D.Classes.Model3D;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.TelescopeModel {
    internal readonly partial record struct PreviewMountGeometry {
        internal static PreviewMountGeometry Read(IDomeSettings settings,double wallHeight,bool south) {
            double sign=south ? -1.0 : 1.0;
            string mountType=settings.GetType().GetProperty("MountType")?.GetValue(settings)?.ToString();
            object side=settings.GetType().GetProperty("LateralAxis_mm")?.GetValue(settings);
            return new PreviewMountGeometry(wallHeight,sign*settings.ScopePositionEastWest_mm,
                sign*settings.ScopePositionNorthSouth_mm,settings.ScopePositionUpDown_mm,
                settings.GemAxis_mm,side is double mm ? mm : 0,
                string.Equals(mountType,"EQUATORIAL",StringComparison.OrdinalIgnoreCase));
        }
    }

    public partial class DomeModelVM {
        private readonly EquipmentScene _equipment = new EquipmentScene();
        private RigSettings? _shown;
        private PreviewMountGeometry? _mountCalibration;
        
        public Model3DGroup SupportModel { get; private set; }
        public Model3DGroup DriveModel { get; private set; }
        public Vector3D MountTranslation { get; private set; }
        public double RigTilt { get; private set; }
        public double GroundZ { get; private set; }

        private void SetMountCalibration(PreviewMountGeometry? value) {
            if (_mountCalibration==value) return;
            _mountCalibration=value;
            try { UpdateEquipment(); }
            catch (Exception ex) { NINA.Core.Utility.Logger.Error(ex); }
        }

        // Called on the WPF dispatcher. Tracking changes only the bound angles.
        // Recreate groups solely when the physical setup or appearance changed.
        private void UpdateEquipment(bool force=false) {
            if (_domeDisposed) return;
            var style=_pluginOptions.GetValueEnum(PluginOptions.OTAStyle,Model3DType.Default);
            var paint=_pluginOptions.GetValueColor(PluginOptions.ModelColor,Colors.Red);
            var pierPaint=_pluginOptions.GetValueColor(DomePreviewOptions.DomePierColor, DomePreviewOptions.DefaultPierColor);
            double requested=PreviewValue(DomePreviewOptions.DomePierHeight,1000,0,5000);
            double rise=PreviewValue(DomePreviewOptions.DomeMountRise,330,260,650);
            double foot=PreviewValue(DomePreviewOptions.DomePierFoot,0,0,2000);
            double top=PreviewValue(DomePreviewOptions.DomePierTop,300,240,600);
            double lat=_profileService.ActiveProfile?.AstrometrySettings.Latitude ?? 0;
            double polar=_pluginOptions.GetValueBoolean("DomePolarAuto",true)
                ? (double.IsFinite(lat) && Math.Abs(lat)<=90 ? Math.Abs(lat) : 51)
                : PreviewValue("DomePolarAltitude",51,0,90);
            double tilt=-polar + PreviewValue(PluginOptions.ZOffset,0,-360,360);
            double arm=_pluginOptions.GetValueBoolean(DomePreviewOptions.DomeBentPier,false)
                ? PreviewValue(DomePreviewOptions.DomePierArm,600,300,3000) : 0;
            double armWidth=PreviewValue(DomePreviewOptions.DomePierArmWidth,240,160,600);
            var (height,pivot,axis,lateral)=PreviewMountGeometry.Place(_mountCalibration,requested,rise,tilt,arm);
            if (_domeScene is RoofScene building) pivot+=building.Settings.PierShift(building.Appearance.SouthernHemisphere);
            SideTube? side=null;
            if (_pluginOptions.GetValueBoolean(DomePreviewOptions.DomeSideBySide,false))
                side=SideTube.Place(
                    ModelFiles.GetModelFile(_pluginOptions.GetValueEnum(DomePreviewOptions.DomeOta2Style,Model3DType.Refractor)),
                    _pluginOptions.GetValueColor(DomePreviewOptions.DomeOta2Color,DomePreviewOptions.DefaultSecondColor),
                    PreviewValue(DomePreviewOptions.DomeOta2Length,0,0,10000),
                    PreviewValue(DomePreviewOptions.DomeOta2Diameter,0,0,10000),
                    PreviewValue(DomePreviewOptions.DomeOta2Camera,110,40,220),
                    PreviewValue(DomePreviewOptions.DomeOtaOffset,150,0,2000),
                    PreviewValue(DomePreviewOptions.DomeOta2Offset,270,0,2000),
                    _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeSideSwap,false),
                    PreviewValue(DomePreviewOptions.DomeOta2Shift,0,-1000,1000),
                    PreviewValue(DomePreviewOptions.DomeOta2Train,245,100,2000),
                    PreviewValue(DomePreviewOptions.DomeOta2TrainAngle,0,0,360));
            PiggyTube? piggy=null;
            if (_pluginOptions.GetValueBoolean(DomePreviewOptions.DomePiggyback,false))
                piggy=new PiggyTube(
                    ModelFiles.GetModelFile(_pluginOptions.GetValueEnum(DomePreviewOptions.DomePiggyStyle,Model3DType.Refractor)),
                    _pluginOptions.GetValueColor(DomePreviewOptions.DomePiggyColor,DomePreviewOptions.DefaultSecondColor),
                    PreviewValue(DomePreviewOptions.DomePiggyLength,0,0,10000),
                    PreviewValue(DomePreviewOptions.DomePiggyDiameter,0,0,10000),
                    PreviewValue(DomePreviewOptions.DomePiggyCamera,110,40,220),
                    PreviewValue(DomePreviewOptions.DomePiggyShift,0,-1000,1000),
                    PreviewValue(DomePreviewOptions.DomePiggyTrain,245,100,2000),
                    _pluginOptions.GetValueBoolean(DomePreviewOptions.DomePiggyOnSecond,false),
                    PreviewValue(DomePreviewOptions.DomePiggyAngle,0,0,360),
                    PreviewValue(DomePreviewOptions.DomePiggyTrainAngle,0,0,360));
            var settings=new RigSettings(height,top,foot>=240 ? foot : 0,rise,
                PreviewValue(DomePreviewOptions.DomeCameraDiameter,110,40,220),
                PreviewValue(DomePreviewOptions.DomeOtaLength,0,0,10000),
                PreviewValue(DomePreviewOptions.DomeOtaDiameter,0,0,10000),
                axis,lateral,tilt,paint,pierPaint,ModelFiles.GetModelFile(style),arm,armWidth,
                _pluginOptions.GetValueBoolean(DomePreviewOptions.DomeRoundPier,false),side,
                PreviewValue(DomePreviewOptions.DomeOtaShift,0,-1000,1000),
                PreviewValue(DomePreviewOptions.DomeTrainLength,245,100,2000),piggy,
                PreviewValue(DomePreviewOptions.DomeTrainAngle,0,0,360));
            // Dome, compass and grid share the fixed floor at Z=0.
            double ground=0;
            if (MountTranslation!=pivot) {
                MountTranslation=pivot;
                RaisePropertyChanged(nameof(MountTranslation));
            }
            if (GroundZ!=ground) {
                GroundZ=ground;
                RaisePropertyChanged(nameof(GroundZ));
            }
            if (!force && _shown==settings) return;
            var built=_equipment.Build(settings);
            SupportModel=built.Stand;
            DriveModel=built.Drive;
            Model=built.Tube;
            RigTilt=tilt;
            _shown=settings;
            RaisePropertyChanged(nameof(SupportModel));
            RaisePropertyChanged(nameof(DriveModel));
            RaisePropertyChanged(nameof(Model));
            RaisePropertyChanged(nameof(RigTilt));
            NINA.Core.Utility.Logger.Info($"Dome3D equipment: {style}, pier {height:F0} mm, arm {arm:F0} mm, camera {settings.Camera:F0} mm, pivot Z {pivot.Z:F0} mm.");
        }
    }
}
