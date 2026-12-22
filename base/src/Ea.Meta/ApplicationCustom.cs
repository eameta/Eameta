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

using Ea.Customization;
using Ea.Net;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 应用客制化
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("6f086f03-f2c2-4ba4-a879-b50c1447af0d")] //036f086fc2f2a44ba879b50c1447af0d
    public sealed class ApplicationCustom: Custom
    {
        /// <summary>
        /// 默认每页记录数
        /// </summary>
        public const int PAGING_SIZE_DEFAULT = 20;
        /// <summary>
        /// 最大每页记录数
        /// </summary>
        public const int PAGING_SIZE_MAX = 1000;

        /// <summary>
        /// 默认文件大小上限
        /// </summary>
        public const int FILE_MAX_SIZE_K = 51200;
        /// <summary>
        /// 默认图片大小上限
        /// </summary>
        public const int IMAGE_MAX_SIZE_K = 8192;
        /// <summary>
        /// 默认视频大小上限
        /// </summary>
        public const int VIDEO_MAX_SIZE_K = 51200;
        /// <summary>
        /// 默认文件类型
        /// </summary>
        public const string FILE_TYPES = ".png,.jpg,.jpeg,.gif,.webp,.flv,.swf,.mkv,.avi,.rm,.rmvb,.mpeg,.mpg,.ogg,.ogv,.mov,.wmv,.mp4,.webm,.mp3,.wav,.mid,.rar,.zip,.tar,.gz,.7z,.bz2,.cab,.iso,.doc,.dot,.docx,.dotx,.docm,.xls,.xlsx,.csv,.ppt,.pptx,.pdf,.txt,.md,.csv,.xml,.dwg";
        /// <summary>
        /// 默认图片类型
        /// </summary>
        public const string IMAGE_TYPES = ".png,.jpg,.jpeg,.gif,.webp";
        /// <summary>
        /// 默认视频类型
        /// </summary>
        public const string VIDEO_TYPES = ".flv,.swf,.mkv,.avi,.rm,.rmvb,.mpeg,.mpg,.ogg,.ogv,.mov,.wmv,.mp4,.webm,.mp3,.wav,.mid";

        private string internetUrl;
        private int pagingSize = PAGING_SIZE_DEFAULT;

        private int fileMaxSizeK = FILE_MAX_SIZE_K;
        private int imageMaxSizeK = IMAGE_MAX_SIZE_K;
        private int videoMaxSizeK = VIDEO_MAX_SIZE_K;
        private string fileTypesText = FILE_TYPES;
        private string imageTypesText = IMAGE_TYPES;
        private string videoTypesText = VIDEO_TYPES;

        private IList<string> fileTypes;
        private IList<string> imageTypes;
        private IList<string> videoTypes;

        private static readonly IList<string> EmptyExtensions = new List<string>().AsReadOnly();

        #region 互联网地址

        /// <summary>
        /// 互联网地址
        /// </summary>
        public string InternetUrl
        {
            get { return internetUrl; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                {
                    internetUrl = null;
                    return;
                }

                value = value.Trim();
                if (value.EndsWith("/"))
                {
                    value = value.TrimEnd('/');
                }
                internetUrl = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void CheckInternetUrl()
        {
            if (String.IsNullOrEmpty(InternetUrl))
            {
                //throw new 
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="relativePath"></param>
        /// <returns></returns>
        public string BuildInternetUrl(string relativePath)
        {
            CheckInternetUrl();
            return HttpUtil.UrlCombine(InternetUrl, relativePath);
        }

        #endregion

        #region 默认值

        /// <summary>
        /// 每页记录数
        /// </summary>
        [XmlIgnoreValue(PAGING_SIZE_DEFAULT)]
        public int PagingSize
        {
            get => pagingSize;
            set
            {
                if ( value > 0 && value <= PAGING_SIZE_MAX)
                {
                    pagingSize = value;
                }
            }
        }

        /// <summary>
        /// 查询记录总数
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsInquiringItemCount
        {
            get;
            set;
        } = true;

        #endregion

        #region 文件

        /// <summary>
        /// 文件大小限制
        /// </summary>
        [XmlIgnoreValue(FILE_MAX_SIZE_K)]
        public int FileMaxSizeK
        {
            get => fileMaxSizeK;
            set => fileMaxSizeK = value > 0 ? value : FILE_MAX_SIZE_K;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetFileMaxSize()
        {
            return FileMaxSizeK * 1024L;
        }

        /// <summary>
        /// 获取指定文件的大小上限（图片/视频走各自开关，其余走默认值）
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public long GetFileMaxSize(string fileName)
        {
            return GetMaxSize(GetFileKind(fileName));
        }

        /// <summary>
        /// 获取指定类型文件的大小上限
        /// </summary>
        /// <param name="kind"></param>
        /// <returns></returns>
        public long GetMaxSize(FileKind kind)
        {
            switch (kind)
            {
                case FileKind.Image:
                    return GetImageMaxSize();
                case FileKind.Video:
                    return GetVideoMaxSize();
                default:
                    return GetFileMaxSize();
            }
        }

        /// <summary>
        /// 获取指定文件的类型分类
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public FileKind GetFileKind(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return FileKind.Default;
            }

            string extension = NormalizeExtension(Path.GetExtension(fileName));
            if (string.IsNullOrEmpty(extension))
            {
                return FileKind.Default;
            }

            if (ContainsExtension(GetImageTypes(), extension))
            {
                return FileKind.Image;
            }

            if (ContainsExtension(GetVideoTypes(), extension))
            {
                return FileKind.Video;
            }

            return FileKind.Default;
        }

        /// <summary>
        /// 归一化扩展名（去空白、转小写、补前导句点）
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        private static string NormalizeExtension(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return null;
            }

            extension = extension.Trim().ToLowerInvariant();
            if (!extension.StartsWith("."))
            {
                extension = "." + extension;
            }
            return extension;
        }

        /// <summary>
        /// 判断归一化后的扩展名是否在类型列表中
        /// </summary>
        /// <param name="extensions"></param>
        /// <param name="normalizedExtension"></param>
        /// <returns></returns>
        private static bool ContainsExtension(IEnumerable<string> extensions, string normalizedExtension)
        {
            foreach (string extension in extensions)
            {
                if (string.Equals(NormalizeExtension(extension), normalizedExtension, StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 解析并归一化扩展名列表
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static IList<string> BuildExtensions(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return EmptyExtensions;
            }

            List<string> extensions = new List<string>();
            foreach (string part in text.Split(','))
            {
                string extension = NormalizeExtension(part);
                if (!string.IsNullOrEmpty(extension) && !extensions.Contains(extension))
                {
                    extensions.Add(extension);
                }
            }
            return extensions.AsReadOnly();
        }

        /// <summary>
        /// 图片大小限制
        /// </summary>
        [XmlIgnoreValue(IMAGE_MAX_SIZE_K)]
        public int ImageMaxSizeK
        {
            get => imageMaxSizeK;
            set => imageMaxSizeK = value > 0 ? value : IMAGE_MAX_SIZE_K;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetImageMaxSize()
        {
            return ImageMaxSizeK * 1024L;
        }

        /// <summary>
        /// 视频大小限制
        /// </summary>
        [XmlIgnoreValue(VIDEO_MAX_SIZE_K)]
        public int VideoMaxSizeK
        {
            get => videoMaxSizeK;
            set => videoMaxSizeK = value > 0 ? value : VIDEO_MAX_SIZE_K;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetVideoMaxSize()
        {
            return VideoMaxSizeK * 1024L;
        }

        /// <summary>
        /// 文件类型
        /// </summary>
        [XmlIgnoreValue(FILE_TYPES)]
        public string FileTypes
        {
            get => fileTypesText;
            set
            {
                fileTypesText = value;
                fileTypes = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetFileTypes()
        {
            return fileTypes ??= BuildExtensions(FileTypes);
        }

        /// <summary>
        /// 图片类型
        /// </summary>
        [XmlIgnoreValue(IMAGE_TYPES)]
        public string ImageTypes
        {
            get => imageTypesText;
            set
            {
                imageTypesText = value;
                imageTypes = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetImageTypes()
        {
            return imageTypes ??= BuildExtensions(ImageTypes);
        }

        /// <summary>
        /// 视频类型
        /// </summary>
        [XmlIgnoreValue(VIDEO_TYPES)]
        public string VideoTypes
        {
            get => videoTypesText;
            set
            {
                videoTypesText = value;
                videoTypes = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetVideoTypes()
        {
            return videoTypes ??= BuildExtensions(VideoTypes);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static ApplicationCustom Get(IRunningContext runningContext)
        {
            ApplicationCustom applicationCustom;
            if (CustomUtil.TryGet(runningContext, out applicationCustom))
            {
                return applicationCustom;
            }
            else
            {
                return new ApplicationCustom();
            }
        }
    }
}
