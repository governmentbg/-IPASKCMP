using ImageMagick;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public static class ImageUtils
    {
        public static byte[] ResizeImage(byte[] OriginalImage, int NewWidth, int MaxHeight, bool OnlyResizeIfWider, string serverPath, string contentType = null)
        {
            System.Drawing.Image FullsizeImage = null;
            if (contentType == "image/heic")
            {
                using (MagickImage image = new MagickImage(OriginalImage))
                {
                    FullsizeImage = image.ToBitmap(ImageFormat.Jpeg, BitmapDensity.Use);
                    using (var stream = new MemoryStream())
                    {
                        FullsizeImage.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                        OriginalImage = stream.ToArray();
                    }
                }
            }

            try
            {
                FullsizeImage = System.Drawing.Image.FromStream(new MemoryStream(OriginalImage));
            }
            catch
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/noImage.png");
            }

            if (contentType == "application/pdf")
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/pdf.png");
            }
            if (contentType == "text/html")
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/html.png");
            }
            if (contentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" ||
                contentType == "application/msword")
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/doc.png");
            }
            if (contentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/xls.png");
            }
            if (contentType == "text/plain")
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/txt.png");
            }

            if (FullsizeImage == null)
            {
                FullsizeImage = System.Drawing.Image.FromFile(serverPath + "/Images/contentType/noImage.png");
            }


            // Prevent using images internal thumbnail
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);

            if (OnlyResizeIfWider)
            {
                if (FullsizeImage.Width <= NewWidth)
                {
                    NewWidth = FullsizeImage.Width;
                }
            }

            int NewHeight = FullsizeImage.Height * NewWidth / FullsizeImage.Width;
            if (NewHeight > MaxHeight)
            {
                // Resize with height instead
                NewWidth = FullsizeImage.Width * MaxHeight / FullsizeImage.Height;
                NewHeight = MaxHeight;
            }

            System.Drawing.Image NewImage = FullsizeImage.GetThumbnailImage(NewWidth, NewHeight, null, IntPtr.Zero);

            // Clear handle to original file so that we can overwrite it if necessary
            FullsizeImage.Dispose();

            // Save resized picture
            MemoryStream ms = new MemoryStream();
            NewImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            return ms.ToArray();
        }

        public static byte[] Resize(byte[] imageFile, int maxWidth, int maxHeight)
        {
            using (var srcImage = Image.FromStream(new MemoryStream(imageFile)))
            {
                if (maxWidth > srcImage.Width && maxHeight > srcImage.Height)
                {
                    return imageFile;
                }
                else
                {
                    var imageAspectRatio = (double)srcImage.Width / (double)srcImage.Height;
                    var outputAspectRatio = (double)maxWidth / (double)maxHeight;
                    int newWidth = srcImage.Width;
                    int newHeight = srcImage.Height;

                    if (maxWidth < newWidth)
                    {
                        newWidth = maxWidth;
                        newHeight = (int)((double)newWidth / (double)imageAspectRatio);
                    }

                    if (maxHeight < newHeight)
                    {
                        newWidth = (int)(newWidth * ((double)maxHeight / (double)newHeight));
                        newHeight = maxHeight;
                    }

                    using (var newImage = new Bitmap(newWidth, newHeight))
                    using (var graphics = Graphics.FromImage(newImage))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.DrawImage(srcImage, new Rectangle(0, 0, newWidth, newHeight));
                        using (MemoryStream ms = new MemoryStream())
                        {
                            var encoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                            var encParams = new EncoderParameters() { Param = new[] { new EncoderParameter(Encoder.Quality, 90L) } };

                            newImage.Save(ms, encoder, encParams);
                            return ms.ToArray();
                        }
                    }
                }
            }
        }

        public static Image ResizeImage(Image srcImage, int maxWidth, int maxHeight)
        {

            {
                if (maxWidth > srcImage.Width && maxHeight > srcImage.Height)
                {
                    return srcImage;
                }
                else
                {
                    var imageAspectRatio = (double)srcImage.Width / (double)srcImage.Height;
                    var outputAspectRatio = (double)maxWidth / (double)maxHeight;
                    int newWidth = srcImage.Width;
                    int newHeight = srcImage.Height;

                    if (maxWidth < newWidth)
                    {
                        newWidth = maxWidth;
                        newHeight = (int)((double)newWidth / (double)imageAspectRatio);
                    }

                    if (maxHeight < newHeight)
                    {
                        newWidth = (int)(newWidth * ((double)maxHeight / (double)newHeight));
                        newHeight = maxHeight;
                    }

                    using (var newImage = new Bitmap(newWidth, newHeight))
                    using (var graphics = Graphics.FromImage(newImage))
                    {
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        graphics.DrawImage(srcImage, new Rectangle(0, 0, newWidth, newHeight));
                        using (MemoryStream ms = new MemoryStream())
                        {
                            newImage.Save(ms, ImageFormat.Png);
                            return Image.FromStream(ms);
                        }

                    }
                }
            }
        }

        public static byte[] Resize(byte[] imageFile, double scaleFactor)
        {
            using (var srcImage = Image.FromStream(new MemoryStream(imageFile)))
            {
                var newWidth = (int)(srcImage.Width * scaleFactor);
                var newHeight = (int)(srcImage.Height * scaleFactor);
                using (var newImage = new Bitmap(newWidth, newHeight))
                using (var graphics = Graphics.FromImage(newImage))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.DrawImage(srcImage, new Rectangle(0, 0, newWidth, newHeight));
                    using (MemoryStream ms = new MemoryStream())
                    {
                        newImage.Save(ms, ImageFormat.Jpeg);
                        return ms.ToArray();
                    }
                }
            }
        }

        public static System.Drawing.Image SetImageOpacity(System.Drawing.Image image, float opacity)
        {
            try
            {
                //create a Bitmap the size of the image provided  
                Bitmap bmp = new Bitmap(image.Width, image.Height);

                //create a graphics object from the image  
                using (Graphics gfx = Graphics.FromImage(bmp))
                {

                    //create a color matrix object  
                    System.Drawing.Imaging.ColorMatrix matrix = new System.Drawing.Imaging.ColorMatrix();

                    //set the opacity  
                    matrix.Matrix33 = opacity;

                    //create image attributes  
                    System.Drawing.Imaging.ImageAttributes attributes = new System.Drawing.Imaging.ImageAttributes();

                    //set the color(opacity) of the image  
                    attributes.SetColorMatrix(matrix, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);

                    //now draw the image  
                    gfx.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
                }
                return bmp;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                throw ex;
                //return null;
            }
        }

        public static Image Overlap(Image source1, Image source2)
        {
            var target = new Bitmap(source1.Width, source1.Height, PixelFormat.Format32bppArgb);
            var graphics = Graphics.FromImage(target);
            graphics.CompositingMode = CompositingMode.SourceOver; // this is the default, but just to be clear

            graphics.DrawImage(source1, 0, 0);
            graphics.DrawImage(source2, (source1.Width - source2.Width)/2, (source1.Height-source2.Height)/2);

            return target;
        }


        public static byte[] ImageToByteArray(System.Drawing.Image imageIn)
        {
            using (var ms = new MemoryStream())
            {
                imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public static System.Drawing.Image DrawText(String[] text, Font font, Color textColor, Color backColor)
        {
            //first, create a dummy bitmap just to get a graphics object
            System.Drawing.Image img = new Bitmap(1, 1);
            Graphics drawing = Graphics.FromImage(img);

            var textDimensions = (from t in text
                                  select new
                                  {
                                      Text = t,
                                      Size = drawing.MeasureString(t, font)
                                  }).ToList();
            //measure the string to see how big the image needs to be
            //SizeF textSize = drawing.MeasureString(text, font);

            //free up the dummy image and old graphics object
            img.Dispose();
            drawing.Dispose();

            //create a new image of the right size
            img = new Bitmap((int)textDimensions.Max(i => i.Size.Width), (int)textDimensions.Sum(i => i.Size.Height));

            drawing = Graphics.FromImage(img);

            //paint the background
            drawing.Clear(backColor);

            //create a brush for the text
            Brush textBrush = new SolidBrush(textColor);

            float y = 0;
            foreach (var t in textDimensions)
            {
                drawing.DrawString(t.Text, font, textBrush, 0, y);
                y += t.Size.Height;
            }

            drawing.Save();

            textBrush.Dispose();
            drawing.Dispose();

            return img;
        }
    }
}