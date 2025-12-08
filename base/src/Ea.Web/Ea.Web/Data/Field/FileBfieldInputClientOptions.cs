using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f8d67403-1307-4d8b-bc73-80df01a0109b")] //0374d6f807138b4dbc7380df01a0109b
    public sealed class FileBfieldInputClientOptions : AbstractFileBfieldInputClientOptions
    {
        /// <summary>
        /// 
        /// </summary>
        public UploadFile Current
        {
            get;
            set;
        }

        /// <summary>
        /// 外观风格
        /// </summary>
        public FileAppearanceStyle AppearanceStyle
        {
            get;
            set;
        }
    }
}
