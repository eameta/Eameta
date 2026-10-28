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
    [GuidAttribute("572a8303-3dce-4e73-802c-c702aa4aeaf8")] //03832a57ce3d734e802cc702aa4aeaf8
    sealed class AuthenticationConfigurationModify : AbstractConfigurationSectionPage<AuthenticationConfiguration>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(current.Get<AuthenticationConfiguration>().PasswordStrength);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<PasswordStrength>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.Modify0, GetString<AuthenticationConfiguration>());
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

            cellPanel.CreateFormTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionTimeout)));
            cellPanel.CreateFormContent(new PropertyInt32Input<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionTimeout)),
                new HtmlDiv().SetContent($"单位为分钟，默认值为{AuthenticationConfiguration.SESSION_EXPIRATION_TIMEOUT}分钟").AddCss(FormCssName.FormText));

            cellPanel.CreateFormTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionInactiveTimeout)));
            cellPanel.CreateFormContent(new PropertyInt32Input<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionInactiveTimeout)),
                new HtmlDiv().SetContent($"单位为分钟，默认值为{AuthenticationConfiguration.SESSION_INACTIVE_TIMEOUT}分钟").AddCss(FormCssName.FormText));

            cellPanel.CreateFormTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionSaveIntervalSec)));
            cellPanel.CreateFormContent(new PropertyInt32Input<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionSaveIntervalSec)),
                new HtmlDiv().SetContent($"单位为秒，默认值为{AuthenticationConfiguration.SESSION_SAVE_INTERVAL_SEC}秒").AddCss(FormCssName.FormText));

            cellPanel.CreateFormGroup(GetString<PasswordStrength>());

            // 密码最小长度
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.PreferredPasswordLength)));
            cellPanel.CreateFormContent(new PropertyInt32Input<PasswordStrength>(nameof(PasswordStrength.PreferredPasswordLength))
            {
                PlaceHolder = GetString(UsualText.ZeroMeansUnlimiting)
            });

            // 是否要求同时有大小写字母
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.RequiresUpperAndLowerCaseCharacters)));
            cellPanel.CreateFormContent(new PropertyBooleanCheck<PasswordStrength>(nameof(PasswordStrength.RequiresUpperAndLowerCaseCharacters)));

            // 数字个数
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.MinimumNumericCharacters)));
            cellPanel.CreateFormContent(new PropertyInt32Input<PasswordStrength>(nameof(PasswordStrength.MinimumNumericCharacters))
            {
                PlaceHolder = GetString(UsualText.ZeroMeansUnlimiting)
            });

            // 特殊符号个数
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.MinimumSymbolCharacters)));
            cellPanel.CreateFormContent(new PropertyInt32Input<PasswordStrength>(nameof(PasswordStrength.MinimumSymbolCharacters))
            {
                PlaceHolder = GetString(UsualText.ZeroMeansUnlimiting)
            });

            // 特殊符号范围
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.ValidSymbolCharacters)));
            cellPanel.CreateFormContent(new PropertyStringInput<PasswordStrength>(nameof(PasswordStrength.ValidSymbolCharacters))
            {
                PlaceHolder = PasswordStrength.SYMBOLS
            });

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
            AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
            Transact($"设置配置：{GetString<AuthenticationConfiguration>()}。", ac.Save);
        }
    }
}
