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
using Ea.Collections;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Authorization;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("82aa7603-c43a-4c37-b7f5-8693f2f2af09")] //0376aa823ac4374cb7f58693f2f2af09
    [PageTypeAttribute(PageType.Mdi, FormType.None)]
    sealed class DxlSampleEmlsAddWizard : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            ListKey<ModuleGroup, ListKey<Module, List<BentityOperation>>> moduleGroups = new ListKey<ModuleGroup, ListKey<Module, List<BentityOperation>>>();
            foreach(Operation operation in Service<IOperationService>().Operations)
            {
                if (operation.IsApi && (operation is AddOperation || operation is ModifyOperation || operation is DeleteOperation))
                {
                    CUtil.EnsureGet<ModuleGroup, Module, List<BentityOperation>>(moduleGroups, operation.Module.Group, operation.Module).Add((BentityOperation)operation);
                }
            }

            moduleGroups.Sort(ModuleGroup.CreateComparison());
            current.SetMulti(moduleGroups.GetKeyValues());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<KeyValuePair<ModuleGroup, ListKey<Module, List<BentityOperation>>>>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);

            RepeatableTabControl repeater = new RepeatableTabControl();
            body.Controls.Add(repeater);
            repeater.ItemGroupCreate += delegate (ControlCollection controls, int index)
                {
                    controls.Add(new ModuleGroupPanel(index));
                };
        }

        #region 模块组

        /// <summary>
        /// 
        /// </summary>
        private sealed class ModuleGroupPanel: RepeatableTabPage, INamingContainer
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="index"></param>
            public ModuleGroupPanel(int index) : base(index)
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
                KeyValuePair<ModuleGroup, ListKey<Module, List<BentityOperation>>> moduleGroupItem = current.Get<KeyValuePair<ModuleGroup, ListKey<Module, List<BentityOperation>>>>();
                current.Set(moduleGroupItem.Key);

                moduleGroupItem.Value.Sort(Module.CreateComparison());
                current.SetMulti(moduleGroupItem.Value.GetKeyValues());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.Add<ModuleGroup>().AddMulti<KeyValuePair<Module, List<BentityOperation>>>();
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                ModuleGroup group = DataContext.Get<ModuleGroup>();
                EnsureChildControls();
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void CreateChildControls()
            {
                Head.Add(HtmlText.DisplayName<ModuleGroup>(string.Empty));
                Repeater repeater = new Repeater();
                Content.Add(repeater);
                repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
            }

            private void Repeater_ItemGroupCreate(ControlCollection container, int index)
            {
                container.Add(new RepeaterItem(index).Append(new ModulePanel()));
            }
        }

        #endregion

        #region 模块面板

        /// <summary>
        /// 
        /// </summary>
        private sealed class ModulePanel: Control, INamingContainer
        {
            public ModulePanel(): base(DataResourceCreatingType.InheritClearMulti)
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

                KeyValuePair<Module, List<BentityOperation>> moduleItem = current.Get<KeyValuePair<Module, List<BentityOperation>>>();
                current.Set(moduleItem.Key);

                moduleItem.Value.Sort(BentityOperation.CreateComparison(RunningContext));
                current.SetMulti(moduleItem.Value);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.Add<Module>().AddMulti<BentityOperation>();
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void CreateChildControls()
            {
                HtmlFieldset fieldset = new HtmlFieldset();
                Controls.Add(fieldset);
                fieldset.AddCss(FieldsetCssName.Normal);
                fieldset.AddTitle(HtmlText.DisplayName<Module>(string.Empty));

                HtmlUl repeater = new HtmlUl(true);
                repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
                fieldset.Body.Add(repeater);
                repeater.AddCss(TypographyCssName.ListInline, TypographyCssName.ListEndWithComma);
            }

            private void Repeater_ItemGroupCreate(ControlCollection container, int index)
            {
                HtmlA hyperlink = new HtmlA();
                hyperlink.AddDataBinding<BentityOperation>(delegate (AbstractHtmlA a, BentityOperation operation)
                    {
                        a.SetResponder<DxlSampleEmlsConfig>().AddParameter(DxlSampleEmlsConfig.PARAM_OPERATION, operation.Id);
                        a.Content = operation.FullDisplayName.Get(a.RunningContext);
                    });

                container.Add(new HtmlLi(index).AddCss(TypographyCssName.ListInlineItem).Append(hyperlink));
            }
        }

        #endregion
    }
}
