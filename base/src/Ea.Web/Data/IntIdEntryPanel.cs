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

using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Xml;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 字典设置入口面板
    /// </summary>
    [ControlTag(ControlTag.Other)]
    [XmlSerializable]
    [GuidAttribute("77b98603-da34-4fec-85a7-dce9ea1adb15")] //0386b97734daec4f85a7dce9ea1adb15
    public sealed class IntIdEntryPanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public IntIdEntryPanel(): base(DataResourceCreatingType.InheritClearMulti)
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

            List<(ModuleGroup, List<(Module, List<Bentity>)>)> groups = new();
            Dictionary<Comb, (ModuleGroup, List<(Module, List<Bentity>)>)> groupsMap = new();

            foreach (Bentity bentity in Service<IBentityService>().GetModels(RunningContext))
            {
                if (bentity.Type != BentityType.IntId || bentity.IsConstant)
                {
                    continue;
                }

                (ModuleGroup, List<(Module, List<Bentity>)>) group;
                if (!groupsMap.TryGetValue(bentity.Module.Group.Id, out group))
                {
                    group = (bentity.Module.Group, new List<(Module, List<Bentity>)>());
                    groups.Add(group);
                    groupsMap.Add(group.Item1.Id, group);
                }

                var moduleBentities = group.Item2.Find( mbs => mbs.Item1 == bentity.Module);
                if (moduleBentities == default)
                {
                    moduleBentities = (bentity.Module, new List<Bentity>());
                    group.Item2.Add(moduleBentities);
                }
                moduleBentities.Item2.Add(bentity);
            }

            groups.Sort((g1, g2) => ModuleGroup.Compare(g1.Item1, g2.Item1));
            foreach(var group in groups)
            {
                group.Item2.Sort((m1, m2) => Module.Compare(m1.Item1, m2.Item1));
                foreach(var module in group.Item2)
                {
                    module.Item2.Sort(PrimaryMetaModel.CreateComparison<Bentity>(RunningContext));
                }
            }

            current.SetMulti(groups);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<(ModuleGroup, List<(Module, List<Bentity>)>)>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            RepeatableTabControl tabControl = new();
            tabControl.ItemGroupCreate += TabControl_ItemGroupCreate;
            Controls.Add(tabControl);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        private void TabControl_ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeatableTabPage tabPage = new(groupIndex);
            container.Add(tabPage);

            tabPage.AddHead(new HtmlText().AddDataBinding<(ModuleGroup, List<(Module, List<Bentity>)>)>((control, value) =>
            {
                control.As<HtmlText>().Value = value.Item1.DisplayName.Get(control.RunningContext);
            }));
            tabPage.AddContent(new TabContent());
        }

        #region 内嵌类 - 模块组标签内容

        /// <summary>
        /// 
        /// </summary>
        private sealed class TabContent : Control, INamingContainer
        {
            /// <summary>
            /// 
            /// </summary>
            public TabContent(): base(DataResourceCreatingType.InheritClearMulti)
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
                var groupModules = current.Get<(ModuleGroup, List<(Module, List<Bentity>)>)>();
                current.SetMulti(groupModules.Item2);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataResourceInitialize(DataResource parent, DataResource current)
            {
                base.DataResourceInitialize(parent, current);
                current.AddMulti<(Module, List<Bentity>)>();
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void CreateChildControls()
            {
                Repeater repeater = new();
                repeater.ItemGroupCreate += Repeater_ItemGroupCreate;
                repeater.AppendTo(Controls);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="container"></param>
            /// <param name="groupIndex"></param>
            private void Repeater_ItemGroupCreate(ControlCollection container, int groupIndex)
            {
                RepeaterItem repeaterItem = new(groupIndex);
                repeaterItem.Controls.Add(new ModuleFieldset());
                container.Add(repeaterItem);
            }
        }

        #endregion

        #region 内嵌类 - 模块

        /// <summary>
        /// 
        /// </summary>
        private sealed class ModuleFieldset: Control, INamingContainer
        {
            /// <summary>
            /// 
            /// </summary>
            public ModuleFieldset(): base(DataResourceCreatingType.InheritClearMulti)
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
                var moduleBentities = current.Get<(Module, List<Bentity>)>();
                current.Set(moduleBentities.Item1);
                current.SetMulti(moduleBentities.Item2);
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
                HtmlUl ul = new(true);
                ul.ItemGroupCreate += Ul_ItemGroupCreate;
                ul.AddCss(TypographyCssName.ListInline, TypographyCssName.ListEndWithComma);

                new HtmlFieldset()
                    .AddTitle(HtmlText.DisplayName<Module>(null))
                    .AddBody(ul)
                    .AddCss(FieldsetCssName.Normal)
                    .AppendTo(Controls);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="container"></param>
            /// <param name="groupIndex"></param>
            private void Ul_ItemGroupCreate(ControlCollection container, int groupIndex)
            {
                HtmlLi li = new(groupIndex);
                container.Add(li);
                li.AddCss(TypographyCssName.ListInlineItem);

                new HtmlA()
                    .AddDataBinding<Bentity>((a, bentity) =>
                    {
                        if (a.Service<IBentityAppearanceService>().TryGet(bentity.EntityName, out BentityAppearance ba))
                        {
                            a.SetResponderKey(ba.ListResponderKey);
                        }
                        else
                        {
                            a.SetVisible(false);
                        }
                    })
                    .Append(HtmlText.EvalDesigningDisplayName<Bentity>(null))
                    .AppendTo(li.Controls);
            }
        }

        #endregion
    }
}
