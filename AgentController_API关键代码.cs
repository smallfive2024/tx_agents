
using DocumentFormat.OpenXml.EMMA;
using EntityV2;
using Microsoft.AspNetCore.Mvc;
using NGifWindows;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using ToolV2;

namespace ApiV2.Controllers
{
    /// <summary>
    /// 智能体
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public partial class AgentController : Controller
    {
        /// <summary>
        /// 输入html文件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiResultModel> ToHtml(ToHtmlModel model)
        {
            string rootPath = Path.Combine(Directory.GetCurrentDirectory());
            string folderPath = $"{rootPath.BackSlash()}\\wwwroot\\Resume\\";

            if (Directory.Exists(folderPath) == false)
            {
                Directory.CreateDirectory(folderPath);
            }

            // 文件保存路径
            string filePath = $"{Guid.NewGuid().ToString().Replace("-", "")}.html";
            string htmlPath = $"https://v2api.cafei168.com/Resume/{filePath}";

            System.IO.File.WriteAllText($"{folderPath}{filePath}", model.htmlContent, Encoding.UTF8);

            return ApiResult.Success().SetData(new
            {
                url = htmlPath
            });
        }

        public class ToHtmlModel
        {
            public string htmlContent { get; set; }
        }


        /// <summary>
        /// 输入html文件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiResultModel> ToWord()
        {
            ToHtmlModel model = new ToHtmlModel();
            
            // 打开文档
            //string currentDocumentPath = @"D:\BaiduNetdiskDownload\新版个人简历模板500套\5.个人简历16套\03.docx";
            //using (WordprocessingDocument doc = WordprocessingDocument.Open(currentDocumentPath, true))
            //{
            //    var body = doc.MainDocumentPart.Document.Body;

            //    foreach (var text in body.Descendants<Text>())
            //    {
            //        if (text.Text.Contains("{{Name}}"))
            //        {
            //            text.Text = text.Text.Replace("{{Name}}", "全栈小5");
            //        }
            //    }

            //    doc.Save();
            //}

            //

            string rootPath = Path.Combine(Directory.GetCurrentDirectory());
            string folderPath = $"{rootPath.BackSlash()}\\wwwroot\\Resume\\";

            if (Directory.Exists(folderPath) == false)
            {
                Directory.CreateDirectory(folderPath);
            }

            // 文件保存路径
            string filePath = $"{Guid.NewGuid().ToString().Replace("-", "")}.html";
            string htmlPath = $"https://v2api.cafei168.com/Resume/{filePath}";

            System.IO.File.WriteAllText($"{folderPath}{filePath}", model.htmlContent, Encoding.UTF8);

            return ApiResult.Success().SetData(new
            {
                url = htmlPath
            });
        }

        /// <summary>
        /// 路牌 - 腾讯云智能体平台
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiResultModel> ToRoad(ToRoadModel model)
        {
            string domain = "http://v2api.cafei168.com"; // https://localhost:7265

            // ===下载模板===
            HttpClient _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            _httpClient.Timeout = TimeSpan.FromSeconds(30);

            string rootPath = Path.Combine(Directory.GetCurrentDirectory());
            string folderPath = $"{rootPath}\\wwwroot\\r8\\";
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            string fileName = $"{Guid.NewGuid()}.png";
            string filePath = Path.Combine(folderPath, fileName);

            string imageUrl = $"{domain}/r/road1.png";
            using (var response = await _httpClient.GetAsync(imageUrl, HttpCompletionOption.ResponseHeadersRead))
            {
                response.EnsureSuccessStatusCode();

                using (var stream = await response.Content.ReadAsStreamAsync())
                using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await stream.CopyToAsync(fileStream);
                }
            }

            // ===加载模板，125,172===
            string bgPath = $"{folderPath}{fileName}";
            Bitmap backgroundBitmap = new Bitmap(bgPath);

            // ===蓝色背景===
            int blueWidth = backgroundBitmap.Width;
            int blueHeight = 125;
            //model.RoadBg = "#099dff";
            Bitmap blueBitmap = new Bitmap(blueWidth, blueHeight);
            using (Graphics graphics = Graphics.FromImage(blueBitmap))
            {
                //用笔刷画上蓝色背景
                System.Drawing.Color bg = ColorTranslator.FromHtml(model.RoadBg); //设置一定值的透明度 0~255
                graphics.FillRectangle(new SolidBrush(bg), new Rectangle(0, 0, blueBitmap.Width, blueBitmap.Height));
            }
            // 叠加图片
            using (Graphics graphics = Graphics.FromImage(backgroundBitmap))
            {
                int backgroundWidthX = 0;
                int backgroundWidthY = 0; //这里的高宽度就可以对原图进行放大缩小显示
                Rectangle _r = new Rectangle(backgroundWidthX, backgroundWidthY, blueWidth, blueHeight); //叠图相对于底图的坐标

                int blueBitmapX = 0; //相对叠图自己的坐标系x轴，假设宽度为50，那么设置x=50，那么相对于自己的体系，就超出了自己的宽度，就看不见了
                int blueBitmapY = 0; //相对叠图自己的坐标系y轴
                graphics.DrawImage(blueBitmap, _r, blueBitmapX, blueBitmapY, blueBitmap.Width, blueBitmap.Height, GraphicsUnit.Pixel);
            }

            // ===白色背景===
            // 创建白色图片，叠加在上部分，width=300px，height=1600px
            int whiteWidth = backgroundBitmap.Width;
            int whiteHeight = 45;
            string whiteAreaColor = "#fff";
            Bitmap whiteBitmap = new Bitmap(whiteWidth, whiteHeight);
            using (Graphics graphics = Graphics.FromImage(whiteBitmap))
            {
                //用笔刷画上蓝色背景
                System.Drawing.Color bg = ColorTranslator.FromHtml(whiteAreaColor); //设置一定值的透明度 0~255
                graphics.FillRectangle(new SolidBrush(bg), new Rectangle(0, 0, whiteBitmap.Width, whiteBitmap.Height));
            }

            // 左箭头
            using (Graphics g = Graphics.FromImage(whiteBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 设置变换中心
                g.TranslateTransform(20, 22);
                g.RotateTransform(0f); // 旋转角度
                g.ScaleTransform(1.0f, 1.0f); // 缩放

                // 绘制箭头（以原点为中心）
                int arrowSize = Math.Min(20, 20) / 2;
                Point[] points = new Point[3];
                points[0] = new Point(arrowSize, -arrowSize);
                points[1] = new Point(-arrowSize, 0);
                points[2] = new Point(arrowSize, arrowSize);

                using (Brush brush = new SolidBrush(ColorTranslator.FromHtml("#333")))
                {
                    g.FillPolygon(brush, points);
                }

                // 重置变换
                g.ResetTransform();
            }

            // 左边方向文案
            if (!string.IsNullOrEmpty(model.LeftText))
            {
                if (model.LeftText.Length > 6)
                {
                    model.LeftText = model.LeftText.Substring(0, 6);
                }

                string fontFamily = "黑体";
                int myFontSize = 20; // 7个字=字体大小=50
                FontStyle fontStyle = FontStyle.Regular;
                System.Drawing.Color textColor = ColorTranslator.FromHtml("#333");

                using (Graphics g = Graphics.FromImage(whiteBitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿
                    using (System.Drawing.Font f = new System.Drawing.Font(fontFamily, myFontSize, fontStyle))
                    {
                        SizeF size = g.MeasureString(model.LeftText, new System.Drawing.Font(fontFamily, myFontSize, fontStyle));
                        using (Brush b = new SolidBrush(textColor))
                        {
                            float x = 40;
                            float y = (whiteBitmap.Height - size.Height) / 2 + 3;
                            g.DrawString(model.LeftText, f, b, x, y);
                        }
                    }
                }
            }

            // 右箭头
            using (Graphics g = Graphics.FromImage(whiteBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 设置变换中心
                g.TranslateTransform(whiteBitmap.Width - 20, 22);
                g.RotateTransform(180f); // 旋转角度
                g.ScaleTransform(1.0f, 1.0f); // 缩放

                // 绘制箭头（以原点为中心）
                int arrowSize = Math.Min(20, 20) / 2;
                Point[] points = new Point[3];
                points[0] = new Point(arrowSize, -arrowSize);
                points[1] = new Point(-arrowSize, 0);
                points[2] = new Point(arrowSize, arrowSize);

                using (Brush brush = new SolidBrush(ColorTranslator.FromHtml("#333")))
                {
                    g.FillPolygon(brush, points);
                }

                // 重置变换
                g.ResetTransform();
            }

            // 右边方向文案
            if (!string.IsNullOrEmpty(model.RightText))
            {
                if (model.RightText.Length > 6)
                {
                    model.RightText = model.RightText.Substring(0, 6);
                }

                string fontFamily = "黑体";
                int myFontSize = 20; // 7个字=字体大小=50
                FontStyle fontStyle = FontStyle.Regular;
                System.Drawing.Color textColor = ColorTranslator.FromHtml("#333");

                using (Graphics g = Graphics.FromImage(whiteBitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿
                    using (System.Drawing.Font f = new System.Drawing.Font(fontFamily, myFontSize, fontStyle))
                    {
                        SizeF size = g.MeasureString(model.RightText, new System.Drawing.Font(fontFamily, myFontSize, fontStyle));
                        using (Brush b = new SolidBrush(textColor))
                        {
                            float x = whiteBitmap.Width - size.Width - 40;
                            float y = (whiteBitmap.Height - size.Height) / 2 + 3;
                            g.DrawString(model.RightText, f, b, x, y);
                        }
                    }
                }
            }

            // 路牌号码
            if (!string.IsNullOrEmpty(model.RoadNum))
            {
                string fontFamily = "黑体";
                int myFontSize = 19; // 7个字=字体大小=50
                FontStyle fontStyle = FontStyle.Regular;
                System.Drawing.Color textColor = ColorTranslator.FromHtml("#333");

                using (Graphics g = Graphics.FromImage(whiteBitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿
                    using (System.Drawing.Font f = new System.Drawing.Font(fontFamily, myFontSize, fontStyle))
                    {
                        SizeF size = g.MeasureString(model.RoadNum, new System.Drawing.Font(fontFamily, myFontSize, fontStyle));
                        using (Brush b = new SolidBrush(textColor))
                        {
                            float x = (blueWidth - size.Width) / 2;
                            float y = (whiteBitmap.Height - size.Height) / 2 + 3;
                            g.DrawString(model.RoadNum, f, b, x, y);
                        }
                    }
                }
            }
            
            // 叠加图片
            using (Graphics graphics = Graphics.FromImage(backgroundBitmap))
            {
                int backgroundWidthX = 0;
                int backgroundWidthY = blueHeight; //这里的高宽度就可以对原图进行放大缩小显示
                Rectangle _r = new Rectangle(backgroundWidthX, backgroundWidthY, whiteBitmap.Width, whiteBitmap.Height); //叠图相对于底图的坐标

                int whiteBitmapX = 0; //相对叠图自己的坐标系x轴，假设宽度为50，那么设置x=50，那么相对于自己的体系，就超出了自己的宽度，就看不见了
                int whiteBitmapY = 0; //相对叠图自己的坐标系y轴
                graphics.DrawImage(whiteBitmap, _r, whiteBitmapX, whiteBitmapY, whiteBitmap.Width, whiteBitmap.Height, GraphicsUnit.Pixel);
            }


            // ===路牌文案===
            float startX = 0;
            float startY = 0;
            float startPX = 0;
            float startPY = 0;
            float startFontSize = 0;
            float startYFontSize = 0;
            if (!string.IsNullOrEmpty(model.RoadText))
            {
                string fontFamily = "黑体";
                int myFontSize = 55; // 8个字=字体大小=55
                int floatY = 7;

                if (model.RoadText.Length == 12)
                {
                    floatY = 6;
                }
                else if (model.RoadText.Length == 14)
                {
                    floatY = 5;
                }
                else if (model.RoadText.Length >= 15)
                {
                    floatY = 4;

                    if (model.RoadText.Length > 15)
                    {
                        model.RoadText = model.RoadText.Substring(0, 15);
                    }
                }

                FontStyle fontStyle = FontStyle.Regular;
                System.Drawing.Color textColor = System.Drawing.Color.White;
                if (!string.IsNullOrEmpty(model.FontColor))
                {
                    textColor = ColorTranslator.FromHtml(model.FontColor);
                }
                //model.RoadText = "我在广州很想你";
                using (Graphics g = Graphics.FromImage(backgroundBitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿

                    // =判断字体大小=
                    bool isOk = false;
                    float x = 0;
                    float y = 0;
                    while (myFontSize > 0 && !isOk)
                    {
                        myFontSize -= 1;
                        SizeF size = g.MeasureString(model.RoadText, new System.Drawing.Font(fontFamily, myFontSize, fontStyle));
                        if (size.Width < 500)
                        {
                            isOk = true;

                            x = (blueWidth - size.Width) / 2;
                            y = (blueHeight - size.Height) / 2 + floatY;
                        }
                    }
                    // =/判断字体大小=

                    using (System.Drawing.Font f = new System.Drawing.Font(fontFamily, myFontSize, fontStyle))
                    {
                        using (Brush b = new SolidBrush(textColor))
                        {
                            if (model.RoadType != "动图")
                            {
                                g.DrawString(model.RoadText, f, b, x, y);
                            }

                            startX = x;
                            startY = y;
                        }
                    }
                }
                startFontSize = myFontSize;

                // 拼音
                int pyFontSize = 30;
                if (string.IsNullOrEmpty(model.RoadNum))
                {
                    string pinyinTextN = PinYinHelper.GetPinyin(model.RoadText).ToUpper();

                    System.Drawing.Color textBlackColor = ColorTranslator.FromHtml("#333");
                    using (Graphics g = Graphics.FromImage(backgroundBitmap))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿

                        // =判断字体大小=
                        bool isOk = false;
                        float x = 0;
                        float y = 0;
                        while (pyFontSize > 0 && !isOk)
                        {
                            pyFontSize -= 2;
                            SizeF size = g.MeasureString(pinyinTextN, new System.Drawing.Font(fontFamily, pyFontSize, fontStyle));
                            if (size.Width < 370)
                            {
                                isOk = true;

                                x = (whiteBitmap.Width - size.Width) / 2;
                                y = 125 + (whiteBitmap.Height - size.Height) / 2;
                            }
                        }
                        // =/判断字体大小=

                        using (Font f = new Font(fontFamily, pyFontSize, fontStyle))
                        {
                            using (Brush b = new SolidBrush(textBlackColor))
                            {
                                if (model.RoadType != "动图")
                                {
                                    g.DrawString(pinyinTextN, f, b, x, y);
                                }

                                startPX = x;
                                startPY = y;
                            }
                        }
                    }
                }
                startYFontSize = pyFontSize;
            }

            string url = "";

            // 是否动图
            List<Image> imageList = new List<Image>();
            if (model.RoadType == "动图")
            {
                for (int n = 0; n < model.RoadText.Length; n++)
                {
                    string fontFamily = "黑体";
                    int myFontSize = 55; // 8个字=字体大小=55
                    FontStyle fontStyle = FontStyle.Regular;
                    System.Drawing.Color textColor = System.Drawing.Color.White;
                    if (!string.IsNullOrEmpty(model.FontColor))
                    {
                        textColor = ColorTranslator.FromHtml(model.FontColor);
                    }
                    //model.RoadText = "我在广州很想你";
                    using (Graphics g = Graphics.FromImage(backgroundBitmap))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿
                        using (System.Drawing.Font f = new System.Drawing.Font(fontFamily, startFontSize, fontStyle))
                        {
                            using (Brush b = new SolidBrush(textColor))
                            {
                                g.DrawString(model.RoadText.Substring(0, (n + 1)).ToString(), f, b, startX, startY);
                            }
                        }
                    }

                    // 拼音
                    if (string.IsNullOrEmpty(model.RoadNum))
                    {
                        string pinyinTextN = PinYinHelper.GetPinyin(model.RoadText.Substring(0, (n + 1))).ToUpper();
                        System.Drawing.Color textBlackColor = ColorTranslator.FromHtml("#000");
                        using (Graphics g = Graphics.FromImage(backgroundBitmap))
                        {
                            g.SmoothingMode = SmoothingMode.AntiAlias; //使绘图质量最高，即消除锯齿
                            using (Font f = new Font(fontFamily, startYFontSize, fontStyle))
                            {
                                using (Brush b = new SolidBrush(textBlackColor))
                                {
                                    g.DrawString(pinyinTextN, f, b, startPX, startPY);
                                }
                            }
                        }
                    }
                    
                    Image ddd = backgroundBitmap.Clone() as Image;

                    imageList.Add(ddd);

                    //// 输出每个字图片
                    //string fileNameNew2 = $"{n}-{Guid.NewGuid()}.png";
                    //string bgPathNew2 = $"{folderPath}{fileNameNew2}";
                    //backgroundBitmap.Save(bgPathNew2);
                }

                bool isSetTransparent = true;
                // 让最后一张图片多几张有个缓冲
                imageList.Add(imageList[imageList.Count - 1]);
                imageList.Add(imageList[imageList.Count - 1]);
                imageList.Add(imageList[imageList.Count - 1]);

                //gif动图必须要大于一张，两张以及两张以上才能组合成动图
                string gifFileName = $"{Guid.NewGuid().ToString()}.gif";
                string gifFolder = $"wwwroot\\r8\\";
                string gifRealFolderPath = $"{Path.Combine(Directory.GetCurrentDirectory())}\\{gifFolder}";
                string gifRealFilePath = $"{Path.Combine(Directory.GetCurrentDirectory())}\\{gifFolder}{gifFileName}";

                if (!System.IO.Directory.Exists(gifRealFolderPath))
                {
                    System.IO.Directory.CreateDirectory(gifRealFolderPath);
                }

                AnimatedGifEncoder gif = new AnimatedGifEncoder(); //【】
                gif.Start(gifRealFilePath);
                gif.SetDelay(300);
                gif.SetRepeat(0); //是否循环显示 //-1:no repeat,0:always repeat
                for (int i = 0, count = imageList.Count; i < count; i++)
                {
                    if (isSetTransparent)
                    {
                        gif.SetTransparent(ColorTranslator.FromHtml("#000"));
                    }
                    gif.AddFrame(imageList[i]);
                }
                for (int i = 0, count = imageList.Count; i < count; i++)
                {
                    imageList[i].Dispose();
                }
                gif.Finish();

                url = $"{domain}/r8/{gifFileName}";

                System.IO.File.Delete(bgPath);
            }
            else
            {
                // 保存图文叠图
                string fileNameNew = $"{Guid.NewGuid()}.png";
                string bgPathNew = $"{folderPath}{fileNameNew}";
                backgroundBitmap.Save(bgPathNew);

                backgroundBitmap.Dispose();
                System.IO.File.Delete(bgPath);

                url = $"{domain}/r8/{fileNameNew}";
            }

            return ApiResult.Success().SetData(new
            {
                url
            });
        }

        public class ToRoadModel
        {
            /// <summary>
            /// 路牌文案
            /// </summary>
            public string? RoadText { get; set; }

            /// <summary>
            /// 路牌背景，默认=#099dff
            /// </summary>
            public string? RoadBg { get; set; } = "#099dff";

            /// <summary>
            /// 路牌类型，默认是静图，可指定文字动图
            /// </summary>
            public string? RoadType { get; set; }

            /// <summary>
            /// 路牌号码，默认是幸福大道888号
            /// </summary>
            public string? RoadNum { get; set; }

            /// <summary>
            /// 文本颜色，默认=#fff
            /// </summary>
            public string? FontColor { get; set; } = "#fff";

            /// <summary>
            /// 左边方向文案，默认值=南
            /// </summary>
            public string? LeftText { get; set; } = "南";

            /// <summary>
            /// 右边方向文案，默认值=北
            /// </summary>
            public string? RightText { get; set; } = "北";
        }

        //
    }
}
