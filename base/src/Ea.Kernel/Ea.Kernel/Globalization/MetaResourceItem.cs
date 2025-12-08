using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class MetaResourceItem
    {
        private readonly string name;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        protected MetaResourceItem(string name)
        {
            this.name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        internal abstract void LoadXml(XmlNode root);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void WriteXml(XmlWriter writer)
        {
            writer.WriteStartElement("data");
            writer.WriteAttributeString("type", XmlTypeName);
            writer.WriteAttributeString("name", name);
            WriteChildXml(writer);
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected abstract void WriteChildXml(XmlWriter writer);

        /// <summary>
        /// 
        /// </summary>
        protected abstract string XmlTypeName
        {
            get;
        }
    }
}
