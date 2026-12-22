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
using Ea.Meta;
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
        /// 默认设计等级（无可写等级，设计功能不可用）
        /// </summary>
        public const MetaStoreType DefaultDesignStoreType = MetaStoreType.None;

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

            // 设计等级：只允许 None/Basic/Special/Implement 的枚举名称，非法值直接失败（不能静默回退为默认值）
            string designStoreType = XmlUtil.ReadAttr(rootNode, nameof(DesignStoreType), null);
            if (!String.IsNullOrEmpty(designStoreType))
            {
                MetaStoreType storeType;
                if (!Enum.TryParse(designStoreType, true, out storeType)
                    || !Enum.IsDefined(typeof(MetaStoreType), storeType)
                    || !String.Equals(storeType.ToString(), designStoreType.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new EaException(String.Format(
                        "配置节“{0}”的设计等级（DesignStoreType）值“{1}”无效，只能是 None、Basic、Special 或 Implement。",
                        SECTION_NAME,
                        designStoreType));
                }
                DesignStoreType = storeType;
            }
        }

        /// <summary>
        /// 设计等级（当前可写的元数据存储类型；None 表示设计功能不可用）
        /// </summary>
        [XmlIgnoreValue(MetaStoreType.None)]
        public MetaStoreType DesignStoreType
        {
            get;
            set;
        } = DefaultDesignStoreType;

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
            XmlUtil.AddAttribute(rootNode, nameof(DesignStoreType), DesignStoreType.ToString());
        }

        /// <summary>
        /// 获取当前可写的设计等级（None 表示设计功能不可用）
        /// </summary>
        /// <returns>当前可写的元数据存储类型。</returns>
        public MetaStoreType GetDesignStoreType()
        {
            return DesignStoreType;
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
