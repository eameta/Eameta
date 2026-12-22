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
using Ea.Authorization;
using Ea.Data;
using Ea.Json;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 对角色授权页面
    /// </summary>
    [QueryString(PARAM_ROLE, typeof (DataKey), true)]
    [GuidAttribute("c7d37403-3d0f-49ca-964e-260f51929567")] //0374d3c70f3dca49964e260f51929567
    public sealed class Authorize : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ROLE = "role";

        RepeatableTabControl tabControl;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            DataKey roleKey = QueryString.Get<DataKey>(PARAM_ROLE);
            DataToken role = new DataToken(roleKey, Inquiry.GetToken(RunningContext, roleKey));
            current.Set(role);

            current.Set(Service<IRightService>().GetRoleRight(RunningContext, roleKey));
            ICollection<ModuleGroup> moduleGroups = Service<IModuleGroupService>().Groups;
            current.SetMulti(moduleGroups);
            // 模块组键值集合，用于客户端脚本
            List<Comb> moduleGroupIds = CUtil.Convert<ModuleGroup, Comb>(moduleGroups, delegate (ModuleGroup group) { return group.Id; });
            current.Set(moduleGroupIds);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<RoleRight>().Add<DataToken>().Add<List<Comb>>().AddMulti<ModuleGroup>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            DataToken role = DataContext.Get<DataToken>();
            PageSubtitle = role.Token;

            List<Comb> moduleGroupIds = DataContext.Get<List<Comb>>();

            tabControl.AddAttribute("ea-authorize-module-groups", CUtil.Join(moduleGroupIds, ","));

            JsonObject options = new JsonObject().AddValue("tabControlId", tabControl.ClientId)
                .Add("moduleGroupIds", new JsonArray().AddRange<Comb>(moduleGroupIds, delegate(Comb id) { return (object)Plain.Serialize(id); }));

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(tabControl).Append(".EaAuthorize();"));
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            // 保存
            HtmlButton.CreatePrimary(GetString(UsualText.Save))
                .AppendTo<HtmlButton>(head.Right)
                .SetFollowupAction(ButtonFollowupAction.None)
                .AddSubmit(Save);

            // 删除
            HtmlButton.CreateDanger(GetString(UsualText.Delete))
                .AppendTo<HtmlButton>(head.Right)
                .SetFollowupAction(ButtonFollowupAction.Return)
                .AddSubmit(Delete);

            HtmlDiv body = CreateBody(Controls);

            tabControl = new RepeatableTabControl();
            body.Controls.Add(tabControl);

            tabControl.ItemGroupCreate += ItemGroupCreate;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeatableTabPage tabPage = new RepeatableTabPage(groupIndex);
            tabPage.AddDataBinding(delegate (DataContext dataContext, Control control)
                {
                    ModuleGroup moduleGroup = dataContext.Get<ModuleGroup>();
                    RoleRight roleRight = dataContext.Get<RoleRight>();
                    if (IsAnyTrue(control.RunningContext, roleRight, moduleGroup))
                    {
                        control.As<TabPage>().HeadLinkCssName.Add(ColorCssName.TextSuccess, TextCssName.FontWeightBold);
                    }
                    else
                    {
                        control.As<TabPage>().HeadLinkCssName.Add(ColorCssName.TextBodySecondary);
                    }
                });
            container.Add(tabPage);

            tabPage.Head.Add(new ModuleGroupTabHead());
            tabPage.Content.Add(new ModuleGroupTabContent());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleRight"></param>
        /// <param name="moduleGroup"></param>
        /// <returns></returns>
        private static bool IsAnyTrue(IRunningContext runningContext, RoleRight roleRight, ModuleGroup moduleGroup)
        {
            foreach(Module module in runningContext.Service<IModuleService>().Modules)
            {
                if (module.Group.Id == moduleGroup.Id)
                {
                    ModuleRight moduleRight;
                    if (roleRight.Modules.TryGet(module.Id, out moduleRight) && moduleRight.Value)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="eventArgs"></param>
        private void Save(object sender, ButtonEventArgs eventArgs)
        {
            Collect(false);
            RoleRight roleRight = DataContext.Get<RoleRight>();
            Transact($"修改角色权限（{roleRight.RoleKey}）", new RoleRightSetCommand(roleRight));
            Script.RegisterAfterJs(Script.GetToastJs("角色权限已保存！"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="eventArgs"></param>
        private void Delete(object sender, ButtonEventArgs eventArgs)
        {
            RoleRight roleRight = DataContext.Get<RoleRight>();
            Transact($"删除角色权限（{roleRight.RoleKey}）", new RoleRightDeleteCommand(roleRight.RoleKey));
        }

        #region 内嵌类 - 模块组授权标签头

        /// <summary>
        /// 
        /// </summary>
        private sealed class ModuleGroupTabHead: Control
        {
            private readonly HtmlText text;

            /// <summary>
            /// 
            /// </summary>
            public ModuleGroupTabHead()
            {
                Controls.Add(text = new HtmlText());
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                ModuleGroup moduleGroup = DataContext.Get<ModuleGroup>();
                text.Value = moduleGroup.DisplayName.Get(RunningContext);
            }
        }

        #endregion

        #region 内嵌类 - 模块组授权标签内容

        /// <summary>
        /// 
        /// </summary>
        private sealed class ModuleGroupTabContent: Control, INamingContainer
        {
            /// <summary>
            /// 
            /// </summary>
            public ModuleGroupTabContent(): base(DataResourceCreatingType.InheritClearMulti)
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

                ModuleGroup moduleGroup = current.Get<ModuleGroup>();
                current.SetMulti(moduleGroup.GetSortedModules(RunningContext));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.AddMulti<Module>();
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void CreateChildControls()
            {
                Repeater repeater = new Repeater();
                repeater.ItemGroupCreate += ItemGroupCreate;

                RepeaterGridColumnarRenderer renderer = new RepeaterGridColumnarRenderer();
                renderer.ColumnCount = 3;
                renderer.IsFluid = true;
                repeater.Renderer = renderer;

                Controls.Add(repeater);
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
                repeaterItem.Controls.Add(new AuthorizeModulePanel());
            }
        }

        #endregion
    }
}