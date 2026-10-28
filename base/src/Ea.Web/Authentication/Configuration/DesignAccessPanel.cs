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
    internal sealed class DesignAccessPanel : Control, INamingContainer
    {
        /// <summary>
        /// c
        /// </summary>
        public DesignAccessPanel() : base(DataResourceCreatingType.InheritClearMulti)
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
            current.SetMulti(ac.DesignAccess.Items);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<DesignAccessItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            ButtonsBar head = ButtonsBar.CreateTop();
            Controls.Add(head);

            HtmlA.Create<DesignAccessItemAdd>(RunningContext, GetString(UsualText.Add))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline)
                .AppendTo(head.Right);

            Table grid = Table.CreateSecond();
            Controls.Add(grid);
            grid.ColumnEval<DesignAccessItem>(GetString<DesignAccessItem>(), nameof(DesignAccessItem.Inspect));
            grid.ColumnEval<DesignAccessItem>(GetPropertyString<DesignAccessItem>(nameof(DesignAccessItem.Comment)), nameof(DesignAccessItem.Comment));
            grid.ColumnEval<DesignAccessItem>(GetPropertyString<DesignAccessItem>(nameof(DesignAccessItem.CreatingAt)), nameof(DesignAccessItem.CreatingAt));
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
                ac.DesignAccess.Items.Remove(DataContext.IndexInParent);
                Transact($"删除配置项：从“{GetString<AuthenticationConfiguration>()}”中删除“{GetString<DesignAccessItem>()}(Index={DataContext.IndexInParent})”。", ac.Save);
                DirtyDataContext<AuthenticationConfiguration>();
            }
        }

        #endregion
    }
}