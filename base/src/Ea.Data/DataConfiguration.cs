using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml;
using Ea.Customization.Configuration;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ConfigurationSectionAttribute(SECTION_NAME)]
    public sealed class DataConfiguration: Customization.Configuration.EaConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        public const int DefaultLogThresholdMilliseconds = 1000;

        /// <summary>
        /// 
        /// </summary>
        public const string SECTION_NAME = "Ea.Data";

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

            EnableLog = XmlUtil.ReadAttrBoolean(rootNode, nameof(EnableLog), true);
            if (EnableLog)
            {
                LogThresholdMilliseconds = XmlUtil.ReadAttrInt32(rootNode, nameof(LogThresholdMilliseconds), DefaultLogThresholdMilliseconds);
            }
        }

        /// <summary>
        /// 启用日志
        /// </summary>
        public bool EnableLog
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 启用日志记录的耗时阈值（毫秒），执行时间大于本阈值时记录Sql日志
        /// </summary>
        public int LogThresholdMilliseconds
        {
            get;
            set;
        } = DefaultLogThresholdMilliseconds;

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
            XmlUtil.AddAttribute(rootNode, nameof(EnableLog), Plain.Serialize(EnableLog));
            if (EnableLog)
            {
                XmlUtil.AddAttribute(rootNode, nameof(LogThresholdMilliseconds), Plain.Serialize(LogThresholdMilliseconds));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static DataConfiguration GetCurrent(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Configuration.GetSection<DataConfiguration>(SECTION_NAME);
        }
    }
}
