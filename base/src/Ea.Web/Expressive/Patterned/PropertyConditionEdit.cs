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
using System.Text;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Web.Iconic;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyConditionEdit<TData> : AbstractConditionEdit, IDataControl
    {
        private readonly HtmlDiv displayInput;
        private readonly HtmlInputString displayInput2;
        private readonly HtmlClientButton button;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyConditionEdit(string propertyName)
        {
            PropertyName = propertyName;

            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(displayInput = new HtmlDiv());
            displayInput.AddCss(FormCssName.FormControl, ExpressionViewCssName.Normal);
            displayInput.IsShowClientId = true;
            group.Controls.Add(displayInput2 = new HtmlInputString(HtmlInputType.Hidden) { IsShowClientId = true});

            group.Controls.Add(button = new HtmlClientButton());
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl);
            button.Controls.Add(new HtmlIcon() { IconKey = new EnumIconKey(Icons.Menu) });
            button.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlDiv DisplayInput
        {
            get { return displayInput; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyConditionEdit<TData> SetDataName(string value)
        {
            DataName = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            TData target = DataContext.Get<TData>(DataName);

            InitialValue = Eval.Do<Expression>(Kernel, target, PropertyName);
            if (InitialValue != null)
            {
                try
                {
                    displayInput2.InitialValue = InitialValue.GetDisplayHtml(RunningContext, EditExpressionResource);
                    displayInput.SetHtmlContent(displayInput2.InitialValue);
                }
                catch(Exception ex)
                {
                    displayInput.SetContent(EaException.Brief(ex));
                    InitialValue = null;
                }
            }

            if (IsPostBack)
            {
                if (displayInput2.TryGetPostBackValue(out string value))
                {
                    displayInput.SetHtmlContent(value);
                }
            }

            base.PreRender();

            ConditionEditOptions options = DataContext.Get<ConditionEditOptions>();
            button.AddAttribute(HtmlAttribute.Onclick, string.Concat(options.HandlerName, ".edit()"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonObject BuildOptions()
        {
            JsonObject options = base.BuildOptions();
            options.Add("onval", new JsonValue(new JavascriptBuilder("function(value, displayPlain, displayHtml){")
                                                              .JQuery(displayInput).Append(".html(displayHtml);")
                                                              .JQuery(displayInput2).Append(".val(displayHtml);")
                                                              .Append("}").ToString(), true));
            return options;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Expression expression;
            if (!TryGetPostBackValue(out expression))
            {
                return;
            }

            TData target = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, target, PropertyName, expression);
        }
    }
}
