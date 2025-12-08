using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceStringItem : MetaResourceItem
    {
        internal const string XML_TYPE = "String";

        private string value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public MetaResourceStringItem(string name): base(name)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        internal override void LoadXml(XmlNode root)
        {
            value = XmlUtil.ReadElementInnerText(root, "value", null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void WriteChildXml(XmlWriter writer)
        {
            writer.WriteStartElement("value");
            writer.WriteValue(value);
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string XmlTypeName
        {
            get { return XML_TYPE; }
        }
    }
}
