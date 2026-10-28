// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace Ea.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class ImageUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="original"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public static byte[] Scale(byte[] original, int width, int height)
        {
            IImageFormat imageFormat = Image.DetectFormat(original);
            using (Image image = Image.Load(original))
            {
                image.Mutate(x => x.Resize(width, height));
                return ToBytes(image, imageFormat);
            }
        }

        /// <summary>
        /// 缩小图片
        /// </summary>
        /// <param name="image"></param>
        /// <param name="targetWidth"></param>
        /// <param name="targetHeight"></param>
        /// <param name="newImage"></param>
        /// <param name="currentWidth">当前宽度</param>
        /// <param name="currentHeight">当前高度</param>
        /// <returns>是否执行了缩小</returns>
        public static bool Shrink(byte[] image, int targetWidth, int targetHeight, out byte[] newImage, out int currentWidth, out int currentHeight)
        {
            IImageFormat imageFormat = Image.DetectFormat(image);
            using (Image imageObj = Image.Load(image))
            {
                if (Shrink(imageObj, targetWidth, targetHeight))
                {
                    currentWidth = imageObj.Width;
                    currentHeight = imageObj.Height;
                    newImage = ToBytes(imageObj, imageFormat);
                    return true;
                }

                newImage = null;
                currentWidth = imageObj.Width;
                currentHeight = imageObj.Height;
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="original"></param>
        /// <param name="targetWidth"></param>
        /// <param name="targetHeight"></param>
        /// <returns>是否执行了缩小</returns>
        public static bool Shrink(Image original, int targetWidth, int targetHeight)
        {
            ArgumentValidation.CheckNull(nameof(original), original);

            if (targetWidth <= 0 && targetHeight <= 0)
            {
                // 不执行
                return false;
            }

            if (targetWidth < original.Width || targetHeight < original.Height)
            {
                // 计算缩放比例，确保图像按比例缩小 
                float widthRatio = ((float)(targetWidth <= 0 ? original.Width : targetWidth)) / original.Width;
                float heightRatio = ((float)(targetHeight <= 0 ? original.Height : targetHeight)) / original.Height;
                float ratio = Math.Min(widthRatio, heightRatio);

                // 计算新的宽度和高度 
                int newWidth = (int)(original.Width * ratio);
                int newHeight = (int)(original.Height * ratio);

                original.Mutate(x => x.Resize(newWidth, newHeight));
                return true;
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <param name="targetWidth"></param>
        /// <param name="targetHeight"></param>
        /// <param name="newImage"></param>
        /// <param name="currentWidth"></param>
        /// <param name="currentHeight"></param>
        /// <returns></returns>
        public static bool ThumbWebp(byte[] image, int targetWidth, int targetHeight, out byte[] newImage, out int currentWidth, out int currentHeight)
        {
            IImageFormat imageFormat = Image.DetectFormat(image);
            using (Image imageObj = Image.Load(image))
            {
                if (Shrink(imageObj, targetWidth, targetHeight))
                {
                    currentWidth = imageObj.Width;
                    currentHeight = imageObj.Height;

                    var webpEncoder = new WebpEncoder()
                    {
                        Quality = 70
                    };

                    MemoryStream ms = new MemoryStream();
                    imageObj.SaveAsWebp(ms, webpEncoder);
                    newImage = ms.ToArray();
                    return true;
                }

                newImage = null;
                currentWidth = imageObj.Width;
                currentHeight = imageObj.Height;
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <param name="imageFormat"></param>
        /// <returns></returns>
        private static byte[] ToBytes(Image image, IImageFormat imageFormat)
        {
            MemoryStream ms = new MemoryStream();
            switch(imageFormat.Name.ToLower())
            {
                case "jpeg":
                    image.SaveAsJpeg(ms);
                    break;

                case "png":
                    image.SaveAsPng(ms);
                    break;

                case "gif":
                    image.SaveAsGif(ms);
                    break;

                case "webp":
                    image.SaveAsWebp(ms);
                    break;

                default:
                    throw new NotSupportedException($"图片格式{imageFormat.Name}不支持。");
            }
            ms.Flush();
            return ms.ToArray();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalWidth"></param>
        /// <param name="originalHeight"></param>
        /// <param name="targetWidth"></param>
        /// <param name="targetHeight"></param>
        /// <param name="newWidth"></param>
        /// <param name="newHeight"></param>
        /// <returns>是否执行了缩小</returns>
        public static bool Shrink(int originalWidth, int originalHeight, int targetWidth, int targetHeight, out int newWidth, out int newHeight)
        {
            if (targetWidth <= 0 && targetHeight <= 0)
            {
                // 不执行
                newWidth = newHeight = 0;
                return false;
            }

            if (targetWidth < originalWidth || targetHeight < originalHeight)
            {
                // 计算缩放比例，确保图像按比例缩小 
                decimal widthRatio = ((decimal)(targetWidth <= 0 ? originalWidth : targetWidth)) / originalWidth;
                decimal heightRatio = ((decimal)(targetHeight <= 0 ? originalHeight : targetHeight)) / originalHeight;
                decimal ratio = Math.Min(widthRatio, heightRatio);

                // 计算新的宽度和高度 
                newWidth = (int)(originalWidth * ratio);
                newHeight = (int)(originalHeight * ratio);
                return true;
            }

            newWidth = newHeight = 0;
            return false;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="original"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static (int Width, int Height) Shrink((int Width, int Height) original, (int Width, int Height) target)
        {
            if (Shrink(original.Width, original.Height, target.Width, target.Height, out int width, out int height))
            {
                return (width, height);
            }
            return original;
        }
    }
}
