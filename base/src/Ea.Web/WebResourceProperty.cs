using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class WebResourceProperty
    {
        /// <summary>
        /// 
        /// </summary>
        public WebResourceProperty()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        internal WebResourceProperty(XmlNode rootNode)
        {
            Name = XmlUtil.ReadAttr(rootNode, nameof(Name));
            Path = XmlUtil.ReadAttr(rootNode, nameof(Path));
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Path
        {
            get;
            set;
        }
    }
}
