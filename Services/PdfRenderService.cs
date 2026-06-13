
using ImageMagick;
using ImageMagick.Drawing;
using static System.Net.Mime.MediaTypeNames;

namespace DMS.WebApp.Services
{
    public class PdfRenderService : IPdfRenderService
    {
        public async Task<byte[]> RenderPageAsync(string pdfPath, int pageNumber, string userName)
        {
            return await Task.Run(() =>
            {
                var settings = new MagickReadSettings
                {
                    Density = new Density(200)
                };

                using var images =
                    new MagickImageCollection();

                images.Read(pdfPath, settings);

                using var page =
                    (MagickImage)images[pageNumber];

                page.Format = MagickFormat.Png;

                var watermarkText =
                    $@"CONFIDENTIAL
                    Viewed By: {userName}
                {DateTime.Now:dd-MMM-yyyy HH:mm:ss}";

                for (int y = 200; y < page.Height; y += 350)
                {
                    DrawMarginWatermark(
                        page,
                        65,
                        y,
                        0,
                        watermarkText);

                    DrawMarginWatermark(
                        page,
                        (int)page.Width - 65,
                        y,
                        0,
                        watermarkText);
                }

                var drawables = new Drawables()
                .Gravity(Gravity.Center)
                .FontPointSize(60)
                .FillColor(new MagickColor("rgba(180,180,180,0.45)"))
                .Rotation(-35)
                .Text(0, 0,
                      watermarkText);

                    drawables.Draw(page);

                return page.ToByteArray();
            });
        }

        private void DrawMarginWatermark(
            MagickImage image,
            int x,
            int y,
            double rotation,
            string text)
        {
            new Drawables()
                .FillColor(
                    new MagickColor(
                        "rgba(180,180,180,0.45)"))
                .FontPointSize(18)
                .TextAlignment(TextAlignment.Center)
                .Rotation(rotation)
                .Text(x, y, text)
                .Draw(image);
        }
    }
}
