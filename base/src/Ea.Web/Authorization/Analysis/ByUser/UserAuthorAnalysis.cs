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

using Ea.Authorization;
using Ea.Data;
using Ea.Web.Data;
using Ea.Web.UI;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Authorization.Analysis.ByUser
{
    /// <summary>
    /// 用户权限分析
    /// </summary>
    [QueryString(PARAM_USER_KEY, typeof(string), true)]
    [GuidAttribute("58307603-5cf8-4abc-9fab-a8be72cf8b5e")] //03763058f85cbc4a9faba8be72cf8b5e
    sealed class UserAuthorAnalysis: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_USER_KEY = "user";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            DataKey userKey = QueryString.Get<DataKey>(PARAM_USER_KEY);
            current.Set(userKey);

            UserRoles userRoles = Service<IUserRoleService>().GetRoles(RunningContext, userKey);
            current.Set(userRoles);

            RoleRights roleRights = Service<IRightService>().GetUserRoleRights(RunningContext, userRoles);
            current.Set(roleRights);
            current.Set<IRight>(roleRights);

            current.SetMulti(Service<IModuleGroupService>().Groups);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DataKey>().Add<UserRoles>().Add<RoleRights>().Add<IRight>().AddMulti<ModuleGroup>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetString(UsualText.User));
            HtmlText htmlText = new HtmlText()
                .AddDataBinding<DataKey>((control, dataKey) =>
                {
                    control.As<HtmlText>().Value = Inquiry.GetToken(control.RunningContext, dataKey);
                })
                .As<HtmlText>();
            cellPanel.CreateFormContent(htmlText);

            cellPanel.CreateFormTitle(GetString(UsualText.Role));
            cellPanel.CreateFormContent(new UserRolesView());

            Repeater repeater = new Repeater();
            body.Controls.Add(repeater);
            repeater.ItemGroupCreate += ItemGroupCreate;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
            container.Add(repeaterItem);

            new UserModuleGroupAuthorAnalysis().AppendTo(repeaterItem.Controls);
        }

        #region 用户角色

        /// <summary>
        /// 用户角色
        /// </summary>
        private sealed class UserRolesView: Control, INamingContainer
        {
            private readonly Repeater repeater;

            /// <summary>
            /// 
            /// </summary>
            public UserRolesView(): base(DataResourceCreatingType.InheritClearMulti)
            {
                HtmlDl dl = new HtmlDl();
                Controls.Add(dl);
                dl.AddCss(LayoutCssName.Row);

                dl.Controls.Add(repeater = new Repeater());
                repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="arg1"></param>
            /// <param name="arg2"></param>
            private void Repeater_ItemGroupCreate(ControlCollection arg1, int arg2)
            {
                arg1.Add(new RepeaterItem(arg2).Append(new RoleGroupView()));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataContextInitialize(DataContext parent, DataContext current)
            {
                base.DataContextInitialize(parent, current);

                Dictionary<int, List<DataKey>> entityRoleKeys = new ();

                UserRoles userRoles = DataContext.Get<UserRoles>();
                foreach (DataKey roleDataKey in userRoles.RoleKeys)
                {
                    CUtil.EnsureList(entityRoleKeys, roleDataKey.EntitySn).Add(roleDataKey);
                }

                current.SetMulti(entityRoleKeys);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.AddMulti<KeyValuePair<int, List<DataKey>>>();
            }

            /// <summary>
            /// 
            /// </summary>
            private sealed class RoleGroupView: Control, INamingContainer
            {
                HtmlText roleGroupText;

                /// <summary>
                /// 
                /// </summary>
                public RoleGroupView() : base(DataResourceCreatingType.InheritClearMulti)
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
                    KeyValuePair<int, List<DataKey>> entityRoleKeys = parent.Get<KeyValuePair<int, List<DataKey>>>();
                    current.Set(GetBentity(entityRoleKeys.Key));
                    current.SetMulti(entityRoleKeys.Value);
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="parent"></param>
                /// <param name="current"></param>
                protected override void DataResourceInitialize(DataResource parent, DataResource current)
                {
                    base.DataResourceInitialize(parent, current);
                    current.Add<Bentity>().AddMulti<DataKey>();
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void PreRender()
                {
                    base.PreRender();
                    EnsureChildControls();

                    roleGroupText.Value = DataContext.Get<Bentity>().DisplayName.Get(RunningContext);
                }

                /// <summary>
                /// 
                /// </summary>
                protected internal override void CreateChildControls()
                {
                    new HtmlDt()
                        .AddCss(LayoutCssName.Col2, TextCssName.FontWeightNormal)
                        .Append(roleGroupText = new HtmlText())
                        .AppendTo(Controls);

                    Repeater repeater;
                    HtmlDd dd = new HtmlDd().AddCss(LayoutCssName.Col10).Append<HtmlDd>(repeater = new Repeater());
                    repeater.ItemGroupCreate += ItemGroupCreate;
                    dd.AppendTo(Controls);
                }

                /// <summary>
                /// 
                /// </summary>
                /// <param name="container"></param>
                /// <param name="groupIndex"></param>
                private void ItemGroupCreate(ControlCollection container, int groupIndex)
                {
                    RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
                    container.Add(repeaterItem);

                    new DataKeyView()
                        .AddCss(SpacingCssName.ME2)
                        .AddDataBinding((dataContext, control) =>
                        {
                            // 是否有授权
                            DataKey roleDataKey = dataContext.Get<DataKey>();
                            if (!control.Service<IRightService>().GetRoleRight(control.RunningContext, roleDataKey).IsEmpty)
                            {
                                control.As<DataKeyView>().AddCss(ColorCssName.TextSuccess, TextCssName.FontWeightBold);
                            }
                        }).AppendTo(repeaterItem.Controls);
                }
            }
        }

        #endregion
    }
}
