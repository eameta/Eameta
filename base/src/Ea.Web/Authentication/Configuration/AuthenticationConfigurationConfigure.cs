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
