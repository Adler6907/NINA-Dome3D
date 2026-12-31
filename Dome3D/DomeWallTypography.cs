// Dome3D 0.0.3.7 - installed Windows fonts and single-layer glyph textures.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D {
    internal static class DomeWallTypography {
        internal const string DefaultFamily = "Segoe UI";
        internal const double DefaultHeight = 180.0; // mm, visible glyph height
        internal const double MinHeight = 10.0;
        internal const double MaxHeight = 5000.0;
        private const string CompassLetters = "NESW";

        // Only families with a usable normal face and all four compass glyphs
        // are listed. Font data stays installed locally on Windows.
        private static readonly Lazy<string[]> Families = new Lazy<string[]>(LoadFamilies);
        internal static string[] InstalledFamilies => Families.Value;

        private static Typeface NormalFace(FontFamily family) =>
            new Typeface(family,FontStyles.Normal,FontWeights.Normal,FontStretches.Normal);

        private static bool HasCompassGlyphs(FontFamily family) {
            try {
                if (!NormalFace(family).TryGetGlyphTypeface(out GlyphTypeface glyphs) || glyphs.Symbol)
                    return false;
                return CompassLetters.All(c => glyphs.CharacterToGlyphMap.TryGetValue(c,out ushort index) && index != 0);
            } catch (Exception) {
                // A broken or inaccessible local font must not prevent use of others.
                return false;
            }
        }

        private static string[] LoadFamilies() {
            try {
                var families = Fonts.SystemFontFamilies
                    .Where(HasCompassGlyphs)
                    .Select(x => x.Source)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x,StringComparer.CurrentCultureIgnoreCase)
                    .ToArray();
                if (families.Length > 0) return families;
            } catch (Exception ex) {
                System.Diagnostics.Trace.TraceWarning("Dome3D: font enumeration failed: " + ex.Message);
            }
            return new[] { DefaultFamily };
        }

        internal static string ResolveFamily(string requested) {
            var names = InstalledFamilies;
            return names.FirstOrDefault(n => string.Equals(n,requested,StringComparison.OrdinalIgnoreCase))
                ?? names.FirstOrDefault(n => string.Equals(n,DefaultFamily,StringComparison.OrdinalIgnoreCase))
                ?? names[0];
        }

        // The visible glyph is rasterized exactly once onto a transparent,
        // anti-aliased bitmap, independent of geometry tessellation.
        // Width and padding are expressed relative to the visible ink height.
        internal sealed record Glyph(Material Material, double InkAspect,
            double TextureWidth, double TextureHeight, double Padding);

        // While dragging geometry controls, reuse the four frozen compass
        // textures. Never retain a list of previous fonts or opacity levels.
        [ThreadStatic]
        private static Dictionary<char,(string Family, byte Alpha, Glyph Texture)> lastGlyphs;

        internal static Glyph MakeGlyph(char letter,string family,byte alpha) {
            try {
                lastGlyphs ??= new Dictionary<char,(string,byte,Glyph)>();
                if (lastGlyphs.TryGetValue(letter,out var entry) &&
                    entry.Family==family && entry.Alpha==alpha) return entry.Texture;
                var glyph=Rasterize(letter,ResolveFamily(family),alpha);
                if (glyph!=null) lastGlyphs[letter]=(family,alpha,glyph);
                return glyph;
            } catch (Exception ex) {
                System.Diagnostics.Trace.TraceWarning("Dome3D: glyph failed for " + family + ": " + ex.Message);
                try { return Rasterize(letter,DefaultFamily,alpha); }
                catch (Exception fallback) {
                    System.Diagnostics.Trace.TraceWarning("Dome3D: fallback glyph failed: " + fallback.Message);
                    return null;
                }
            }
        }

        private static Glyph Rasterize(char letter,string family,byte alpha) {
            var font = NormalFace(new FontFamily(family));
            // Build actual filled font outlines, then rasterize the whole letter
            // as a single texture: no overlapping semi-transparent stroke joins.
            var formatted = new FormattedText(letter.ToString(),CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,font,100.0,Brushes.White,1.0);
            Geometry outline = formatted.BuildGeometry(new Point(0,0));
            Rect bounds = outline.Bounds;
            if (bounds.IsEmpty || bounds.Width <= 0 || bounds.Height <= 0 ||
                !double.IsFinite(bounds.Width) || !double.IsFinite(bounds.Height)) return null;

            const int pixels = 768;
            const double pad = 4;
            double scale = (pixels - 2*pad)/Math.Max(bounds.Width,bounds.Height);
            int width = Math.Max(1,(int)Math.Ceiling(bounds.Width*scale+2*pad));
            int height = Math.Max(1,(int)Math.Ceiling(bounds.Height*scale+2*pad));
            var bitmap = new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
            var visual = new DrawingVisual();
            var paint = new SolidColorBrush(Color.FromArgb(alpha,213,230,238));
            paint.Freeze();
            using (DrawingContext dc = visual.RenderOpen()) {
                dc.PushTransform(new MatrixTransform(scale,0,0,scale,
                    pad-bounds.X*scale,pad-bounds.Y*scale));
                dc.DrawGeometry(paint,null,outline);
                dc.Pop();
            }
            bitmap.Render(visual);
            bitmap.Freeze();
            var brush = new ImageBrush(bitmap) {
                Stretch=Stretch.Fill, TileMode=TileMode.None,
                Viewbox=new Rect(0,0,1,1), ViewboxUnits=BrushMappingMode.RelativeToBoundingBox,
                Viewport=new Rect(0,0,1,1), ViewportUnits=BrushMappingMode.RelativeToBoundingBox
            };
            // ImageBrush alpha comes from the actual bitmap; do not apply
            // opacity twice. Emissive paint matches the existing wall scale.
            brush.Freeze();
            var material = new EmissiveMaterial(brush);
            material.Freeze();
            double inkHeight = bounds.Height*scale;
            return new Glyph(material,bounds.Width/bounds.Height,width/inkHeight,height/inkHeight,pad/inkHeight);
        }
    }
}