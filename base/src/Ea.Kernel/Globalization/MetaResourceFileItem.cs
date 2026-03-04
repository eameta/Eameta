using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceFileItem : MetaResourceItem
    {
        internal const string XML_TYPE = "File";

        private byte[] value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public MetaResourceFileItem(string name)
            : base(name)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public byte[] Value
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
            string base64Value = XmlUtil.ReadElementInnerText(root, "value", null);
            value = Convert.FromBase64String(base64Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void WriteChildXml(XmlWriter writer)
        {
            writer.WriteStartElement("value");
            writer.WriteBase64(value, 0, value.Length);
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
