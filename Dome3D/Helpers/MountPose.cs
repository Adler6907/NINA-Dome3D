namespace NINA.Dome3D.Helpers {
    internal static class MountPose {
        // RA and sidereal time are in hours, declination and latitude in degrees.
        internal static bool HasCoordinates(double ra,double dec,double siderealTime,double latitude) =>
            ra>=0 && ra<=24 && siderealTime>=0 && siderealTime<=24 &&
            dec>=-90 && dec<=90 && latitude>=-90 && latitude<=90;

        // Rotation about the DEC and RA axis of the model, in degrees. The scene
        // has north at -Y, or south at -Y for a southern site. Seen from the
        // elevated pole the sky turns the other way in the south, so both
        // axes are mirrored there. West is the pier side N.I.N.A. reports.
        internal static (double Dec,double Ra) Angles(double declination,double hourAngle,double latitude,bool west) {
            double dec=(west ? declination : 180-declination)-90;
            double ra=(west ? hourAngle-180 : hourAngle)-90;
            // The mirrored pose of the northern site at the opposite latitude.
            if (latitude<0) {
                dec=90-(west ? -declination : 180+declination);
                ra=-ra;
            }
            return (dec,ra);
        }
    }
}
