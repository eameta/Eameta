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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LoginableSpecializationItem
    {
        /// <summary>
        /// 用户特殊配置
        /// </summary>
        public LoginableSpecializationItem()
        {
        }

        /// <summary>
        /// 用户特殊配置
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="section"></param>
        public LoginableSpecializationItem(XmlNode section, ILogger logger)
        {
            LoginableId = Plain.DeserializeComb(XmlUtil.ReadAttr(section, nameof(LoginableId)));
            UserKey = Plain.DeserializeDataKey(XmlUtil.ReadAttr(section, nameof(UserKey)));
            PasswordLocked = Plain.DeserializeBoolean(XmlUtil.ReadAttr(section, nameof(PasswordLocked)));
            SessionSharing = Plain.DeserializeBoolean(XmlUtil.ReadAttr(section, nameof(SessionSharing)));
            IsDesigners = Plain.DeserializeBoolean(XmlUtil.ReadAttr(section, nameof(IsDesigners)));
            IsSuperAdministrators = Plain.DeserializeBoolean(XmlUtil.ReadAttr(section, nameof(IsSuperAdministrators)));
            IsAdministrators = Plain.DeserializeBoolean(XmlUtil.ReadAttr(section, nameof(IsAdministrators)));
        }

        /// <summary>
        /// 登录账号标识
        /// </summary>
        public Comb LoginableId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetLoginableName(IRunningContext runningContext)
        {
            if (LoginableId.IsEmpty)
            {
                return LoginableId.ToString();
            }

            Edata data;
            if (BentitySpec.Get<LoginableBentitySpec>(runningContext).TryGet(runningContext, LoginableId, out data))
            {
                return data.GetToken(runningContext.Kernel);
            }

            return LoginableId.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public DataKey GetUserKeyByLoginable(IRunningContext runningContext)
        {
            if (LoginableId.IsEmpty)
            {
                return DataKey.Empty;
            }

            LoginableBentitySpec bentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (bentitySpec.TryGet(runningContext, LoginableId, out Edata data))
            {
                return data.GetDataKey(bentitySpec.UserBfield.EntityBicite);
            }

            return DataKey.Empty;
        }

        /// <summary>
        /// 用户全键
        /// </summary>
        public DataKey UserKey
        {
            get;
            set;
        }

        /// <summary>
        /// 锁定密码（锁定后用户不能更改密码）
        /// </summary>
        public bool PasswordLocked
        {
            get;
            set;
        }

        /// <summary>
        /// 允许会话共享（即同一用户同时多次登录）
        /// </summary>
        public bool SessionSharing
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是设计组成员（即为当前用户授予设计组角色）
        /// </summary>
        public bool IsDesigners
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是超级管理组成员（即为当前用户授予超级管理组角色）
        /// </summary>
        public bool IsSuperAdministrators
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是管理组成员（即为当前用户授予管理组角色）
        /// </summary>
        public bool IsAdministrators
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlNode rootNode = XmlUtil.CreateChildElement(parentNode, nameof(LoginableSpecializationItem));

            XmlUtil.AddAttribute(rootNode, nameof(LoginableId), Plain.Serialize(LoginableId));
            XmlUtil.AddAttribute(rootNode, nameof(UserKey), Plain.Serialize(UserKey));
            XmlUtil.AddAttribute(rootNode, nameof(IsDesigners), Plain.Serialize(IsDesigners));
            XmlUtil.AddAttribute(rootNode, nameof(IsSuperAdministrators), Plain.Serialize(IsSuperAdministrators));
            XmlUtil.AddAttribute(rootNode, nameof(IsAdministrators), Plain.Serialize(IsAdministrators));
            XmlUtil.AddAttribute(rootNode, nameof(PasswordLocked), Plain.Serialize(PasswordLocked));
            XmlUtil.AddAttribute(rootNode, nameof(SessionSharing), Plain.Serialize(SessionSharing));
        }
    }
}