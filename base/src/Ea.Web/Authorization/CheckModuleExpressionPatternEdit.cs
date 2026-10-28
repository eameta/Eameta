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
using Ea.Expressive;
using Ea.Extensive;
using Ea.Authorization;
using Ea.Web.UI;
using Ea.Web.Expressive.Patterned;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(CheckModuleExpressionPattern))]
    sealed class CheckModuleExpressionPatternEdit : AbstractExpressionPatternEdit<CheckModuleExpressionPattern>
    {
        private HtmlSelect<Comb> moduleSelect;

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
            Comb moduleId = ((CheckModuleExpression)Expression).ModuleId.As<CombExpression>().Value;
            moduleSelect.InitialValue = moduleId;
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

            new HtmlLabel().SetContent("检查模块权限").AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls);

            moduleSelect = new HtmlSelect<Comb>().AppendTo<HtmlSelect<Comb>>(new HtmlDiv().AddCss(LayoutCssName.ColAuto).AppendTo(formInline.Controls).Controls);
            moduleSelect.PostBackValueEnable = false;
            moduleSelect.LiveSearch = true;
            moduleSelect.SortEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            Comb moduleId;
            if (moduleSelect.TryGetPostBackValue(out moduleId))
            {
                expression = new CheckModuleExpression(new CombExpression(moduleId));
                return expression != null;
            }

            expression = null;
            return false;
        }
    }
}
