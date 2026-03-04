using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Xml;

namespace Ea.Customization.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class EaConfigurationSection: ConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        public DateTime ModifyTime
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        protected override sealed void DeserializeSection(XmlReader reader)
        {
            XmlElement xmlElement = XmlUtil.GetXmlElement(reader);
            ModifyTime = XmlUtil.ReadAttrDateTime(xmlElement, nameof(ModifyTime), DateTime.MinValue);
            Load(xmlElement);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        protected abstract void Load(XmlElement rootNode);

        /// <summary>
        /// 
        /// </summary>
        public abstract string SectionName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Save(IRunningContext runningContext)
        {
            EaConfigurationManager manager = runningContext.Kernel.Configuration;

            XmlNode rootNode = manager.EnsureNode(GetType(), SectionName);
            rootNode.RemoveAll();

            ModifyTime = DateTimeUtil.Now();
            XmlUtil.AddAttribute(rootNode, nameof(ModifyTime), Plain.Serialize(ModifyTime));
            Serialize(runningContext, rootNode);

            manager.Save(runningContext);
            manager.Refresh(SectionName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="rootNode"></param>
        protected abstract void Serialize(IRunningContext runningContext, XmlNode rootNode);
    }
}
