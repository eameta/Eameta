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
        public DateTimeOffset ModifyTime
        {
            get;
            private set;
        } = DateTimeOffset.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        protected override sealed void DeserializeSection(XmlReader reader)
        {
            XmlElement xmlElement = XmlUtil.GetXmlElement(reader);
            ModifyTime = XmlUtil.ReadAttrDateTimeOffset(xmlElement, nameof(ModifyTime), DateTime.MaxValue);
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

            ModifyTime = DateTimeOffset.Now;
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
