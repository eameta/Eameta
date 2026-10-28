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

using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Customization;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9cd77403-0f05-49c0-8ac6-293ed0b13462")] //0374d79c050fc0498ac6293ed0b13462
    public sealed class MimeTypeMapping: Custom
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = $"Storage{MetaUtil.PATH_SEPARATOR}MimeTypeMapping";

        /// <summary>
        /// 
        /// </summary>
        public const string APPLICATION_OCTET_STREAM = "application/octet-stream";

        /// <summary>
        /// 
        /// </summary>
        public const string APPLICATION_X_MSDOWNLOAD = "application/x-msdownload";

        /// <summary>
        /// 
        /// </summary>
        public const string GIF = "image/gif";
        /// <summary>
        /// 
        /// </summary>
        public const string JPE = "image/jpe";
        /// <summary>
        /// 
        /// </summary>
        public const string JPEG = "image/jpeg";
        /// <summary>
        /// 
        /// </summary>
        public const string JPG = "image/jpg";
        /// <summary>
        /// 
        /// </summary>
        public const string MP4 = "video/mp4";
        /// <summary>
        /// 
        /// </summary>
        public const string MPEG = "video/mpeg";
        /// <summary>
        /// 
        /// </summary>
        public const string OGG = "video/ogg";
        /// <summary>
        /// 
        /// </summary>
        public const string PNG = "image/png";
        /// <summary>
        /// 
        /// </summary>
        public const string QUICKTIME = "video/quicktime";
        /// <summary>
        /// 
        /// </summary>
        public const string VIDEO_3GPP = "video/3gpp";
        /// <summary>
        /// 
        /// </summary>
        public const string WEBM = "video/webm";
        /// <summary>
        /// 
        /// </summary>
        public const string WEBP = "image/webp";
        /// <summary>
        /// 
        /// </summary>
        public const string X_MSVIDEO = "video/x-msvideo";

        private MimeTypeMappingItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        public MimeTypeMappingItemCollection Items
        {
            get { return items ??= new MimeTypeMappingItemCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mimeType"></param>
        /// <returns></returns>
        public static bool IsWebImage(string mimeType)
        {
            if (string.IsNullOrEmpty(mimeType))
            {
                return false;
            }

            return mimeType.ToLower() switch
            {
                GIF or JPE or JPG or JPEG or PNG or WEBP => true,
                _ => false,
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mimeType"></param>
        /// <returns></returns>
        public static bool IsWebVideo(string mimeType)
        {
            if (string.IsNullOrEmpty(mimeType))
            {
                return false;
            }

            return mimeType.ToLower() switch
            {
                MP4 or MPEG or OGG or QUICKTIME or VIDEO_3GPP or WEBM or X_MSVIDEO => true,
                _ => false,
            };
        }
    }
}
