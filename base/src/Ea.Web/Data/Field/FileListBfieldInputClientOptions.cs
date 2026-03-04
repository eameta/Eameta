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
    [GuidAttribute("08f66c03-f9d4-4678-adf7-8c287a8f3574")] //036cf608d4f97846adf78c287a8f3574
    public sealed class FileListBfieldInputClientOptions : AbstractFileBfieldInputClientOptions
    {
        private UploadFileCollection currents;

        /// <summary>
        /// 数量上限
        /// </summary>
        public int CountUpperLimit
        {
            get;
            set;
        } = Int32.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        public UploadFileCollection Currents
        {
            get { return currents ??= new UploadFileCollection(); }
        }

        /// <summary>
        /// 外观风格
        /// </summary>
        public FileListAppearanceStyle AppearanceStyle
        {
            get;
            set;
        }
    }
}
