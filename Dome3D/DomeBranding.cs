// Dome3D 0.0.3.6 - original dome/telescope logo, theme-aware panel glyph.
using System.Windows.Media;

namespace NINA.Dome3D {
    internal static class DomeBranding {
        // Construct a single filled vector geometry. The NINA toolbar provides
        // the foreground colour according to its active theme and panel state.
        internal static GeometryGroup CreateToolbarIcon() {
            Geometry combined = null;
            void Add(Geometry geometry) {
                combined = combined == null ? geometry :
                    Geometry.Combine(combined,geometry,GeometryCombineMode.Union,null);
            }
            void Stroke(string path,double width) {
                var pen=new Pen(Brushes.White,width) {
                    StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round,
                    LineJoin=PenLineJoin.Round
                };
                Add(Geometry.Parse(path).GetWidenedPathGeometry(pen));
            }

            // Same 48-unit drawing as the packaged colour PNG.
            Stroke("M 5,26 C 5,14.4 13.2,6 24,6 C 34.8,6 43,14.4 43,26 L 43,41 5,41 Z",3.2);
            Stroke("M 24,6 C 33,10 38,17 38,26",2.5);
            Stroke("M 5,26 L 11.5,26",2.3);
            Stroke("M 36,26 L 43,26",2.3);
            Stroke("M 21,28 L 25,33 25,37.5",3.0);
            Stroke("M 19.5,37.5 L 30.5,37.5",2.8);
            Add(Geometry.Parse("M 22.7,14.1 L 30,20.2 20,32.2 12.7,26.1 Z"));
            Stroke("M 22,13.4 L 30.7,20.7",2.3);

            var group=new GeometryGroup { FillRule=FillRule.Nonzero };
            group.Children.Add(combined);
            group.Freeze();
            return group;
        }
    }
}