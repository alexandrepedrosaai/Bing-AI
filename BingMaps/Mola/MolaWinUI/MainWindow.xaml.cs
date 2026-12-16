using Galactic.Mola.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace Galactic.Mola.WinUI;
public sealed partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();
    private async void Load_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var hemisphere = HemisphereBox.SelectedIndex == 0 ? PolarHemisphere.North : PolarHemisphere.South;
            var descriptor = new MolaPolarDescriptor(1440, 1440, hemisphere, 463.0);
            using var raster = new MolaPolarRaster(PathBox.Text, descriptor);
            const int size = 512; byte[] pixels = new byte[size * size * 4];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                double dx = (x - size / 2.0) / (size / 2.0); double dy = (y - size / 2.0) / (size / 2.0);
                double radius = Math.Sqrt(dx * dx + dy * dy); double lat = (hemisphere == PolarHemisphere.North ? 1 : -1) * (90.0 - Math.Min(15.0, radius * 15.0));
                double lon = (Math.Atan2(dx, -dy) * 180.0 / Math.PI + 360.0) % 360.0;
                double? elevation = radius <= 1 ? raster.Sample(lat, lon) : null;
                byte shade = elevation is null ? (byte)0 : (byte)Math.Clamp((elevation.Value + 8000.0) / 16000.0 * 255.0, 0, 255);
                int p = (y * size + x) * 4; pixels[p] = shade; pixels[p + 1] = (byte)Math.Min(255, shade + 28); pixels[p + 2] = (byte)Math.Min(255, shade + 52); pixels[p + 3] = 255;
            }
            var bitmap = new SoftwareBitmap(BitmapPixelFormat.Bgra8, size, size, BitmapAlphaMode.Premultiplied); bitmap.CopyFromBuffer(pixels.AsBuffer());
            var source = new SoftwareBitmapSource(); await source.SetBitmapAsync(bitmap); TileImage.Source = source; StatusText.Text = $"Loaded {hemisphere} polar raster.";
        }
        catch (Exception ex) { StatusText.Text = ex.Message; }
    }
}
