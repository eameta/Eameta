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
using System.Net;
using System.Text;
using System.Xml;
using Ea.Authorization;
using Ea.Logging;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 设计角色进入设置（仅用于系统非正常状态或初始态）
    /// </summary>
    public sealed class DesignAccess
    {
        private AuthenticationConfiguration parent;
        private DesignAccessItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal DesignAccess(AuthenticationConfiguration parent, XmlNode rootNode, ILogger logger)
        {
            this.parent = parent;

            if (rootNode == null)
            {
                logger.Debug($"Not Found \"{nameof(DesignAccess)}\" Node.");
                return;
            }

            XmlNodeList childNodeList = rootNode.SelectNodes($"{nameof(Items)}/{nameof(DesignAccessItem)}");
            if (childNodeList == null)
            {
                logger.Debug($"Not Found Children Under \"{nameof(DesignAccess)}\" Node.");
            }
            else
            {
                foreach (XmlNode childNode in childNodeList)
                {
                    try
                    {
                        Items.Add(new DesignAccessItem(childNode, logger));
                    }
                    catch(Exception)
                    {
                        // 忽略出错的项
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public DesignAccessItemCollection Items
        {
            get { return items ??= new DesignAccessItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipAddressString"></param>
        /// <returns></returns>
        public bool Check(string ipAddressString)
        {
            IPAddress ipAddress = IPAddress.Parse(ipAddressString);
            foreach(DesignAccessItem item in Items)
            {
                if (item.Include(ipAddress))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlElement rootNode = XmlUtil.CreateChildElement(parentNode, nameof(DesignAccess));
            Items.Serialize(runningContext, rootNode);
        }

        /// <summary>
        /// 获取指定会话对应的系统角色
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        public SystemRoles GetSystemRoles(Identity identity)
        {
            SystemRoles roles = SystemRoles.None;
            if (Check(identity.Client.Ip?.ToString()))
            {
                roles |= SystemRoles.Diagnosticians;
            }
            return roles;
        }
    }
}
