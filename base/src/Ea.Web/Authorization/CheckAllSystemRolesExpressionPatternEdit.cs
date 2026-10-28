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
using Ea.Authorization;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.Expressive;
using Ea.Web.Expressive.Patterned;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(CheckAllSystemRolesExpressionPattern))]
    sealed class CheckAllSystemRolesExpressionPatternEdit : AbstractExpressionPatternEdit<CheckAllSystemRolesExpressionPattern>
    {
        private CheckSystemRolesEdit checkBoxListEdit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureChildControls();

            string systemRoles = ((CheckAllSystemRolesExpression)Expression).SystemRoles.As<StringExpression>().Value;
            checkBoxListEdit.InitialValue = Plain.DeserializeStringArray(systemRoles);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected override void CreateFormControls(ControlCollection container)
        {
            new HtmlLabel()
                .SetContent("拥有全部角色")
                .AddCss(FormCssName.FormCheckLabel, LayoutCssName.ColAuto)
                .AppendTo(container);

            container.Add(Create<HtmlDiv>(checkBoxListEdit = new CheckSystemRolesEdit() { Inline = true }).AddCss(LayoutCssName.ColAuto));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool TryGetPostBackValue(out Expression expression)
        {
            string[] systemRoles = checkBoxListEdit.GetPostBackValue();
            expression = new CheckAllSystemRolesExpression(new StringExpression(Kernel.Plain.Serialize(systemRoles) ?? String.Empty));
            return true;
        }
    }
}
