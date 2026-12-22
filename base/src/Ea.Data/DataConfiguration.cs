// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
        /// 数据缓存默认过期时间（秒）
        /// </summary>
        public const int DefaultCacheExpirationSeconds = 300;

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

            CacheExpirationSeconds = XmlUtil.ReadAttrInt32(rootNode, nameof(CacheExpirationSeconds), DefaultCacheExpirationSeconds);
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
        /// 数据缓存过期时间（秒）。0 或负数表示不过期。
        /// </summary>
        public int CacheExpirationSeconds
        {
            get;
            set;
        } = DefaultCacheExpirationSeconds;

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

            XmlUtil.AddAttribute(rootNode, nameof(CacheExpirationSeconds), Plain.Serialize(CacheExpirationSeconds));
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
