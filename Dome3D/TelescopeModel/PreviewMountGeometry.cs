using System;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.TelescopeModel {
    internal readonly partial record struct PreviewMountGeometry(
        double WallHeight, double EastWest, double NorthSouth, double UpDown,
        double GemAxis, double LateralAxis, bool IsGem) {
        internal double PivotHeight => WallHeight + UpDown;
        internal bool IsValid(double radius) =>
            double.IsFinite(EastWest) && double.IsFinite(NorthSouth) && double.IsFinite(UpDown) &&
            double.IsFinite(GemAxis) && double.IsFinite(LateralAxis) &&
            double.IsFinite(PivotHeight) && PivotHeight > 30 && PivotHeight < 50000 &&
            EastWest*EastWest + NorthSouth*NorthSouth + UpDown*UpDown < radius*radius &&
            GemAxis >= 0 && GemAxis < 50000 && Math.Abs(LateralAxis) < 50000;

        // The two views use the same validated profile coordinates. The
        // preview supplies a synthetic pose, Imaging uses telescope telemetry.
        internal static (double Height, Vector3D Pivot, double Axis, double Lateral) Place(
                PreviewMountGeometry? calibration,double requested,double rise,double tilt,double arm=0) {
            var m=calibration;
            bool gem=m.HasValue && m.Value.IsGem && m.Value.GemAxis>0;
            // Explicit pier height takes precedence. Only zero selects automatic sizing.
            double height=requested>=300 ? Math.Clamp(requested,300,5000) :
                (m.HasValue ? Math.Clamp(NINA.Dome3D.Classes.EquipmentScene.PierHeight(
                    m.Value.PivotHeight,rise,arm,tilt),300,5000) : 1000);
            double z=NINA.Dome3D.Classes.EquipmentScene.PivotHeight(height,rise,arm,tilt);
            var pivot=m.HasValue ? new Vector3D(-m.Value.EastWest,-m.Value.NorthSouth,z) :
                new Vector3D(0,0,z);
            // Profile horizontal offsets locate the pier centre in this visual model.
            // Compensate the local pier displacement without separating the mount parts.
            // With a bent pier the offsets locate the RA/DEC intersection itself.
            // The foot position follows from the two lengths and the latitude.
            if (!(arm>0)) pivot.Y -= NINA.Dome3D.Classes.EquipmentScene.PierNorthSouthOffset(tilt);
            return (height,pivot,gem ? m.Value.GemAxis : 0,gem ? m.Value.LateralAxis : 0);
        }
    }
}
