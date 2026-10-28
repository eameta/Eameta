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
using System.Text;
using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Operational;
using Ea.Web.Expressive;
using Ea.Web.Expressive.Patterned;
using Ea.Web.UI;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(CheckOperationExpressionPattern))]
    sealed class CheckOperationExpressionPatternEdit : AbstractExpressionPatternEdit<CheckOperationExpressionPattern>
    {
        const string JS = @"(function(url, moduleSelect, operationSelect){
  var moduleSelect = $('#' + moduleSelect);
  var operationSelect = $('#' + operationSelect);
  moduleSelect.change(function(){
    Ea.api({
      'url': url + '?module=' + moduleSelect.val(),
      'apiSuccess': function(data){
        operationSelect.empty();
        operationSelect.selectpicker('destroy');
        $.each(data.Items, function(i, n){
          Ea.Select.add(operationSelect, n.Display, n.Value);
        });
        operationSelect.val(data.Items[0].Value);
        operationSelect.selectpicker();
      }
    });
  });
})";

        private HtmlSelect<Comb> moduleSelect;
        private HtmlSelect<Comb> operationSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            foreach(Module module in Service<IModuleService>().Modules)
            {
                if (Service<IOperationService>().GetOperationsByModule(module.Id).Count > 0)
                {
                    moduleSelect.AddOption(module.DisplayName.Get(RunningContext), module.Id, module.Group.DisplayName.Get(RunningContext));
                }
            }

            Comb currentOperationId = ((CheckOperationExpression)Expression).OperationId.As<CombExpression>().Value;
            if (Service<IOperationService>().TryGet(currentOperationId, out Operation currentOperation))
            {
                moduleSelect.InitialValue = currentOperation.Module.Id;
                foreach (Operation operation in Service<IOperationService>().GetOperationsByModule(moduleSelect.InitialValue))
                {
                    operationSelect.AddOption(operation.FullDisplayName.Get(RunningContext), operation.Id);
                }
                operationSelect.InitialValue = currentOperation.Id;
            }

            JavascriptBuilder js = new JavascriptBuilder().Append(JS).LeftBracket()
                .String(UrlBuilder.Create<GetOperations>(Kernel).ToAbsoluteUrl(RunningContext, Request))
                .CommaString(moduleSelect.ClientId).CommaString(operationSelect.ClientId)
                .RightBracketSemicolon();
            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override object[] FormCssNames
        {
            get { return new object[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateFormControls(ControlCollection container)
        {
            HtmlDiv formInline = new HtmlDiv();
            formInline.AddCss(LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G2).AppendTo(container);

            new HtmlLabel().SetContent("检查操作权限").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);

            moduleSelect = new HtmlSelect<Comb>().AppendTo<HtmlSelect<Comb>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            moduleSelect.PostBackValueEnable = false;
            moduleSelect.IsShowClientId = true;
            moduleSelect.LiveSearch = true;
            moduleSelect.SortEnable = false;

            operationSelect = new HtmlSelect<Comb>().AppendTo<HtmlSelect<Comb>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            operationSelect.PostBackValueEnable = false;
            operationSelect.IsShowClientId = true;
            operationSelect.LiveSearch = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            Comb operationId;
            if (operationSelect.TryGetPostBackValue(out operationId))
            {
                expression = new CheckOperationExpression(new CombExpression(operationId));
                return expression != null;
            }

            expression = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        [QueryString(PARAM_MODULE, typeof(Comb), true)]
        [GuidAttribute("2b847d03-1468-4dd4-b33a-b760fbdb4f14")] //037d842b6814d44db33ab760fbdb4f14

        internal sealed class GetOperations: AbstractApiHandler<ValueDisplayArrayApiReturn, ValueDisplayArray>
        {
            /// <summary>
            /// 
            /// </summary>
            public const string PARAM_MODULE = "module";

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            protected override ValueDisplayArray Process()
            {
                ValueDisplayArray array = new ValueDisplayArray();
                List<ValueDisplay> valueDisplays = new List<ValueDisplay>();
                foreach (Operation operation in Service<IOperationService>().GetOperationsByModule(QueryString.Get<Comb>(PARAM_MODULE)))
                {
                    valueDisplays.Add(new ValueDisplay(operation.Id.ToString(), operation.FullDisplayName.Get(RunningContext)));
                }
                array.Items = valueDisplays.ToArray();
                return array;
            }
        }
    }
}
