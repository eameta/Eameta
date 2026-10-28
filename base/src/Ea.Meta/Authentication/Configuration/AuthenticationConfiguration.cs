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
using System.Reflection;
using System.Text;
using System.Xml;
using Ea.Authorization;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [Ea.Customization.Configuration.ConfigurationSectionAttribute(SECTION_NAME)]
    public sealed class AuthenticationConfiguration: Customization.Configuration.EaConfigurationSection
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 会话过期时长（分钟）
        /// </summary>
        public const int SESSION_EXPIRATION_TIMEOUT = 60 * 24 * 180;

        /// <summary>
        /// 会话发呆时长（分钟）
        /// </summary>
        public const int SESSION_INACTIVE_TIMEOUT = 20;

        /// <summary>
        /// 会话保存间隔（秒）
        /// </summary>
        public const int SESSION_SAVE_INTERVAL_SEC = 180;

        /// <summary>
        /// 
        /// </summary>
        public const string SECTION_NAME = "Ea.Authentication";

        private PasswordStrength passwordStrength;
        private DesignAccess designAccess;
        private LoginableSpecialization loginableSpecialization;
        private DefaultPrincipals defaultPrincipals;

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

            // 会话过期时长
            SessionTimeout = Math.Max(3, XmlUtil.ReadAttrInt32(rootNode, nameof(SessionTimeout), SESSION_EXPIRATION_TIMEOUT));
            // 会话发呆时长
            SessionInactiveTimeout = Math.Max(3, XmlUtil.ReadAttrInt32(rootNode, nameof(SessionInactiveTimeout), SESSION_INACTIVE_TIMEOUT));
            // 会话发呆时长
            SessionSaveIntervalSec = Math.Max(30, XmlUtil.ReadAttrInt32(rootNode, nameof(SessionSaveIntervalSec), SESSION_SAVE_INTERVAL_SEC));
            // 密码强度
            passwordStrength = new PasswordStrength(this, rootNode.SelectSingleNode(nameof(PasswordStrength)), Logger);
            // 设计进入
            designAccess = new DesignAccess(this, rootNode.SelectSingleNode(nameof(DesignAccess)), Logger);
            // 特殊用户设置
            loginableSpecialization = new LoginableSpecialization(this, rootNode.SelectSingleNode(nameof(LoginableSpecialization)), Logger);
            // 缺省身份设置
            defaultPrincipals = new DefaultPrincipals(this, rootNode.SelectSingleNode(nameof(DefaultPrincipals)), Logger);
        }

        /// <summary>
        /// 
        /// </summary>
        public PasswordStrength PasswordStrength
        {
            get => passwordStrength ??= new PasswordStrength(this, null, Logger);
        }

        /// <summary>
        /// 
        /// </summary>
        public DesignAccess DesignAccess
        {
            get { return designAccess ??= new DesignAccess(this, null, Logger); }
        }

        /// <summary>
        /// 
        /// </summary>
        public LoginableSpecialization LoginableSpecialization
        {
            get { return loginableSpecialization ??= new LoginableSpecialization(this, null, Logger); }
        }

        /// <summary>
        /// 缺省身份设置
        /// </summary>
        public DefaultPrincipals DefaultPrincipals
        {
            get { return defaultPrincipals ??= new DefaultPrincipals(this, null, Logger); }
        }

        /// <summary>
        /// 会话过期时长（分钟）
        /// </summary>
        public int SessionTimeout
        {
            get;
            private set;
        } = SESSION_EXPIRATION_TIMEOUT;

        /// <summary>
        /// 会话发呆时长（分钟）
        /// </summary>
        public int SessionInactiveTimeout
        {
            get;
            private set;
        } = SESSION_INACTIVE_TIMEOUT;

        /// <summary>
        /// 会话保存间隔（秒）
        /// </summary>
        public int SessionSaveIntervalSec
        {
            get;
            private set;
        } = SESSION_SAVE_INTERVAL_SEC;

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
            XmlUtil.SetAttribute(rootNode, nameof(SessionTimeout), SessionTimeout.ToString());
            XmlUtil.SetAttribute(rootNode, nameof(SessionInactiveTimeout), SessionInactiveTimeout.ToString());
            PasswordStrength.Serialize(runningContext, rootNode);
            DesignAccess.Serialize(runningContext, rootNode);
            LoginableSpecialization.Serialize(runningContext, rootNode);
            DefaultPrincipals.Serialize(runningContext, rootNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="identity"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        public SystemRoles GetSystemRoles(Kernel kernel, Identity identity, IPAddress ip, bool isLocal)
        {
            SystemRoles roles = SystemRoles.None;

            if (isLocal || EaConfigurationSection.GetCurrent().Authentication.ContainsDiagnosisAccessIpAddress(ip?.ToString()))
            {
                roles |= SystemRoles.Diagnosticians;
            }
            if (DesignAccess.Check(ip))
            {
                roles |= SystemRoles.Designers;
            }
            roles |= LoginableSpecialization.GetSystemRoles(identity);

            return roles;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static AuthenticationConfiguration GetCurrent(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.Configuration.GetSection<AuthenticationConfiguration>(SECTION_NAME);
        }
    }
}
