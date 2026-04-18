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
using SixLabors.ImageSharp.Formats.Png;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ImageUtils
    {
        // 图片缓存（使用线程安全集合）
        private static ConcurrentDictionary<string, string> originalRotateCacheMap = new ConcurrentDictionary<string, string>();
        private static ConcurrentDictionary<string, string> rotateBlockCacheMap = new ConcurrentDictionary<string, string>();
        private static ConcurrentDictionary<string, string> originalCacheMap = new ConcurrentDictionary<string, string>();
        private static ConcurrentDictionary<string, string> slidingBlockCacheMap = new ConcurrentDictionary<string, string>();
        private static ConcurrentDictionary<string, string> picClickCacheMap = new ConcurrentDictionary<string, string>();
        private static ConcurrentDictionary<string, string[]> fileNameMap = new ConcurrentDictionary<string, string[]>();

        /// <summary>
        /// 初始化图片缓存（支持默认路径和自定义路径）
        /// </summary>
        public static void CacheImage(string captchaOriginalPathJigsaw, string captchaOriginalPathClick, string captchaOriginalPathRotate)
        {
            // 旋转拼图
            if (string.IsNullOrEmpty(captchaOriginalPathRotate))
            {
                LoadResourcesToCache("Libra.Captcha.defaultImages.rotate.original", originalRotateCacheMap);
                LoadResourcesToCache("Libra.Captcha.defaultImages.rotate.rotateBlock", rotateBlockCacheMap);
            }
            else
            {
                LoadFilesToCache(Path.Combine(captchaOriginalPathRotate, "original"), originalRotateCacheMap);
                LoadFilesToCache(Path.Combine(captchaOriginalPathRotate, "rotateBlock"), rotateBlockCacheMap);
            }

            // 滑动拼图
            if (string.IsNullOrEmpty(captchaOriginalPathJigsaw))
            {
                LoadResourcesToCache("Libra.Captcha.defaultImages.jigsaw.original", originalCacheMap);
                LoadResourcesToCache("Libra.Captcha.defaultImages.jigsaw.slidingBlock", slidingBlockCacheMap);
            }
            else
            {
                LoadFilesToCache(Path.Combine(captchaOriginalPathJigsaw, "original"), originalCacheMap);
                LoadFilesToCache(Path.Combine(captchaOriginalPathJigsaw, "slidingBlock"), slidingBlockCacheMap);
            }

            // 点选文字
            if (string.IsNullOrEmpty(captchaOriginalPathClick))
            {
                LoadResourcesToCache("Libra.Captcha.defaultImages.pic-click", picClickCacheMap);
            }
            else
            {
                LoadFilesToCache(captchaOriginalPathClick, picClickCacheMap);
            }

            // 更新文件名映射
            UpdateFileNameMap();
        }

        public static Image GetOriginal()
        {
            if (!fileNameMap.TryGetValue(CaptchaBaseMapEnum.ORIGINAL.CodeValue, out string[] strings) || strings.Length == 0)
                return null;

            int randomInt = new Random().Next(0, strings.Length);
            if (originalCacheMap.TryGetValue(strings[randomInt], out string base64))
                return Base64ToImage(base64);

            return null;
        }

        public static string GetSlidingBlock()
        {
            if (!fileNameMap.TryGetValue(CaptchaBaseMapEnum.SLIDING_BLOCK.CodeValue, out string[] strings) || strings.Length == 0)
                return null;

            int randomInt = new Random().Next(0, strings.Length);
            slidingBlockCacheMap.TryGetValue(strings[randomInt], out string result);
            return result;
        }

        public static Image GetPicClick()
        {
            if (!fileNameMap.TryGetValue(CaptchaBaseMapEnum.PIC_CLICK.CodeValue, out string[] strings) || strings.Length == 0)
                return null;

            int randomInt = new Random().Next(0, strings.Length);
            if (picClickCacheMap.TryGetValue(strings[randomInt], out string base64))
                return Base64ToImage(base64);

            return null;
        }
        /// <summary>
        /// 图片转Base64字符串（兼容PNG格式）
        /// </summary>
        public static string ImageToBase64(Image image)
        {
            using (var ms = new MemoryStream())
            {
                image.Save(ms, new PngEncoder());
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        /// <summary>
        /// Base64字符串转图片
        /// </summary>
        public static Image Base64ToImage(string base64String)
        {
            try
            {
                byte[] bytes = Convert.FromBase64String(base64String);
                using (var ms = new MemoryStream(bytes))
                {
                    return Image.Load(ms);
                }
            }
            catch
            {
                return null;
            }
        }

        #region 私有方法
        /// <summary>
        /// 从嵌入式资源加载图片（网页1）
        /// </summary>
        private static void LoadResourcesToCache(string resourcePath, ConcurrentDictionary<string, string> cache)
        {
            var assembly = Assembly.GetExecutingAssembly();
            for (int i = 1; i <= 6; i++) // 默认加载6张图
            {
                string resourceName = $"{resourcePath}.{i}.png";
                using (var stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream != null)
                    {
                        using (var ms = new MemoryStream())
                        {
                            stream.CopyTo(ms);
                            cache.TryAdd($"{i}.png", Convert.ToBase64String(ms.ToArray()));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 从文件系统加载图片（网页2）
        /// </summary>
        private static void LoadFilesToCache(string path, ConcurrentDictionary<string, string> cache)
        {
            if (!Directory.Exists(path)) return;

            foreach (var file in Directory.GetFiles(path, "*.png"))
            {
                byte[] bytes = File.ReadAllBytes(file);
                cache.TryAdd(Path.GetFileName(file), Convert.ToBase64String(bytes));
            }
        }

        /// <summary>
        /// 更新文件名映射表
        /// </summary>
        private static void UpdateFileNameMap()
        {
            fileNameMap.AddOrUpdate(CaptchaBaseMapEnum.ORIGINAL.CodeValue, originalCacheMap.Keys.ToArray(), (k, v) => v);
            fileNameMap.AddOrUpdate(CaptchaBaseMapEnum.SLIDING_BLOCK.CodeValue, slidingBlockCacheMap.Keys.ToArray(), (k, v) => v);
            fileNameMap.AddOrUpdate(CaptchaBaseMapEnum.PIC_CLICK.CodeValue, picClickCacheMap.Keys.ToArray(), (k, v) => v);
            fileNameMap.AddOrUpdate(CaptchaBaseMapEnum.ROTATE_BLOCK.CodeValue, originalRotateCacheMap.Keys.ToArray(), (k, v) => v);
            fileNameMap.AddOrUpdate(CaptchaBaseMapEnum.ROTATE.CodeValue, rotateBlockCacheMap.Keys.ToArray(), (k, v) => v);
        }

        /// <summary>
        /// 序列化字典（调试用）
        /// </summary>
        private static string SerializeDictionary(IDictionary<string, string[]> dict)
        {
            var sb = new StringBuilder("{");
            foreach (var kv in dict)
            {
                sb.AppendFormat("\"{0}\":[", kv.Key);
                sb.Append(string.Join(",", kv.Value.Select(x => $"\"{x}\"")));
                sb.Append("],");
            }
            return sb.ToString().TrimEnd(',') + "}";
        }
        #endregion
    }
}
