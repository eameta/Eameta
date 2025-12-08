using SixLabors.ImageSharp;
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
            using (Image image = Image.Load(original))
            {
                image.Mutate(x => x.Resize(width, height));
                return ToBytes(image);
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
            using (Image imageObj = Image.Load(image))
            {
                if (Shrink(imageObj, targetWidth, targetHeight))
                {
                    currentWidth = imageObj.Width;
                    currentHeight = imageObj.Height;
                    newImage = ToBytes(imageObj);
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
        /// <returns></returns>
        private static byte[] ToBytes(Image image)
        {
            MemoryStream ms = new MemoryStream();
            image.SaveAsPng(ms);
            ms.Flush();
            return ms.ToArray();
        }
    }
}
