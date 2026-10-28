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
using Ea.Operational;
using Ea.Web;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_FILTER, typeof(OperationFilter), false)]
    [QueryString(PARAM_MODULE, typeof(Comb), false)]
    [QueryString(PARAM_VALUE, typeof(Comb), false)]
    public abstract class AbstractOperationDisplayValuePopup : AbstractValueDisplayPopup
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_FILTER = "filter";
        /// <summary>
        /// 用于参考的模块
        /// </summary>
        public const string PARAM_MODULE = "module";
        /// <summary>
        /// 用于参考的模块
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

            OperationFilter filter = QueryString.Get<OperationFilter>(PARAM_FILTER, null);

            ListKey<Module, List<Operation>> modules = new ListKey<Module, List<Operation>>();
            foreach (Operation operation in Service<IOperationService>().Operations)
            {
                if (filter == null || filter.IsMatch(RunningContext, operation))
                {
                    CUtil.EnsureGet<Module, List<Operation>>(modules, operation.Module).Add(operation);
                }
            }

            modules.Sort(Module.CreateComparison());
            List<KeyValuePair<Module, List<Operation>>> sorted = new List<KeyValuePair<Module, List<Operation>>>(modules.GetKeyValues());

            Comb moduleId;
            if (QueryString.TryGet(PARAM_MODULE, out moduleId))
            {
                // 特殊增加当前模块
                int currentIndex = sorted.FindIndex(delegate (KeyValuePair<Module, List<Operation>> kv) { return kv.Key.Id == moduleId; });
                if (currentIndex >= 0)
                {
                    // 移动到首位
                    CUtil.Move(sorted, currentIndex, 1, 0);
                }
            }
            // 首要模块
            current.Set(PARAM_MODULE, moduleId);

            current.SetMulti(sorted);

            current.Set(PARAM_VALUE, QueryString.Get<Comb>(PARAM_VALUE, Comb.Empty));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<KeyValuePair<Module, List<Operation>>>();
            current.Add<Comb>(PARAM_MODULE);
            current.Add<Comb>(PARAM_VALUE);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default);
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
                Controls.Add(fieldset = new HtmlFieldset().AddCss(FieldsetCssName.Normal).As<HtmlFieldset>());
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
                KeyValuePair<Module, List<Operation>> module = current.Get<KeyValuePair<Module, List<Operation>>>();
                module.Value.Sort(Operation.CreateComparison(RunningContext));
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
                current.Add<Module>().AddMulti<Operation>();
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
                    fieldset.AddCss(BorderCssName.Border, BorderCssName.Rounded, BgCssName.BgLight);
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
            public SelectA()
            {
                SetEnableHistory(false);
                AddDataBinding(delegate (DataContext dataContext, Control control)
                {
                    Operation operation = dataContext.Get<Operation>();
                    string callback = dataContext.Get<string>(PARAM_CALLBACK);
                    SetContent(operation.FullDisplayName.Get(control.RunningContext));

                    ValueDisplay valueDisplay = new ValueDisplay(Plain.Serialize(operation.Id), operation.FullDisplayName.Get(control.RunningContext));

                    if (dataContext.Get<Comb>(PARAM_VALUE) == operation.Id)
                    {
                        AddCss(BorderCssName.Rounded, SpacingCssName.PX1, BgCssName.BgWarning);
                    }

                    Href = JsUtil.BuildHrefJs(new JavascriptBuilder()
                        .GetOpener().ArrayGet(callback).LeftBracket().Append(JsonUtil.Serialize(control.Kernel, true, valueDisplay))
                        .RightBracketSemicolon()
                        .CloseModal()
                        .ToString());
                });
            }
        }
    }
}
