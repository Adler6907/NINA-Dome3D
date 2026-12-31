using System;
using System.Windows;

namespace NINA.Dome3D.Controls {
    internal static class SettingsLayout {
        internal static (Rect Fields, Rect View) Regions(Size size) {
            const double Gap=16;
            double w=size.Width,h=size.Height;
            if (w>=910) {
                double left=Math.Clamp(Math.Round(w*.40),490,580);
                double right=w-left-Gap;
                return (new Rect(0,0,left,h),
                        new Rect(left+Gap,0,right,Math.Min(h,Math.Max(460,Math.Round(right*.81)))));
            }
            double top=Math.Min(440,Math.Floor(h*.46));
            return (new Rect(0,top+Gap,w,Math.Max(0,h-top-Gap)),new Rect(0,0,w,top));
        }
    }
}
