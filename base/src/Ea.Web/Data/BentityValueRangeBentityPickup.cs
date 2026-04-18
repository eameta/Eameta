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

using Ea.Collections;
using Ea.Data;
using Ea.Json;
using Ea.ValueRanging;
using Ea.Web;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [JavacriptKeyPage]
    [QueryString(PARAM_GETTER, typeof(Type), true)]
    [QueryString(PARAM_ARG, typeof(string), false)]
    [QueryString(PARAM_INTID, typeof(bool), false)]
    [QueryString(PARAM_MODULE, typeof(Comb), false)]
    [QueryString(PARAM_VALUE, typeof(string), false)]
    [GuidAttribute("37816e03-5413-40ce-a0aa-a7a91f0def08")] //036e81371354ce40a0aaa7a91f0def08
    public sealed class BentityValueRangeBentityPickup: AbstractValueDisplayPopup
    {
        BooleanCheckBox includeIntIdCheckBox;
        HtmlDiv includeIntIdWrap;

        BooleanCheckBox includeSystemCheckBox;
        HtmlDiv includeSystemWrap;

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_GETTER = "getter";
        /// <summary>
        /// 参数
        /// </summary>
        public const string PARAM_ARG = "arg";
        /// <summary>
        /// 默认包含字典
        /// </summary>
        public const string PARAM_INTID = "intid";
        /// <summary>
        /// 用于参考的模块
        /// </summary>
        public const string PARAM_MODULE = "module";
        /// <summary>
        /// 当前值
        /// </summary>
        public const string PARAM_VALUE = "value";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            IBentityValueRangeBentityGetter getter = Kernel.CreateInstance<IBentityValueRangeBentityGetter>(QueryString.Get<Type>(PARAM_GETTER));
            current.Set(getter);
            string arg = QueryString.Get<string>(PARAM_ARG, null);

            EnsureChildControls();

            includeIntIdCheckBox.InitialChecked = QueryString.Get<bool>(PARAM_INTID, false);
            bool includeIntId = includeIntIdCheckBox.IsChecked();
            bool includeSystem = includeSystemCheckBox.IsChecked();
            ListKey<Module, List<Bentity>> modules = new ListKey<Module, List<Bentity>>();
            foreach(Bentity bentity in getter.Get(RunningContext, null))
            {
                if (getter.IntIdOptional && !includeIntId && bentity.Entity.HasIntIdField)
                {
                    // 不包含字典表
                    continue;
                }

                if (!includeSystem && Service<IBentitySpecService>().Contains(bentity.EntityName))
                {
                    // 不包含系统表
                    continue;
                }

                CUtil.EnsureGet<Module, List<Bentity>>(modules, bentity.Module).Add(bentity);
            }
            modules.Sort(Module.CreateComparison());
            List<KeyValuePair<Module, List<Bentity>>> sorted = new List<KeyValuePair<Module, List<Bentity>>>(modules.GetKeyValues());

            Comb moduleId;
            if(QueryString.TryGet(PARAM_MODULE, out moduleId))
            {
                // 特殊增加当前模块
                int currentIndex = sorted.FindIndex(delegate (KeyValuePair<Module, List<Bentity>> kv) { return kv.Key.Id == moduleId; });
                if(currentIndex >= 0)
                {
                    CUtil.Move(sorted, currentIndex, 1, 0);
                }
            }
            // 首要模块
            current.Set(PARAM_MODULE, moduleId);

            current.SetMulti(sorted);
            current.Set(PARAM_VALUE, QueryString.Get(PARAM_VALUE, string.Empty));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<KeyValuePair<Module, List<Bentity>>>();
            current.Add<Comb>(PARAM_MODULE);
            current.Add<string>(PARAM_VALUE);
            current.Add<IBentityValueRangeBentityGetter>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IBentityValueRangeBentityGetter getter = DataContext.Get<IBentityValueRangeBentityGetter>();
            if (getter.IntIdOptional)
            {
                includeIntIdWrap.Visible = true;
            }
            else
            {
                includeIntIdWrap.Visible = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default);

            (includeIntIdWrap = (includeIntIdCheckBox = new BooleanCheckBox()).WrapLabel("包括字典表", true, false))
                .AppendTo(head.Right);
            includeIntIdCheckBox.IsPostBackOnClick = true;
            includeIntIdWrap.AddCss(DisplayCssName.DInlineBlock);

            (includeSystemWrap = (includeSystemCheckBox = new BooleanCheckBox()).WrapLabel("包括系统表", true, false))
                .AppendTo(head.Right);
            includeSystemCheckBox.IsPostBackOnClick = true;
            includeSystemWrap.AddCss(DisplayCssName.DInlineBlock);

            // 本页筛选
            FieldsetListClientFilterInput.CreateInline().AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            Repeater repeater = new Repeater();
            repeater.ItemGroupCreate += ItemGroupCreate;
            body.Controls.Add(repeater);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        private void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            new ModulePanel().AppendTo(new RepeaterItem(groupIndex).AppendTo(container).Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ModulePanel: Control
        {
            private HtmlFieldset fieldset;

            public ModulePanel(): base(DataResourceCreatingType.InheritClearMulti)
            {
                Controls.Add(fieldset = new HtmlFieldset().AddCss(FieldsetCssName.Normal, SpacingCssName.MT0, SpacingCssName.MB3).As<HtmlFieldset>());
                fieldset.AddTitle(HtmlText.DisplayName<Module>(UsualProperty.DISPLAY_NAME));
                fieldset.Body.Add(new SelectPanel());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="parent"></param>
            /// <param name="current"></param>
            protected override void DataContextInitialize(DataContext parent, DataContext current)
            {
                base.DataContextInitialize(parent, current);
                KeyValuePair<Module, List<Bentity>> module = current.Get<KeyValuePair<Module, List<Bentity>>>();
                module.Value.Sort(PrimaryMetaModel.CreateComparison<Bentity>(RunningContext));
                current.Set(module.Key);
                current.SetMulti(module.Value);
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
            protected internal override void PreRender()
            {
                base.PreRender();

                if (DataContext.Get<Comb>(PARAM_MODULE) == DataContext.Get<Module>().Id)
                {
                    // 首要模块
                    fieldset.AddCss(BorderCssName.Rounded, BgCssName.BgPrimarySubtle);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class SelectPanel: Control
        {
            public SelectPanel()
            {
                HtmlUl ul = new HtmlUl(true);
                ul.AddCss(TypographyCssName.ListInline, TypographyCssName.ListEndWithComma);
                ul.ItemGroupCreate += Ul_ItemGroupCreate;
                Controls.Add(ul);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="container"></param>
            /// <param name="groupIndex"></param>
            private void Ul_ItemGroupCreate(ControlCollection container, int groupIndex)
            {
                HtmlLi li = new HtmlLi(groupIndex);
                li.AddCss(TypographyCssName.ListInlineItem);

                new SelectA().AppendTo(li.Controls);

                li.AppendTo(container);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class SelectA: AbstractHtmlA
        {
            /// <summary>
            /// 
            /// </summary>
            public SelectA()
            {
                SetEnableHistory(false);
                AddDataBinding(delegate (DataContext dataContext, Control control)
                {
                    Bentity bentity = dataContext.Get<Bentity>();
                    string callback = dataContext.Get<string>(PARAM_CALLBACK);
                    SetContent(bentity.GetDesigningDisplayName(control.RunningContext));

                    ValueDisplay valueDisplay = new ValueDisplay(bentity.EntityName, bentity.GetDesigningDisplayName(control.RunningContext));

                    if (dataContext.Get<string>(PARAM_VALUE) == bentity.EntityName)
                    {
                        AddCss(BorderCssName.Rounded, SpacingCssName.PX1, BgCssName.BgWarning);
                    }

                    Href = JsUtil.BuildHrefJs(new JavascriptBuilder()
                        .GetOpener().ArrayGet(callback).LeftBracket().Append(JsonUtil.Serialize(control.Kernel, true, valueDisplay)).RightBracketSemicolon()
                        .CloseModal()
                        .ToString());
                });
            }
        }
    }
}
