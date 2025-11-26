using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System;
using System.IO;


namespace SpotifyEditor.Helpers
{
    public static class ScreenshotHelper
    {
      
        public static void SaveUIElementAsPng(UIElement element, string filePath, int? widthOverride = null, int? heightOverride = null)
        {
            if (element == null)
                throw new ArgumentNullException(nameof(element));


            int width = widthOverride ?? (int)((FrameworkElement)element).ActualWidth;
            int height = heightOverride ?? (int)((FrameworkElement)element).ActualHeight;

            if (width <= 0 || height <= 0)
                throw new Exception("Content doesnt rendered yet: ActualWidth / ActualHeight = 0");

            var rtb = new RenderTargetBitmap(
                width,
                height,
                96, 96,
                PixelFormats.Pbgra32);

        
            rtb.Render(element);

      
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

          
            using (var stream = File.Create(filePath))
            {
                encoder.Save(stream);
            }
        }
    }
}
