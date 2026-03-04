using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml;
using Ea.Customization.Configuration;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [ConfigurationSectionAttribute(SECTION_NAME)]
    public sealed class KernelConfiguration: Customization.Configuration.EaConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        public const long DefaultDataIslandCacheSizeLimit = 10000L;

        /// <summary>
        /// 
        /// </summary>
        public const string SECTION_NAME = "Ea";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        protected override void Load(XmlElement rootNode)
        {
            if (rootNode == null)
            {
                return;
            }

            DataIslandCacheSizeLimit = XmlUtil.ReadAttrInt64(rootNode, nameof(DataIslandCacheSizeLimit), DefaultDataIslandCacheSizeLimit);
        }

        /// <summary>
        /// 数据岛缓存大小上限
        /// </summary>
        [XmlIgnoreValue(DefaultDataIslandCacheSizeLimit)]
        public long DataIslandCacheSizeLimit
        {
            get;
            set;
        } = DefaultDataIslandCacheSizeLimit;

        /// <summary>
        /// 
        /// </summary>
        public override string SectionName
        {
            get { return SECTION_NAME; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="rootNode"></param>
        protected override void Serialize(IRunningContext runningContext, XmlNode rootNode)
        {
            XmlUtil.AddAttribute(rootNode, nameof(DataIslandCacheSizeLimit), Plain.Serialize(DataIslandCacheSizeLimit));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static KernelConfiguration GetCurrent(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Configuration.GetSection<KernelConfiguration>(SECTION_NAME);
        }
    }
}
