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
using Ea.Extensive;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(WebConfiguration))]
    [GuidAttribute("69e98603-5f3b-4f49-842d-88f8f1b226f1")] //0386e9693b5f494f842d88f8f1b226f1
    sealed class WebConfigurationConfigure : AbstractConfigurationConfigure<WebConfiguration>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(current.Get<WebConfiguration>().Authentication);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<WebConfigurationAuthentication>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<WebConfiguration>(nameof(WebConfiguration.DataIslandParamName)));
            cellPanel.CreateFormContent(new PropertyStringInput<WebConfiguration>(nameof(WebConfiguration.DataIslandParamName))
                .SetPlaceHolder($"默认值：{WebConfiguration.DATA_ISLAND_PARAM_NAME}"));

            cellPanel.CreateFormTitle(GetPropertyString<WebConfiguration>(nameof(WebConfiguration.ExpectedHosts)));
            cellPanel.CreateFormContent(new PropertyStringInput<WebConfiguration>(nameof(WebConfiguration.ExpectedHosts)),
                new HtmlDiv().SetContent("用于防止Host欺骗，为空则不验证，以英文逗号分隔多个").AddCss(FormCssName.FormText));

            cellPanel.CreateFormTitle(GetPropertyString<WebConfiguration>(nameof(WebConfiguration.PageLoadingTimeoutSeconds)));
            cellPanel.CreateFormContent(new PropertyInt32Input<WebConfiguration>(nameof(WebConfiguration.PageLoadingTimeoutSeconds)),
                new HtmlDiv().SetContent($"页面局部刷新的等待上限（秒），0 表示不限制；超时后中止请求并关闭加载状态，刷新页面后生效。默认值：{WebConfiguration.DEFAULT_PAGE_LOADING_TIMEOUT_SECONDS}").AddCss(FormCssName.FormText));

            // 身份认证
            cellPanel.CreateFormGroup(GetString<WebConfigurationAuthentication>());

            cellPanel.CreateFormTitle(GetPropertyString<WebConfigurationAuthentication>(nameof(WebConfigurationAuthentication.IdentityCookieName)));
            cellPanel.CreateFormContent(new PropertyStringInput<WebConfigurationAuthentication>(nameof(WebConfigurationAuthentication.IdentityCookieName))
                .SetPlaceHolder($"默认值：{WebConfigurationAuthentication.DEFAULT_COOKIE_NAME_SESSION}"));

            cellPanel.CreateFormTitle(GetPropertyString<WebConfigurationAuthentication>(nameof(WebConfigurationAuthentication.IdentityQueryStringName)));
            cellPanel.CreateFormContent(new PropertyStringInput<WebConfigurationAuthentication>(nameof(WebConfigurationAuthentication.IdentityQueryStringName))
                .SetPlaceHolder($"默认值：{WebConfigurationAuthentication.DEFAULT_QUERY_PARAM_NAME_SESSION}"));

            cellPanel.CreateFormTitle(GetPropertyString<WebConfigurationAuthentication>(nameof(WebConfigurationAuthentication.LoginNameCookieName)));
            cellPanel.CreateFormContent(new PropertyStringInput<WebConfigurationAuthentication>(nameof(WebConfigurationAuthentication.LoginNameCookieName))
                .SetPlaceHolder($"默认值：{WebConfigurationAuthentication.DEFAULT_COOKIE_NAME_LOGIN_NAME}"));

            ButtonsBar bottom = CreateFoot(Controls);

            HtmlButton.CreatePrimary(GetString(UsualText.Save))
                .AddSubmit(Save)
                .AppendTo(bottom.Right);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Save(object sender, ButtonEventArgs args)
        {
            Collect();
            WebConfiguration conf = DataContext.Get<WebConfiguration>();
            Transact($"设置配置：{GetString<WebConfiguration>()}。", conf.Save);
        }
    }
}
