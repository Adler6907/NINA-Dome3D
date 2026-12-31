using NINA.Core.Enum;
using NINA.Core.Utility;
using NINA.Equipment.Equipment.MyTelescope;
using System;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Helpers {
    public static class Position {
        public static Vector3D TelescopeInfoToXYZ(TelescopeInfo telescopeInfo, bool useSideOfPier) {
            var elevation = -Math.Abs(telescopeInfo.SiteLatitude);
            var hourAngleDeg = GetHourAngleDegree(telescopeInfo);
            var sopWest = UseWestCoordinates(telescopeInfo, useSideOfPier);
            if (sopWest) {
                Logger.Debug("Using west coordinates");
            }
            var (dec, ra) = MountPose.Angles(telescopeInfo.Declination, hourAngleDeg, telescopeInfo.SiteLatitude, sopWest);
            Logger.Trace($"UseSideOfPier={useSideOfPier} HourAngle={hourAngleDeg} RA={telescopeInfo.RightAscension} X={dec} Y={ra} elevation={elevation} Use west?={sopWest} Telescope SOP={telescopeInfo.SideOfPier}");

            return new Vector3D(dec, ra, elevation);
        }

        private static bool UseWestCoordinates(TelescopeInfo telescopeInfo, bool useSideOfPier) {
            if (useSideOfPier) {
                if (telescopeInfo.SideOfPier != PierSide.pierUnknown) {
                    return telescopeInfo.SideOfPier == PierSide.pierWest;
                }
            }

            var hourAngleDeg = GetHourAngleDegree(telescopeInfo);
            if (hourAngleDeg < 180) {
                return false;
            }

            return true;
        }

        private static double GetHourAngleDegree(TelescopeInfo telescopeInfo) {
            var hourAngleDeg = (telescopeInfo.SiderealTime - telescopeInfo.RightAscension) * 15.0;
            while(hourAngleDeg < 0) {
                hourAngleDeg += 360.0;
            }

            return hourAngleDeg;
        }
    }
}
