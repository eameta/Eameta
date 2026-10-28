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

using Ea.Authentication;
using Ea.Authentication.Configuration;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BaseInfoPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public BaseInfoPanel() : base(DataResourceCreatingType.Inherit) { }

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
        protected internal override void CreateChildControls()
        {
            ButtonsBar head = ButtonsBar.CreateTop();
            Controls.Add(head);

            HtmlA.Create<AuthenticationConfigurationModify>(RunningContext, GetString(UsualText.Modify))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline)
                .AppendTo(head.Right);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            Controls.Add(cellPanel);

            // 会话过期时长
            cellPanel.CreateFormTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionTimeout)));
            cellPanel.CreateFormContent(HtmlText.Eval<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionTimeout)),
                new HtmlSpan().SetContent("分钟", HtmlContentPosition.BeginSpace).AddCss(FormCssName.FormText));

            // 会话发呆时长
            cellPanel.CreateFormTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionInactiveTimeout)));
            cellPanel.CreateFormContent(HtmlText.Eval<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionInactiveTimeout)),
                new HtmlSpan().SetContent("分钟", HtmlContentPosition.BeginSpace).AddCss(FormCssName.FormText));

            // 会话保存间隔(秒)
            cellPanel.CreateFormTitle(GetPropertyString<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionSaveIntervalSec)));
            cellPanel.CreateFormContent(HtmlText.Eval<AuthenticationConfiguration>(nameof(AuthenticationConfiguration.SessionSaveIntervalSec)),
                new HtmlSpan().SetContent("秒", HtmlContentPosition.BeginSpace).AddCss(FormCssName.FormText));

            cellPanel.CreateFormGroup(GetString<PasswordStrength>());

            // 密码最小长度
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.PreferredPasswordLength)));
            cellPanel.CreateFormContent(HtmlText.Eval<PasswordStrength>(nameof(PasswordStrength.PreferredPasswordLength)));

            // 同时含有大小写
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.RequiresUpperAndLowerCaseCharacters)));
            cellPanel.CreateFormContent(HtmlText.BooleanProperty<PasswordStrength>(nameof(PasswordStrength.RequiresUpperAndLowerCaseCharacters)));

            // 数字个数
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.MinimumNumericCharacters)));
            cellPanel.CreateFormContent(HtmlText.Eval<PasswordStrength>(nameof(PasswordStrength.MinimumNumericCharacters)));

            // 特殊符号个数
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.MinimumSymbolCharacters)));
            cellPanel.CreateFormContent(HtmlText.Eval<PasswordStrength>(nameof(PasswordStrength.MinimumSymbolCharacters)));

            // 特殊符号范围
            cellPanel.CreateFormTitle(GetPropertyString<PasswordStrength>(nameof(PasswordStrength.ValidSymbolCharacters)));
            cellPanel.CreateFormContent(HtmlText.Eval<PasswordStrength>(nameof(PasswordStrength.ValidSymbolCharacters)),
                new HtmlDiv().SetContent(Formatter.String(Kernel, UsualTextTemplate.DefaultValue0, PasswordStrength.SYMBOLS)).AddCss(FormCssName.FormText));
        }
    }
}