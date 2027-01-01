using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

namespace NINA.Dome3D.Classes {
    internal static class CompassMaterialLoader {
        internal static Material Load(bool southernHemisphere) {
            var bitmap = new BitmapImage();
            using (var stream = File.OpenRead(Model3D.GetCompassFile(southernHemisphere))) {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
            }
            bitmap.Freeze();
            var brush = new ImageBrush(bitmap);
            brush.Freeze();
            var material = new DiffuseMaterial(brush);
            material.Freeze();
            return material;
        }
    }
}
