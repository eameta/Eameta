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
using Ea.Authorization;
using Ea.Web.Expressive;
using Ea.Web.Expressive.Patterned;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(CheckPurviewPointExpressionPattern))]
    sealed class CheckPurviewPointExpressionPatternEdit : AbstractExpressionPatternEdit<CheckPurviewPointExpressionPattern>
    {
        const string JS = @"(function(url, moduleSelect, purviewPointSelect){
  var moduleSelect = $('#' + moduleSelect);
  var purviewPointSelect = $('#' + purviewPointSelect);
  moduleSelect.change(function(){
    Ea.api({
        'url': url + '?module=' + moduleSelect.val(),
        'apiSuccess': function(data){
            purviewPointSelect.empty();
            $.each(data.Items, function(i, n){
                Ea.Select.add(purviewPointSelect, n.Display, n.Value);
            });
        }
    });
  });
})";

        private HtmlSelect<Comb> moduleSelect;
        private HtmlSelect<Comb> purviewPointSelect;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            foreach(Module module in Service<IModuleService>().Modules)
            {
                moduleSelect.AddOption(module.DisplayName.Get(RunningContext), module.Id, module.Group.DisplayName.Get(RunningContext));
            }

            Comb currentPurviewPointId = ((CheckPurviewPointExpression)Expression).PurviewPointId.As<CombExpression>().Value;
            Module currentModule;
            PurviewPoint currentPurviewPoint;
            if (Service<IPurviewPointService>().TryGet(currentPurviewPointId, out currentPurviewPoint))
            {
                currentModule = currentPurviewPoint.Module;
            }
            else
            {
                if (!Service<IModuleService>().TryGet(currentPurviewPointId, out currentModule))
                {
                    currentModule = Module.Unknow;
                }
            }

            moduleSelect.InitialValue = currentModule.Id;
            if (!currentModule.IsUnknow)
            {
                TreeDepthFirstEnumerator<PurviewPoint> enumerator = new(Service<IPurviewPointService>().GetTreeByModule(currentModule.Id));
                while (enumerator.MoveNext())
                {
                    PurviewPoint current = (PurviewPoint)enumerator.Current;
                    if (current.Id.IsEmpty)
                    {
                        purviewPointSelect.AddOption(currentModule.DisplayName.Get(RunningContext), currentModule.Id);
                    }
                    else
                    {
                        purviewPointSelect.AddOption(current.GetDesigningDisplayName(RunningContext), current.Id);
                    }
                }
                purviewPointSelect.InitialValue = currentPurviewPointId;
            }
            else
            {
                purviewPointSelect.AddOption($"{currentPurviewPointId}", currentPurviewPointId);
                purviewPointSelect.InitialValue = currentPurviewPointId;
            }

            JavascriptBuilder js = new JavascriptBuilder().Append(JS).LeftBracket()
                .String(UrlBuilder.Create<GetPurviewPoints>(Kernel).ToAbsoluteUrl(RunningContext, Request))
                .CommaString(moduleSelect.ClientId)
                .CommaString(purviewPointSelect.ClientId)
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

            new HtmlLabel().SetContent("检查权限点权限").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);

            moduleSelect = new HtmlSelect<Comb>().AppendTo<HtmlSelect<Comb>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            moduleSelect.PostBackValueEnable = false;
            moduleSelect.IsShowClientId = true;
            moduleSelect.LiveSearch = true;
            moduleSelect.SortEnable = false;

            purviewPointSelect = new HtmlSelect<Comb>().AppendTo<HtmlSelect<Comb>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            purviewPointSelect.PostBackValueEnable = false;
            purviewPointSelect.IsShowClientId = true;
            purviewPointSelect.EnhancePluginEnable = false;
            purviewPointSelect.SortEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            Comb purviewPointId;
            if (purviewPointSelect.TryGetPostBackValue(out purviewPointId))
            {
                expression = new CheckPurviewPointExpression(new CombExpression(purviewPointId));
                return expression != null;
            }

            expression = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        [QueryString(PARAM_MODULE, typeof(Comb), true)]
        [GuidAttribute("ac7d9203-094b-42a6-92f0-41abb45da605")] //03927dac4b09a64292f041abb45da605

        internal sealed class GetPurviewPoints: AbstractApiHandler<ValueDisplayArrayApiReturn, ValueDisplayArray>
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
                TreeDepthFirstEnumerator<PurviewPoint> enumerator = new(Service<IPurviewPointService>().GetTreeByModule(QueryString.Get<Comb>(PARAM_MODULE)));
                while (enumerator.MoveNext())
                {
                    PurviewPoint current = (PurviewPoint)enumerator.Current;
                    if (current.Id.IsEmpty)
                    {
                        valueDisplays.Add(new ValueDisplay(current.Module.Id.ToString(), current.Module.DisplayName.Get(RunningContext)));
                    }
                    else
                    {
                        valueDisplays.Add(new ValueDisplay(current.Id.ToString(), current.GetDesigningDisplayName(RunningContext)));
                    }
                }
                array.Items = valueDisplays.ToArray();
                array.Total = array.Count = array.Items.Length;
                return array;
            }
        }
    }
}
