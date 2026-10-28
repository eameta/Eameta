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
using Ea.Web.Authorization;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("d2d77403-e240-4b9a-b9e6-59d3d25d18ee")] //0374d7d240e29a4bb9e659d3d25d18ee
    [PageTypeAttribute(PageType.Mdi, FormType.None)]
    sealed class EdataMaintenance : AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            ListKey<ModuleGroup, ListKey<Module, List<Bentity>>> moduleGroups = new ListKey<ModuleGroup, ListKey<Module, List<Bentity>>>();
            foreach(Bentity bentity in Service<IBentityService>().GetModels(RunningContext))
            {
                CUtil.EnsureGet<ModuleGroup, Module, List<Bentity>>(moduleGroups, bentity.Module.Group, bentity.Module).Add(bentity);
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
            current.AddMulti<KeyValuePair<ModuleGroup, ListKey<Module, List<Bentity>>>>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            FieldsetListClientFilterInput.CreateInline().AppendTo(head.Right);

            HtmlA.Create<EntityIndexDesk>(RunningContext, "索引维护")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSecondary)
                .AppendTo(head.Right);

            HtmlA.Create<DatabaseDiff>(RunningContext, "数据库差异检测")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSecondary)
                .AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            HtmlDiv warningPanel = new HtmlDiv();
            body.Controls.Add(warningPanel);
            warningPanel.AddCss(AlertCssName.Alert, AlertCssName.AlertWarning);
            warningPanel.SetContent("【数据维护】提供了对数据表的直接操作，这既提供了便捷，也可能被误用而导致数据损坏，所以请务必小心使用！");
            warningPanel.ContentAsHtml = true;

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
                KeyValuePair<ModuleGroup, ListKey<Module, List<Bentity>>> moduleGroupItem = current.Get<KeyValuePair<ModuleGroup, ListKey<Module, List<Bentity>>>>();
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
                current.Add<ModuleGroup>().AddMulti<KeyValuePair<Module, List<Bentity>>>();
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

                KeyValuePair<Module, List<Bentity>> moduleItem = current.Get<KeyValuePair<Module, List<Bentity>>>();
                current.Set(moduleItem.Key);

                moduleItem.Value.Sort(PrimaryMetaModel.CreateComparison<Bentity>(RunningContext));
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
                current.Add<Module>().AddMulti<Bentity>();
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
                hyperlink.AddDataBinding<Bentity>(delegate (AbstractHtmlA a, Bentity bentity)
                    {
                        a.SetResponder<EdataList>().AddParameter(EdataList.PARAM_ENTITY, bentity.EntityName);
                        a.Content = bentity.GetDesigningDisplayName(a.RunningContext);
                    });

                HtmlSpan recordCountView = new HtmlSpan();
                recordCountView.AddDataBinding<Bentity>(delegate (Control control, Bentity bentity)
                    {
                        try
                        {
                            int count = control.RunningContext.Actuator<IDao>().RoughCount(bentity.EntityName);
                            if (count == 0)
                            {
                                control.Visible = false;
                            }
                            else
                            {
                                recordCountView.SetContent(string.Format("({0})", count)).SetSpaceAhead(true);
                            }
                        }
                        catch(Exception ex)
                        {
                            recordCountView.SetContent("!").SetSpaceAhead(true).AddCss(ColorCssName.TextDanger)
                                .AddAttribute(HtmlAttribute.Title, EaException.Brief(ex));
                        }
                    });

                container.Add(new HtmlLi(index).AddCss(TypographyCssName.ListInlineItem).Append(hyperlink, recordCountView));
            }
        }

        #endregion
    }
}
