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

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [Ea.Customization.Configuration.ConfigurationSectionAttribute(SECTION_NAME)]
    public sealed class WebConfiguration: Ea.Customization.Configuration.EaConfigurationSection
    {
        /// <summary>
        /// 
        /// </summary>
        public const string DATA_ISLAND_PARAM_NAME = "__island";

        /// <summary>
        /// 
        /// </summary>
        public const string SECTION_NAME = "Ea.Web";

        /// <summary>
        /// 页面加载超时秒数的默认值
        /// </summary>
        internal const int DEFAULT_PAGE_LOADING_TIMEOUT_SECONDS = 120;

        private string dataIslandParamName = DATA_ISLAND_PARAM_NAME;
        private string expectedHosts;
        private IList<string> expectedHostsList;
        private WebConfigurationAuthentication authentication;

        /// <summary>
        /// 数据岛参数名
        /// </summary>
        public string DataIslandParamName
        {
            get { return dataIslandParamName; }
            set { dataIslandParamName = value; }
        }

        /// <summary>
        /// 页面加载超时秒数，0 表示不限制
        /// </summary>
        public int PageLoadingTimeoutSeconds { get; set; } = DEFAULT_PAGE_LOADING_TIMEOUT_SECONDS;

        /// <summary>
        /// 期望的Host，多个以逗号分割
        /// </summary>
        public string ExpectedHosts
        {
            get => expectedHosts;
            set
            {
                expectedHosts = value;
                expectedHostsList = null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<string> ExpectedHostsList
        {
            get => expectedHostsList ??= BuildExpectedHostsList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IList<string> BuildExpectedHostsList()
        {
            List<string> list = new List<string>();
            string text = ExpectedHosts;
            if (!string.IsNullOrWhiteSpace(text))
            {
                text = text.Trim().ToLower();
                foreach (string part in text.Split(','))
                {
                    string partProcessed = part.Trim();
                    if (string.IsNullOrEmpty(partProcessed) || list.Contains(partProcessed))
                    {
                        continue;
                    }
                    list.Add(partProcessed);
                }
            }
            return list.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public WebConfigurationAuthentication Authentication
        {
            get => authentication ??= new WebConfigurationAuthentication(null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool HasExpectedHosts()
        {
            return !string.IsNullOrWhiteSpace(expectedHosts) && ExpectedHostsList.Count > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        protected override void Load(XmlElement rootNode)
        {
            if (rootNode != null)
            {
                DataIslandParamName = XmlUtil.ReadAttr(rootNode, nameof(DataIslandParamName), DATA_ISLAND_PARAM_NAME);
                ExpectedHosts = XmlUtil.ReadAttr(rootNode, nameof(ExpectedHosts), null);
                PageLoadingTimeoutSeconds = XmlUtil.ReadAttrInt32(rootNode, nameof(PageLoadingTimeoutSeconds), DEFAULT_PAGE_LOADING_TIMEOUT_SECONDS);
            }
            authentication = new WebConfigurationAuthentication(rootNode?.SelectSingleNode(WebConfigurationAuthentication.NODE_NAME));
        }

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
            if (DataIslandParamName != DATA_ISLAND_PARAM_NAME)
            {
                XmlUtil.AddAttribute(rootNode, nameof(DataIslandParamName), DataIslandParamName);
            }
            if (!string.IsNullOrEmpty(ExpectedHosts))
            {
                XmlUtil.AddAttribute(rootNode, nameof(ExpectedHosts), ExpectedHosts);
            }
            if (PageLoadingTimeoutSeconds != DEFAULT_PAGE_LOADING_TIMEOUT_SECONDS)
            {
                XmlUtil.AddAttribute(rootNode, nameof(PageLoadingTimeoutSeconds), Plain.Serialize(PageLoadingTimeoutSeconds));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static WebConfiguration GetCurrent(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Configuration.GetSection<WebConfiguration>(SECTION_NAME);
        }
    }
}
