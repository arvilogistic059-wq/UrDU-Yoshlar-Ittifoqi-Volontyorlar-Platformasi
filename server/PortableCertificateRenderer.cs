#if NET8_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SkiaSharp;

namespace UrduYoshlarServer
{
    public static class CertificateRenderer
    {
        public static string ToNewUzbek(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            string s = Regex.Replace(input, @"O['‘’ʻ`]", "Ö");
            s = Regex.Replace(s, @"o['‘’ʻ`]", "ö");
            s = Regex.Replace(s, @"G['‘’ʻ`]", "Ğ");
            s = Regex.Replace(s, @"g['‘’ʻ`]", "ğ");
            return s.Replace("SH", "Ş").Replace("Sh", "Ş").Replace("sh", "ş")
                .Replace("CH", "Ç").Replace("Ch", "Ç").Replace("ch", "ç");
        }

        public static byte[] RenderA4LandscapePng(Dictionary<string, object> cert, string clientAssetsDir)
        {
            const int width = 3508, height = 2480;
            string code = JsonHelper.Str(cert, "code");
            string name = JsonHelper.Str(cert, "studentName");
            string faculty = ToNewUzbek(JsonHelper.Str(cert, "faculty"));
            string title = ToNewUzbek(JsonHelper.Str(cert, "eventTitle")).ToUpperInvariant();
            string date = JsonHelper.Str(cert, "issuedAt");
            string year = date.Length >= 4 ? date.Substring(0, 4) : "";
            using (var bitmap = new SKBitmap(width, height))
            using (var canvas = new SKCanvas(bitmap))
            using (var paint = new SKPaint { IsAntialias = true })
            using (var sans = SKTypeface.FromFamilyName("DejaVu Sans", SKFontStyle.Bold))
            using (var serif = SKTypeface.FromFamilyName("DejaVu Serif", SKFontStyle.Bold))
            {
                var green = new SKColor(11, 59, 43);
                var navy = new SKColor(7, 19, 36);
                var gold = new SKColor(197, 155, 67);
                canvas.Clear(new SKColor(245, 249, 251));
                paint.Color = SKColors.White; canvas.DrawRect(116, 116, width - 232, height - 232, paint);
                paint.Color = gold; paint.Style = SKPaintStyle.Stroke; paint.StrokeWidth = 7;
                canvas.DrawRect(116, 116, width - 232, height - 232, paint);
                paint.Style = SKPaintStyle.Fill; paint.Color = green;
                using (var ribbon = new SKPath())
                {
                    ribbon.MoveTo(0, 0); ribbon.LineTo(400, 0); ribbon.LineTo(0, 400); ribbon.Close(); canvas.DrawPath(ribbon, paint);
                }
                using (var ribbon = new SKPath())
                {
                    ribbon.MoveTo(width, 0); ribbon.LineTo(width - 400, 0); ribbon.LineTo(width, 400); ribbon.Close(); canvas.DrawPath(ribbon, paint);
                }
                DrawPolygon(canvas, paint, new SKColor(197, 155, 67), new[] {
                    new SKPoint(0, 350), new SKPoint(350, 0), new SKPoint(420, 0), new SKPoint(0, 420) });
                DrawPolygon(canvas, paint, green, new[] {
                    new SKPoint(0, 540), new SKPoint(164, 1040), new SKPoint(64, height), new SKPoint(0, height) });
                DrawPolygon(canvas, paint, gold, new[] {
                    new SKPoint(0, 770), new SKPoint(112, 1100), new SKPoint(40, height), new SKPoint(0, height),
                    new SKPoint(0, 2040), new SKPoint(64, 1110), new SKPoint(0, 916) });
                DrawPolygon(canvas, paint, green, new[] {
                    new SKPoint(width - 184, 550), new SKPoint(width, 780),
                    new SKPoint(width, 1790), new SKPoint(width - 184, 1540) });
                DrawPolygon(canvas, paint, gold, new[] {
                    new SKPoint(width - 184, 684), new SKPoint(width, 912),
                    new SKPoint(width, 1012), new SKPoint(width - 184, 784) });
                DrawLogo(canvas, paint, Path.Combine(clientAssetsDir, "urdu-uni-logo.png"), 400, 212, 230);
                DrawLogo(canvas, paint, Path.Combine(clientAssetsDir, "urdu-youth-logo.png"), width - 406, 216, 220, true);
                paint.Typeface = sans; paint.Color = green;
                DrawCentered(canvas, paint, "ABU RAYHON BERUNIY NOMIDAGI URGANÇ DAVLAT UNIVERSITETI", width / 2f, 590, 36, width - 850);
                DrawCentered(canvas, paint, "YOŞLAR ITTIFOQI BOŞLANĞIÇ TAŞKILOTI TAŞABBUSI BILAN ÖTKAZILGAN", width / 2f, 650, 34, width - 850);
                DrawCentered(canvas, paint, "\"" + title + "\" LOYIHASIDA", width / 2f, 710, 36, width - 850);
                DrawCentered(canvas, paint, "FAOL IŞTIROK ETGANLIGI UÇUN", width / 2f, 770, 36, width - 850);
                paint.Color = navy;
                DrawCentered(canvas, paint, string.Join(" ", ToNewUzbek(name).ToUpperInvariant().ToCharArray()), width / 2f, 1020, 76, width - 850);
                paint.Typeface = sans; paint.TextSize = 36;
                float pillWidth = Math.Max(460, Math.Min(width - 900, paint.MeasureText(faculty) + 110));
                paint.Color = new SKColor(11, 59, 43, 20);
                canvas.DrawRoundRect(width / 2f - pillWidth / 2, 1092, pillWidth, 86, 43, 43, paint);
                paint.Color = green;
                DrawCentered(canvas, paint, faculty, width / 2f, 1148, 36, width - 1000);
                paint.Typeface = serif;
                DrawCentered(canvas, paint, "S E R T I F I K A T", width / 2f, 1390, 130, width - 700);
                DrawCentered(canvas, paint, "bilan taqdirlanadi", width / 2f, 1570, 48, width - 700);
                paint.Color = gold; paint.StrokeWidth = 4; canvas.DrawLine(350, 1954, width - 350, 1954, paint);
                DrawVerificationMatrix(canvas, paint, JsonHelper.Str(cert, "verificationUrl"), 352, 2010);
                paint.Typeface = sans; paint.Color = navy; paint.TextSize = 38;
                canvas.DrawText("Tasdiqlaş kodi: " + code, 700, 2080, paint);
                canvas.DrawText("Berilgan sana: " + date, 700, 2170, paint);
                DrawCentered(canvas, paint, "Urganç – " + year, width / 2f, 2240, 36, 500);
                paint.Color = gold; canvas.DrawCircle(width - 450, 2135, 112, paint);
                paint.Color = SKColors.White;
                DrawCentered(canvas, paint, "UrDU", width - 450, 2130, 34, 180);
                DrawCentered(canvas, paint, year, width - 450, 2175, 28, 180);
                using (var image = SKImage.FromBitmap(bitmap))
                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                    return AddPrintResolution(data.ToArray());
            }
        }

        private static byte[] AddPrintResolution(byte[] png)
        {
            // PNG pHYs: 11811 pixels per metre is approximately 300 DPI.
            byte[] chunk = { 0, 0, 0, 9, 112, 72, 89, 115, 0, 0, 46, 35, 0, 0, 46, 35, 1, 0, 0, 0, 0 };
            uint crc = 0xffffffffu;
            for (int i = 4; i < 17; i++)
            {
                crc ^= chunk[i];
                for (int bit = 0; bit < 8; bit++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xedb88320u : crc >> 1;
            }
            crc ^= 0xffffffffu;
            chunk[17] = (byte)(crc >> 24); chunk[18] = (byte)(crc >> 16);
            chunk[19] = (byte)(crc >> 8); chunk[20] = (byte)crc;
            using (var output = new MemoryStream(png.Length + chunk.Length))
            {
                output.Write(png, 0, 33); // Signature and IHDR chunk.
                output.Write(chunk, 0, chunk.Length);
                output.Write(png, 33, png.Length - 33);
                return output.ToArray();
            }
        }

        private static void DrawCentered(SKCanvas canvas, SKPaint paint, string text, float x, float baseline, float size, float maxWidth)
        {
            paint.TextSize = size;
            float measured = paint.MeasureText(text);
            if (measured > maxWidth) paint.TextSize *= maxWidth / measured;
            canvas.DrawText(text, x - paint.MeasureText(text) / 2, baseline, paint);
        }

        private static void DrawPolygon(SKCanvas canvas, SKPaint paint, SKColor color, SKPoint[] points)
        {
            using (var path = new SKPath())
            {
                path.MoveTo(points[0]);
                for (int i = 1; i < points.Length; i++) path.LineTo(points[i]);
                path.Close(); paint.Color = color; canvas.DrawPath(path, paint);
            }
        }

        private static void DrawLogo(SKCanvas canvas, SKPaint paint, string path, float x, float y, float h, bool alignRight = false)
        {
            if (!File.Exists(path)) return;
            using (var logo = SKBitmap.Decode(path))
            {
                if (logo == null) return;
                paint.Color = SKColors.White;
                float w = logo.Width * h / logo.Height;
                if (alignRight) x -= w;
                canvas.DrawBitmap(logo, new SKRect(x, y, x + w, y + h), paint);
            }
        }

        private static void DrawVerificationMatrix(SKCanvas canvas, SKPaint paint, string url, float x, float y)
        {
            var matrix = VerificationQr.Matrix(url);
            paint.Color = SKColors.White; canvas.DrawRect(x, y, 288, 288, paint);
            paint.Color = new SKColor(7, 19, 36);
            paint.IsAntialias = false;
            int cell = Math.Max(1, 288 / matrix.Count);
            int offset = (288 - cell * matrix.Count) / 2;
            for (int row = 0; row < matrix.Count; row++)
                for (int col = 0; col < matrix.Count; col++)
                    if (matrix[row][col]) canvas.DrawRect(x + offset + col * cell, y + offset + row * cell, cell, cell, paint);
            paint.IsAntialias = true;
        }
    }
}
#endif
