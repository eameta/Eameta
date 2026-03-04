using System;
using System.Collections.Generic;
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
        public const string PATH = $"Storage{MetaUtil.PATH_SEPARATOR}MimeTypeMapping";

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
        public const string WEBP = "image/webp";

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
        /// <param name="extension"></param>
        /// <returns></returns>
        public static bool IsWebImageByExtension(string extension)
        {
            if (string.IsNullOrEmpty(extension))
            {
                return false;
            }

            switch (extension)
            {
                case ".gif":
                case ".jpe":
                case ".jpeg":
                case ".jpg":
                case ".png":
                case ".webp":
                    return true;
            }

            return false;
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

            switch(mimeType)
            {
                case "image/gif":
                case "image/jpeg":
                case "image/png":
                case WEBP:
                    return true;
            }

            return false;
        }
    }
}
