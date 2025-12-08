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
    public abstract class AbstractFileBfieldInputClientOptions : BfieldClientOptions
    {
        /// <summary>
        /// 客户端呈现容器标识
        /// </summary>
        public string Container
        {
            get;
            set;
        }

        /// <summary>
        /// 客户端值唯一标识
        /// </summary>
        public string UniqueId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IframeUploadUrl
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Accept
        {
            get;
            set;
        }
    }
}
