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

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LoginableSpecialization
    {
        private readonly AuthenticationConfiguration parent;
        private LoginableSpecializationItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal LoginableSpecialization(AuthenticationConfiguration parent, XmlNode rootNode, ILogger logger)
        {
            this.parent = parent;

            if (rootNode == null)
            {
                logger.Debug($"Not Found \"{nameof(LoginableSpecialization)}\" Node.");
                return;
            }

            XmlNodeList childNodeList = rootNode.SelectNodes($"{nameof(Items)}/{nameof(LoginableSpecializationItem)}");
            if (childNodeList == null)
            {
                logger.Debug($"Not Found Children Under \"{nameof(LoginableSpecialization)}\" Node.");
            }
            else
            {
                foreach (XmlNode childNode in childNodeList)
                {
                    Items.Add(new LoginableSpecializationItem(childNode, logger));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public LoginableSpecializationItemCollection Items
        {
            get { return items ??= new LoginableSpecializationItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlElement rootNode = XmlUtil.CreateChildElement(parentNode, nameof(LoginableSpecialization));
            Items.Serialize(runningContext, rootNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        /// <returns></returns>
        internal SystemRoles GetSystemRoles(Identity identity)
        {
            SystemRoles roles = SystemRoles.None;

            LoginableSpecializationItem item = null;

            // 先按登录账号查找
            if (!identity.LoginableId.IsEmpty)
            {
                Items.TryGet(identity.LoginableId, out item);
            }
            
            // 继续按用户查找
            if (item == null && !identity.UserKey.IsEmpty)
            {
                Items.TryGet(identity.UserKey, out item);
            }

            if (item != null)
            {
                if (item.IsDesigners)
                {
                    roles |= SystemRoles.Designers;
                }
                if (item.IsSuperAdministrators)
                {
                    roles |= SystemRoles.SuperAdministrators;
                }
                if (item.IsAdministrators)
                {
                    roles |= SystemRoles.Administrators;
                }
            }

            return roles;
        }
    }
}
