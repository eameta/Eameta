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
using Ea.Dxl;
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
    sealed class DxlSampleEqlsPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public DxlSampleEqlsPanel(): base(DataResourceCreatingType.Inherit)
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

            ListKey<ModuleGroup, ListKey<Module, List<DxlSample>>> moduleGroups = new ListKey<ModuleGroup, ListKey<Module, List<DxlSample>>>();
            foreach(DxlSample sample in Service<IDxlSampleService>().All)
            {
                if (!(sample is DxlSampleEqls))
                {
                    continue;
                }
                CUtil.EnsureGet<ModuleGroup, Module, List<DxlSample>>(moduleGroups, sample.Operation.Module.Group, sample.Operation.Module).Add(sample);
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
            current.AddMulti<KeyValuePair<ModuleGroup, ListKey<Module, List<DxlSample>>>>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            ButtonsBar head = ButtonsBar.CreateTop();
            Controls.Add(head);

            HtmlA.Create<DxlSampleEqlsAddWizard>(RunningContext)
                .SetModalSize(ModalSize.ExtraLarge)
                .SetContent("新建查询范例")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary, BtnCssName.BtnInline)
                .AppendTo(head.Right);

            RepeatableTabControl repeater = new RepeatableTabControl();
            repeater.ItemGroupCreate += delegate (ControlCollection controls, int index)
                {
                    controls.Add(new ModuleGroupPanel(index));
                };
            Controls.Add(repeater);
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
                KeyValuePair<ModuleGroup, ListKey<Module, List<DxlSample>>> moduleGroupItem = current.Get<KeyValuePair<ModuleGroup, ListKey<Module, List<DxlSample>>>>();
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
                current.Add<ModuleGroup>().AddMulti<KeyValuePair<Module, List<DxlSample>>>();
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
                repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
                Content.Add(repeater);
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

                KeyValuePair<Module, List<DxlSample>> moduleItem = current.Get<KeyValuePair<Module, List<DxlSample>>>();
                current.Set(moduleItem.Key);

                //moduleItem.Value.Sort(BentityOperation.CreateComparison(RunningContext));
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
                current.Add<Module>().AddMulti<DxlSample>();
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
                hyperlink.SetTarget(AnchorTarget.Modal).SetModalSize(ModalSize.Full);
                hyperlink.AddDataBinding<DxlSample>(delegate (AbstractHtmlA a, DxlSample sample)
                    {
                        a.SetResponder<DxlSampleEqlsConfig>().AddParameter(DxlSampleEqlsConfig.PARAM_SAMPLE, sample.Id);
                        a.Content = sample.DisplayName.Get(a.RunningContext)?? sample.Id.ToString();
                        a.ModalReturnAction = ModalReturnAction.RefreshOpener;
                    });

                container.Add(new HtmlLi(index).AddCss(TypographyCssName.ListInlineItem).Append(hyperlink));
            }
        }

        #endregion
    }
}
