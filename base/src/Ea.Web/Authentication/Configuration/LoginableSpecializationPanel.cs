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
using System;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LoginableSpecializationPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public LoginableSpecializationPanel() : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            AuthenticationConfiguration ac = current.Get<AuthenticationConfiguration>();
            current.SetMulti(ac.LoginableSpecialization.Items);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<LoginableSpecializationItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            ButtonsBar head = ButtonsBar.CreateTop();
            Controls.Add(head);

            HtmlA.Create<LoginableSpecializationItemAdd>(RunningContext, GetString(UsualText.Add))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline)
                .AppendTo(head.Right);

            Table grid = Table.CreateSecond();
            Controls.Add(grid);
            grid.ColumnWith<HtmlSpan>(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.LoginableId)),
                delegate(HtmlSpan span)
                {
                    span.AddDataBinding((dataContext, control) =>
                    {
                        LoginableSpecializationItem item = dataContext.Get<LoginableSpecializationItem>();
                        string loginableName;
                        try
                        {
                            loginableName = item.GetLoginableName(control.RunningContext);
                        }
                        catch(Exception ex)
                        {
                            loginableName = EaException.Brief(ex);
                        }
                        control.As<HtmlSpan>().SetContent(loginableName);
                    });
                });

            grid.ColumnBoolean<LoginableSpecializationItem>(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsSuperAdministrators)), 
                nameof(LoginableSpecializationItem.IsSuperAdministrators), BooleanMeaning.YesNo, BgCssName.BgSuccess, BgCssName.BgSecondary).AddAllCss(TextCssName.TextCenter);

            grid.ColumnBoolean<LoginableSpecializationItem>(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsAdministrators)),
                nameof(LoginableSpecializationItem.IsAdministrators), BooleanMeaning.YesNo, BgCssName.BgSuccess, BgCssName.BgSecondary).AddAllCss(TextCssName.TextCenter);

            grid.ColumnBoolean<LoginableSpecializationItem>(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.IsDesigners)), 
                nameof(LoginableSpecializationItem.IsDesigners), BooleanMeaning.YesNo, BgCssName.BgSuccess, BgCssName.BgSecondary).AddAllCss(TextCssName.TextCenter);

            grid.ColumnBoolean<LoginableSpecializationItem>(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.PasswordLocked)),
                nameof(LoginableSpecializationItem.PasswordLocked), BooleanMeaning.YesNo, BgCssName.BgSuccess, BgCssName.BgSecondary).AddAllCss(TextCssName.TextCenter);

            grid.ColumnBoolean<LoginableSpecializationItem>(GetPropertyString<LoginableSpecializationItem>(nameof(LoginableSpecializationItem.SessionSharing)),
                nameof(LoginableSpecializationItem.SessionSharing), BooleanMeaning.YesNo, BgCssName.BgSuccess, BgCssName.BgSecondary).AddAllCss(TextCssName.TextCenter);

            grid.ColumnWith<HtmlA>(GetString(UsualText.Modify), htmlA =>
            {
                htmlA.SetResponder<LoginableSpecializationItemModify>()
                .AddDataBinding<LoginableSpecializationItem>((a, item) => a.AddParameter(LoginableSpecializationItemModify.PARAM_LOGINABLE, item.LoginableId))
                .SetContent(GetString(UsualText.Modify))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline);
            }).AddHeadStyle(HtmlStyle.Width, 5);

            grid.ColumnWith<DeleteButton>(GetString(UsualText.Delete), null).AddHeadStyle(HtmlStyle.Width, 5);
        }

        #region 内嵌类 - 删除按钮

        /// <summary>
        /// 
        /// </summary>
        private sealed class DeleteButton: HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public DeleteButton()
            {
                FollowupAction = ButtonFollowupAction.None;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();
                AddCss(BtnCssName.Btn, BtnCssName.BtnDanger, BtnCssName.BtnMini);
                Content = GetString(UsualText.Delete);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);

                AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
                ac.LoginableSpecialization.Items.Remove(DataContext.Get<LoginableSpecializationItem>().LoginableId);
                Transact($"删除配置项：从“{GetString<AuthenticationConfiguration>()}”中删除“{GetString<DesignAccessItem>()}(Index={DataContext.IndexInParent})”。", ac.Save);
                DirtyDataContext<AuthenticationConfiguration>();
            }
        }

        #endregion
    }
}