using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9cd77403-6636-4755-99c7-04e73a31f3b4")] //0374d79c3666554799c704e73a31f3b4
    public sealed class MimeTypeMappingItem
    {
        private string extension;
        private string mimeType;

        /// <summary>
        /// 
        /// </summary>
        public string Extension
        {
            get { return extension; }
            set { extension = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string MimeType
        {
            get { return mimeType; }
            set { mimeType = value; }
        }
    }
}
