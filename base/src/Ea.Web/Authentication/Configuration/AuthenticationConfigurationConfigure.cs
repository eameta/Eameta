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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authentication.Configuration;
using Ea.Extensive;
using Ea.Web.Configuration;
using Ea.Web.UI;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(AuthenticationConfiguration))]
    [GuidAttribute("c6d37403-9d7d-42f0-b2d1-c18f304c7d29")] //0374d3c67d9df042b2d1c18f304c7d29
    sealed class AuthenticationConfigurationConfigure : AbstractConfigurationConfigure<AuthenticationConfiguration>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            CreateBaseFieldset(body.Controls);
            CreateDefaultPrincipalFieldset(body.Controls);
            CreateDesignAccessFieldset(body.Controls);
            CreateUserSpecializationFieldset(body.Controls);
        }

        /// <summary>
        /// 基本信息
        /// </summary>
        /// <param name="container"></param>
        private void CreateBaseFieldset(ControlCollection container)
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            container.Add(fieldset);
            fieldset.AddCss(FieldsetCssName.Normal);

            fieldset.AddTitle(GetString(UsualText.BaseInfo));
            fieldset.Body.Add(new BaseInfoPanel());
        }

        /// <summary>
        /// 缺省身份设置（来自指定IP的请求未登录时以免登录身份进入）
        /// </summary>
        /// <param name="container"></param>
        private void CreateDefaultPrincipalFieldset(ControlCollection container)
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            container.Add(fieldset);
            fieldset.AddCss(FieldsetCssName.Normal);

            fieldset.AddTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.DefaultPrincipals)));
            fieldset.Body.Add(new DefaultPrincipalPanel());
        }

        /// <summary>
        /// 设置组身份控制
        /// </summary>
        /// <param name="container"></param>
        private void CreateDesignAccessFieldset(ControlCollection container)
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            container.Add(fieldset);
            fieldset.AddCss(FieldsetCssName.Normal);

            fieldset.AddTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.DesignAccess)));
            fieldset.Body.Add(new DesignAccessPanel());
        }

        /// <summary>
        /// 特殊用户身份控制
        /// </summary>
        /// <param name="container"></param>
        private void CreateUserSpecializationFieldset(ControlCollection container)
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            container.Add(fieldset);
            fieldset.AddCss(FieldsetCssName.Normal);

            fieldset.AddTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.LoginableSpecialization)));
            fieldset.Body.Add(new LoginableSpecializationPanel());
        }
    }
}
