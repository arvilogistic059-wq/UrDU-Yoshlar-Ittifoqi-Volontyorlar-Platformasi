using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Text.RegularExpressions;

namespace UrduYoshlarServer
{
    public static class CertificateRenderer
    {
        public static string ToNewUzbek(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            string s = input;
            s = Regex.Replace(s, @"O['‘’ʻ`]", "Ö");
            s = Regex.Replace(s, @"o['‘’ʻ`]", "ö");
            s = Regex.Replace(s, @"G['‘’ʻ`]", "Ğ");
            s = Regex.Replace(s, @"g['‘’ʻ`]", "ğ");
            s = s.Replace("SH", "Ş").Replace("Sh", "Ş").Replace("sh", "ş");
            s = s.Replace("CH", "Ç").Replace("Ch", "Ç").Replace("ch", "ç");
            return s;
        }

        private static Image LoadImageNoLock(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            var ms = new MemoryStream(bytes);
            return Image.FromStream(ms);
        }

        private static GraphicsPath CreatePillPath(float x, float y, float w, float h)
        {
            var gp = new GraphicsPath();
            gp.AddArc(x, y, h, h, 90, 180);
            gp.AddArc(x + w - h, y, h, h, 270, 180);
            gp.CloseFigure();
            return gp;
        }

        public static byte[] RenderA4LandscapePng(Dictionary<string, object> cert, string clientAssetsDir)
        {
            const int W = 3508; // 297mm @ 300 DPI
            const int H = 2480; // 210mm @ 300 DPI

            string code = JsonHelper.Str(cert, "code", "URDU-2026-0001");
            string studentNameRaw = JsonHelper.Str(cert, "studentName", "Talaba");
            string facultyRaw = JsonHelper.Str(cert, "faculty", "UrDU");
            string eventTitleRaw = JsonHelper.Str(cert, "eventTitle", "Volontyorlik loyihasi");
            string issuedAt = JsonHelper.Str(cert, "issuedAt", DateTime.Now.ToString("yyyy-MM-dd"));
            string year = issuedAt.Length >= 4 ? issuedAt.Substring(0, 4) : "2026";

            string stName = ToNewUzbek(studentNameRaw).ToUpperInvariant();
            string spacedName = string.Join(" ", stName.ToCharArray());
            string stFaculty = ToNewUzbek(facultyRaw);
            string evTitle = ToNewUzbek(eventTitleRaw).ToUpperInvariant();

            using (var bmp = new Bitmap(W, H, PixelFormat.Format32bppArgb))
            {
                bmp.SetResolution(300f, 300f);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                    var fullRect = new Rectangle(0, 0, W, H);
                    using (var cardGrad = new LinearGradientBrush(fullRect, Color.White, Color.FromArgb(242, 247, 251), 135f))
                    {
                        g.FillRectangle(cardGrad, fullRect);
                    }

                    // Subtle diagonal sheen bands
                    using (var b1 = new SolidBrush(Color.FromArgb(8, 11, 59, 43)))
                    using (var b2 = new SolidBrush(Color.FromArgb(7, 0, 119, 230)))
                    {
                        g.FillPolygon(b1, new[] { new Point(640, 0), new Point(1120, 0), new Point(0, 1120), new Point(0, 640) });
                        g.FillPolygon(b2, new[] { new Point(1840, 0), new Point(2320, 0), new Point(440, H), new Point(0, H) });
                    }

                    // Gold inner frame
                    int ip = 116;
                    int iw = W - ip * 2;
                    int ih = H - ip * 2;
                    using (var frameBg = new SolidBrush(Color.FromArgb(212, 255, 255, 255)))
                    using (var goldBorderPen = new Pen(Color.FromArgb(197, 155, 67), 6.5f))
                    {
                        g.FillRectangle(frameBg, ip, ip, iw, ih);
                        g.DrawRectangle(goldBorderPen, ip, ip, iw, ih);
                    }

                    // Architectural side ribbons
                    using (var fgLeftBrush = new LinearGradientBrush(new Rectangle(0, 0, 360, H), Color.FromArgb(11, 59, 43), Color.FromArgb(4, 34, 24), 45f))
                    using (var fgRightBrush = new LinearGradientBrush(new Rectangle(W - 400, 0, 400, 720), Color.FromArgb(11, 59, 43), Color.FromArgb(0, 77, 128), 135f))
                    using (var goldRibBrush = new LinearGradientBrush(fullRect, Color.FromArgb(180, 133, 44), Color.FromArgb(245, 226, 168), 120f))
                    {
                        // Top-left corner
                        g.FillPolygon(fgRightBrush, new[] { new Point(0, 0), new Point(350, 0), new Point(0, 350) });
                        g.FillPolygon(goldRibBrush, new[] { new Point(0, 350), new Point(350, 0), new Point(420, 0), new Point(0, 420) });

                        // Left tapered ribbon (clear of QR code)
                        g.FillPolygon(fgLeftBrush, new[] { new Point(0, 540), new Point(164, 1040), new Point(64, H), new Point(0, H) });
                        g.FillPolygon(goldRibBrush, new[] {
                            new Point(0, 770), new Point(112, 1100), new Point(40, H),
                            new Point(0, H), new Point(0, 2040), new Point(64, 1110), new Point(0, 916)
                        });

                        // Top-right corner
                        g.FillPolygon(fgRightBrush, new[] { new Point(W - 350, 0), new Point(W, 0), new Point(W, 630), new Point(W - 350, 230) });
                        g.FillPolygon(goldRibBrush, new[] { new Point(W - 200, 0), new Point(W, 0), new Point(W, 208) });

                        // Mid-right ribbon
                        g.FillPolygon(fgLeftBrush, new[] { new Point(W - 184, 550), new Point(W, 780), new Point(W, 1790), new Point(W - 184, 1540) });
                        g.FillPolygon(goldRibBrush, new[] { new Point(W - 184, 684), new Point(W, 912), new Point(W, 1012), new Point(W - 184, 784) });
                    }

                    // Both logos freely placed at top
                    string uniPath = Path.Combine(clientAssetsDir, "urdu-uni-logo.png");
                    string youthPath = Path.Combine(clientAssetsDir, "urdu-youth-logo.png");
                    if (File.Exists(uniPath))
                    {
                        using (var uniImg = LoadImageNoLock(uniPath))
                        {
                            int uh = 228;
                            int uw = (int)(uniImg.Width * (uh / (double)uniImg.Height));
                            g.DrawImage(uniImg, ip + 290, ip + 96, uw, uh);
                        }
                    }
                    if (File.Exists(youthPath))
                    {
                        using (var ythImg = LoadImageNoLock(youthPath))
                        {
                            int yh = 216;
                            int yw = (int)(ythImg.Width * (yh / (double)ythImg.Height));
                            g.DrawImage(ythImg, ip + iw - 290 - yw, ip + 100, yw, yh);
                        }
                    }

                    float cx = W / 2f;
                    var sfCenter = new StringFormat { Alignment = StringAlignment.Center };

                    using (var bCit = new SolidBrush(Color.FromArgb(11, 31, 23)))
                    using (var bForest = new SolidBrush(Color.FromArgb(11, 59, 43)))
                    using (var bSlate = new SolidBrush(Color.FromArgb(51, 65, 85)))
                    using (var bNavy = new SolidBrush(Color.FromArgb(7, 19, 36)))
                    using (var bMuted = new SolidBrush(Color.FromArgb(91, 107, 128)))
                    {
                        // Upper citation
                        float citSize = evTitle.Length > 85 ? 31f : 36f;
                        string citText =
                            "ABU RAYHON BERUNIY NOMIDAGI URGANÇ DAVLAT UNIVERSITETI\n" +
                            "YOŞLAR ITTIFOQI BOŞLANĞIÇ TAŞKILOTI TAŞABBUSI BILAN ÖTKAZILGAN\n" +
                            "\"" + evTitle + "\" LOYIHASIDA\n" +
                            "FAOL IŞTIROK ETGANLIGI UÇUN";

                        using (var fCit = new Font("Segoe UI", citSize, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            var citRect = new RectangleF(ip + 240, ip + 388, iw - 480, 340);
                            g.DrawString(citText, fCit, bCit, citRect, sfCenter);
                        }

                        // Recipient Name
                        float nameSize = spacedName.Length > 42 ? 60f : 74f;
                        using (var fName = new Font("Segoe UI", nameSize, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            g.DrawString(spacedName, fName, bNavy, cx, ip + 784, sfCenter);
                        }

                        // Faculty Pill
                        using (var fFac = new Font("Segoe UI", 33f, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            SizeF facSz = g.MeasureString(stFaculty, fFac);
                            float pillW = Math.Max(460f, facSz.Width + 110f);
                            float pillH = 86f;
                            float px = cx - pillW / 2f;
                            float py = ip + 946f;
                            using (var pp = CreatePillPath(px, py, pillW, pillH))
                            using (var pFill = new SolidBrush(Color.FromArgb(20, 11, 59, 43)))
                            using (var pStroke = new Pen(Color.FromArgb(65, 11, 59, 43), 2.4f))
                            {
                                g.FillPath(pFill, pp);
                                g.DrawPath(pStroke, pp);
                            }
                            g.DrawString(stFaculty, fFac, bForest, cx, py + 18, sfCenter);
                        }

                        // SERTIFIKAT & bilan taqdirlanadi
                        using (var fTitle = new Font("Georgia", 128f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (var fAward = new Font("Georgia", 46f, FontStyle.Regular, GraphicsUnit.Pixel))
                        {
                            g.DrawString("S E R T I F I K A T", fTitle, bForest, cx, ip + 1115, sfCenter);
                            g.DrawString("bilan taqdirlanadi", fAward, bSlate, cx, ip + 1345, sfCenter);
                        }

                        // Footer divider
                        int fy = ip + ih - 410;
                        using (var footPen = new Pen(Color.FromArgb(90, 197, 155, 67), 3.6f))
                        {
                            g.DrawLine(footPen, ip + 230, fy, ip + iw - 230, fy);
                        }

                        // QR Code (matching JS FNV-1a 21x21 matrix)
                        int qrSize = 288;
                        int qrX = ip + 236;
                        int qrY = fy + 56;
                        using (var qrPen = new Pen(Color.FromArgb(203, 213, 225), 3f))
                        {
                            g.FillRectangle(Brushes.White, qrX, qrY, qrSize, qrSize);
                            g.DrawRectangle(qrPen, qrX, qrY, qrSize, qrSize);
                        }

                        string seed = code + studentNameRaw;
                        uint hash = 2166136261u;
                        for (int i = 0; i < seed.Length; i++)
                        {
                            hash ^= seed[i];
                            hash *= 16777619u;
                        }
                        const int grid = 21;
                        float cell = 12.4f;
                        float ox = qrX + 14f;
                        float oy = qrY + 14f;
                        for (int row = 0; row < grid; row++)
                        {
                            for (int col = 0; col < grid; col++)
                            {
                                bool isFinder = (row < 7 && col < 7) || (row < 7 && col >= grid - 7) || (row >= grid - 7 && col < 7);
                                bool on;
                                if (isFinder)
                                {
                                    int lr = row >= grid - 7 ? row - (grid - 7) : row;
                                    int lc = col >= grid - 7 ? col - (grid - 7) : col;
                                    on = lr == 0 || lr == 6 || lc == 0 || lc == 6 || (lr >= 2 && lr <= 4 && lc >= 2 && lc <= 4);
                                }
                                else
                                {
                                    hash = (hash ^ (uint)(row * 31 + col)) * 16777619u;
                                    on = (hash % 2u) == 0u;
                                }
                                if (on)
                                {
                                    g.FillRectangle(bNavy, ox + col * cell, oy + row * cell, cell, cell);
                                }
                            }
                        }

                        // Tasdiqlash kodi + Berilgan sana directly below it
                        int codeX = qrX + qrSize + 52;
                        using (var fSm = new Font("Segoe UI", 29f, FontStyle.Regular, GraphicsUnit.Pixel))
                        using (var fSmBold = new Font("Segoe UI", 30f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (var fCode = new Font("Consolas", 38f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (var codeBg = new SolidBrush(Color.FromArgb(239, 246, 255)))
                        using (var codeBorder = new Pen(Color.FromArgb(191, 219, 254), 3.2f))
                        using (var codeFg = new SolidBrush(Color.FromArgb(30, 64, 175)))
                        {
                            g.DrawString("Tasdiqlaş kodi", fSm, bMuted, codeX, fy + 56);
                            g.FillRectangle(codeBg, codeX, fy + 122, 520, 96);
                            g.DrawRectangle(codeBorder, codeX, fy + 122, 520, 96);
                            g.DrawString(code, fCode, codeFg, codeX + 32, fy + 144);
                            g.DrawString("Berilgan sana: ", fSm, bMuted, codeX, fy + 252);
                            g.DrawString(issuedAt, fSmBold, bNavy, codeX + 240, fy + 250);
                        }

                        // Center City - Year
                        using (var fCity = new Font("Segoe UI", 36f, FontStyle.Bold, GraphicsUnit.Pixel))
                        {
                            g.DrawString("Urganç – " + year, fCity, bForest, cx, fy + 244, sfCenter);
                        }

                        // All-Gold Rosette Seal (bottom-right)
                        int sx = ip + iw - 350;
                        int sy = fy + 168;
                        using (var ribLBrush = new SolidBrush(Color.FromArgb(197, 148, 45)))
                        using (var ribRBrush = new SolidBrush(Color.FromArgb(158, 109, 17)))
                        using (var sealGrad = new LinearGradientBrush(new Rectangle(sx - 108, sy - 108, 216, 216), Color.FromArgb(255, 240, 168), Color.FromArgb(158, 109, 17), 45f))
                        using (var innerGoldGrad = new LinearGradientBrush(new Rectangle(sx - 70, sy - 70, 140, 140), Color.FromArgb(212, 155, 40), Color.FromArgb(124, 83, 9), 45f))
                        using (var penOuter = new Pen(Color.FromArgb(255, 247, 214), 5.6f))
                        using (var penDash = new Pen(Color.FromArgb(255, 249, 226), 3.2f))
                        using (var penInner = new Pen(Color.FromArgb(255, 240, 168), 4f))
                        using (var fSeal1 = new Font("Segoe UI", 27f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (var fSeal2 = new Font("Segoe UI", 21f, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (var bCream1 = new SolidBrush(Color.FromArgb(255, 251, 235)))
                        using (var bCream2 = new SolidBrush(Color.FromArgb(254, 243, 199)))
                        {
                            penDash.DashStyle = DashStyle.Dash;
                            g.FillPolygon(ribLBrush, new[] {
                                new Point(sx - 50, sy + 68), new Point(sx - 84, sy + 188),
                                new Point(sx - 40, sy + 156), new Point(sx - 12, sy + 192), new Point(sx, sy + 72)
                            });
                            g.FillPolygon(ribRBrush, new[] {
                                new Point(sx + 50, sy + 68), new Point(sx + 84, sy + 188),
                                new Point(sx + 40, sy + 156), new Point(sx + 12, sy + 192), new Point(sx, sy + 72)
                            });

                            g.FillEllipse(sealGrad, sx - 108, sy - 108, 216, 216);
                            g.DrawEllipse(penOuter, sx - 108, sy - 108, 216, 216);
                            g.DrawEllipse(penDash, sx - 88, sy - 88, 176, 176);
                            g.FillEllipse(innerGoldGrad, sx - 70, sy - 70, 140, 140);
                            g.DrawEllipse(penInner, sx - 70, sy - 70, 140, 140);

                            g.DrawString("UrDU", fSeal1, bCream1, sx, sy - 34, sfCenter);
                            g.DrawString(year, fSeal2, bCream2, sx, sy + 8, sfCenter);
                        }
                    }
                }

                using (var ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }
    }
}
