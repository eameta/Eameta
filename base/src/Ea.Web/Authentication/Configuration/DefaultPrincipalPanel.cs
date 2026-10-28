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
    internal sealed class DefaultPrincipalPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public DefaultPrincipalPanel() : base(DataResourceCreatingType.InheritClearMulti)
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
            current.SetMulti(ac.DefaultPrincipals.Items);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<DefaultPrincipalItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            ButtonsBar head = ButtonsBar.CreateTop();
            Controls.Add(head);

            head.Left.Add(HtmlSpan.BadgeBoolean<AuthenticationConfiguration>($"{nameof(AuthenticationConfiguration.DefaultPrincipals)}.{nameof(DefaultPrincipals.Enable)}", BooleanMeaning.EnableDisable2));

            head.Right.Add(new ToggleEnableButton());

            HtmlA.Create<DefaultPrincipalItemAdd>(RunningContext, GetString(UsualText.Add))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline)
                .AddDataBinding<AuthenticationConfiguration>((control, ac) =>
                {
                    control.SetVisible(ac.DefaultPrincipals.Enable);
                })
                .AppendTo(head.Right);

            Table grid = Table.CreateSecond();
            Controls.Add(grid);
            grid.ColumnEval<DefaultPrincipalItem>(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.Inspect)), nameof(DefaultPrincipalItem.Inspect));

            grid.ColumnWith<HtmlSpan>(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.LoginableId)),
                delegate(HtmlSpan span)
                {
                    span.AddDataBinding((dataContext, control) =>
                    {
                        DefaultPrincipalItem item = dataContext.Get<DefaultPrincipalItem>();
                        string loginableName;
                        try
                        {
                            loginableName = item.GetLoginableName(control.RunningContext);
                        }
                        catch (Exception ex)
                        {
                            loginableName = EaException.Brief(ex);
                        }
                        control.As<HtmlSpan>().SetContent(loginableName);
                    });
                });

            grid.ColumnEval<DefaultPrincipalItem>(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.Comment)), nameof(DefaultPrincipalItem.Comment));
            grid.ColumnEval<DefaultPrincipalItem>(GetPropertyString<DefaultPrincipalItem>(nameof(DefaultPrincipalItem.CreatingAt)), nameof(DefaultPrincipalItem.CreatingAt));
            grid.ColumnWith<DeleteButton>(GetString(UsualText.Delete), null).AddHeadStyle(HtmlStyle.Width, 5);
        }

        #region 内嵌类 - 启用/停用按钮

        /// <summary>
        /// 
        /// </summary>
        private sealed class ToggleEnableButton: HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public ToggleEnableButton()
            {
                FollowupAction = ButtonFollowupAction.None;
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                bool enable = DataContext.Get<AuthenticationConfiguration>().DefaultPrincipals.Enable;
                AddCss(BtnCssName.Btn, enable ? BtnCssName.BtnDanger : BtnCssName.BtnPrimary, BtnCssName.BtnInline);
                Content = GetString(enable ? UsualText.Disable : UsualText.Enable);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);

                AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
                bool enable = !ac.DefaultPrincipals.Enable;
                ac.DefaultPrincipals.Enable = enable;
                Transact($"设置配置：“{GetString<DefaultPrincipals>()}”设置为“{GetString(enable ? UsualText.Enable : UsualText.Disable)}”。", ac.Save);
                DirtyDataContext<AuthenticationConfiguration>();
            }
        }

        #endregion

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
                ac.DefaultPrincipals.Items.Remove(DataContext.IndexInParent);
                Transact($"删除配置项：从“{GetString<DefaultPrincipals>()}”中删除“{GetString<DefaultPrincipalItem>()}(Index={DataContext.IndexInParent})”。", ac.Save);
                DirtyDataContext<AuthenticationConfiguration>();
            }
        }

        #endregion
    }
}
