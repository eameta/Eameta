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
using Ea.Authorization;
using Ea.Customization.Configuration;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [Ea.Customization.Configuration.ConfigurationSectionAttribute(SECTION_NAME)]
    public sealed class RequestConfiguration: Ea.Customization.Configuration.EaConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        public const string SECTION_NAME = "Ea.Request";

        private const int Default_LogBodyMaxLength = 1024 * 100;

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
                IsLogRequestHeaders = XmlUtil.ReadAttrBoolean(rootNode, nameof(IsLogRequestHeaders), false);
                IsLogRequestBody = XmlUtil.ReadAttrBoolean(rootNode, nameof(IsLogRequestBody), false);
                LogRequestBodyMaxLength = XmlUtil.ReadAttrInt32(rootNode, nameof(LogRequestBodyMaxLength), Default_LogBodyMaxLength);

                IsLogResponseHeaders = XmlUtil.ReadAttrBoolean(rootNode, nameof(IsLogResponseHeaders), false);
                IsLogResponseBody = XmlUtil.ReadAttrBoolean(rootNode, nameof(IsLogResponseBody), false);
                LogResponseBodyMaxLength = XmlUtil.ReadAttrInt32(rootNode, nameof(LogResponseBodyMaxLength), Default_LogBodyMaxLength);
            }
        }

        /// <summary>
        /// 启用日志
        /// </summary>
        public bool EnableLog { get; private set; } = true;

        /// <summary>
        /// 是否记录请求头
        /// </summary>
        public bool IsLogRequestHeaders { get; private set; } = false;

        /// <summary>
        /// 是否记录请求体
        /// </summary>
        public bool IsLogRequestBody { get; private set; } = false;

        /// <summary>
        /// 记录请求体上限长度，超过截断
        /// </summary>
        public int LogRequestBodyMaxLength { get; private set; } = Default_LogBodyMaxLength;

        /// <summary>
        /// 是否记录响应头
        /// </summary>
        public bool IsLogResponseHeaders { get; private set; } = false;

        /// <summary>
        /// 是否记录响应体
        /// </summary>
        public bool IsLogResponseBody { get; private set; } = false;

        /// <summary>
        /// 记录响应体上限长度，超过截断
        /// </summary>
        public int LogResponseBodyMaxLength { get; private set; } = Default_LogBodyMaxLength;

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
                XmlUtil.AddAttribute(rootNode, nameof(IsLogRequestHeaders), Plain.Serialize(IsLogRequestHeaders));
                XmlUtil.AddAttribute(rootNode, nameof(IsLogRequestBody), Plain.Serialize(IsLogRequestBody));
                if (LogRequestBodyMaxLength != Default_LogBodyMaxLength)
                {
                    XmlUtil.AddAttribute(rootNode, nameof(LogRequestBodyMaxLength), Plain.Serialize(LogRequestBodyMaxLength));
                }

                XmlUtil.AddAttribute(rootNode, nameof(IsLogResponseHeaders), Plain.Serialize(IsLogResponseHeaders));
                XmlUtil.AddAttribute(rootNode, nameof(IsLogResponseBody), Plain.Serialize(IsLogResponseBody));
                if (LogResponseBodyMaxLength != Default_LogBodyMaxLength)
                {
                    XmlUtil.AddAttribute(rootNode, nameof(LogResponseBodyMaxLength), Plain.Serialize(LogResponseBodyMaxLength));
                }

            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static RequestConfiguration GetCurrent(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Configuration.GetSection<RequestConfiguration>(SECTION_NAME);
        }
    }
}
