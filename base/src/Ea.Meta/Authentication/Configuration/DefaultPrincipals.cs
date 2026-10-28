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
using System.Net;
using System.Xml;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 缺省身份设置（未登录时，来自指定IP的请求自动以指定登录账号身份进入）
    /// </summary>
    public sealed class DefaultPrincipals
    {
        /// <summary>
        /// 
        /// </summary>
        public const string NODE_NAME = "DefaultPrincipals";

        private readonly AuthenticationConfiguration parent;
        private DefaultPrincipalItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal DefaultPrincipals(AuthenticationConfiguration parent, XmlNode rootNode, ILogger logger)
        {
            this.parent = parent;

            if (rootNode == null)
            {
                logger.Debug($"Not Found \"{nameof(DefaultPrincipals)}\" Node.");
                return;
            }

            // 默认不启用
            Enable = XmlUtil.ReadAttrBoolean(rootNode, nameof(Enable), false);

            XmlNodeList childNodeList = rootNode.SelectNodes($"{nameof(Items)}/{DefaultPrincipalItem.NODE_NAME}");
            if (childNodeList == null)
            {
                logger.Debug($"Not Found Children Under \"{nameof(DefaultPrincipals)}\" Node.");
            }
            else
            {
                foreach (XmlNode childNode in childNodeList)
                {
                    try
                    {
                        Items.Add(new DefaultPrincipalItem(childNode, logger));
                    }
                    catch (Exception)
                    {
                        // 忽略出错的项
                    }
                }
            }
        }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DefaultPrincipalItemCollection Items
        {
            get { return items ??= new DefaultPrincipalItemCollection(this); }
        }

        /// <summary>
        /// 按IP尝试以缺省身份登录（未启用、未命中、或该缺省身份不可用时返回false）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        public bool TryCreateIdentity(IRunningContext runningContext, IClient client, IPAddress ip, bool isLocal, out Identity identity)
        {
            identity = null;

            if (!Enable || !Items.TryMatch(ip, out DefaultPrincipalItem item))
            {
                return false;
            }

            identity = item.CreateIdentity(runningContext, client, ip, isLocal);
            return identity != null;
        }

        /// <summary>
        /// 按IP尝试以缺省身份构造“幽灵身份”（未登录时以免登录身份进入的一种形态）：
        /// <para>
        /// 只做启用判定与IP匹配，<b>不创建、也不复用平台会话</b>，因此不写库、不产生会话标识，
        /// 仅本次请求有效（逐请求按IP判定）；未启用、未命中、或该缺省身份不可用时返回 false。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        public bool TryCreateGhostIdentity(IRunningContext runningContext, IClient client, IPAddress ip, bool isLocal, out Identity identity)
        {
            identity = null;

            if (!Enable || ip == null || !Items.TryMatch(ip, out DefaultPrincipalItem item))
            {
                return false;
            }

            identity = item.CreateGhostIdentity(runningContext, client, ip, isLocal);
            return identity != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlElement rootNode = XmlUtil.CreateChildElement(parentNode, nameof(DefaultPrincipals));
            XmlUtil.AddAttribute(rootNode, nameof(Enable), Plain.Serialize(Enable));
            Items.Serialize(runningContext, rootNode);
        }
    }
}
