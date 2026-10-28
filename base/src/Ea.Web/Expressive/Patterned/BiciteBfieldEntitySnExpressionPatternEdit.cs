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
using Ea.Web.Data;
using Ea.Web.Expressive;
using Ea.Web.UI;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Patterned;
using Ea.Data;

namespace Ea.Web.Expressive.Patterned;

/// <summary>
/// 
/// </summary>
[Product(typeof(BiciteBfieldEntitySnExpressionPattern))]
sealed class BiciteBfieldEntitySnExpressionPatternEdit : AbstractExpressionPatternEdit<BiciteBfieldEntitySnExpressionPattern>
{
    private Literal leftExpressionView;
    private HtmlInputString leftExpressionInput;
    private HtmlSelect<Expression> rightExpressionSelect;

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();
        EnsureChildControls();

        EqExpression eqExpression = (EqExpression)Expression;
        Expression left = eqExpression.Left;
        Expression right = eqExpression.Right;

        // 左变量表达式
        leftExpressionInput.InitialValue = left.ToString();
        leftExpressionView.Value = VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, left);

        EntityField field = EntityVariable.GetField(Service<IEntityService>().Configurator, EditExpressionResource, left.As<VariableExpression>().VariableName);
        EntityBicite bicite;
        field.Parent.Bicites.TryFindByField(field.Name, out bicite);

        // 右表达式
        rightExpressionSelect.AddOption(GetString(UsualText.NotTakenBrackets), ValueExpression.Create(0));
        if (bicite != null)
        {
            foreach(EntityBiciteItem biciteItem in bicite.Items)
            {
                Bentity targetBentity = Service<IBentityService>().Get(biciteItem.TargetEntityName);
                rightExpressionSelect.AddOption(targetBentity.GetDesigningDisplayName(RunningContext), ValueExpression.Create(biciteItem.TargetEntity.Sn));
            }
        }
        rightExpressionSelect.InitialValue = right;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="container"></param>
    protected override void CreateFormControls(ControlCollection container)
    {
        container.Add(Create<HtmlLabel>(leftExpressionView = new Literal()).AddCss(LayoutCssName.ColAuto));
        container.Add(leftExpressionInput = new HtmlInputString(HtmlInputType.Hidden));
        leftExpressionInput.PostBackValueEnable = false;

        container.Add(Create<HtmlDiv>().SetContent("=").AddCss(LayoutCssName.ColAuto));

        container.Add(rightExpressionSelect = new());
        rightExpressionSelect.EnhancePluginEnable = false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="expression"></param>
    /// <returns></returns>
    protected override bool TryGetPostBackValue(out Expression expression)
    {
        string leftString;
        if (!leftExpressionInput.TryGetPostBackValue(out leftString))
        {
            expression = null;
            return false;
        }

        Expression left = Kernel.Plain.Deserialize<Expression>(leftString);
        Expression right = rightExpressionSelect.GetPostBackValue();

        if (right == null)
        {
            expression = null;
            return false;
        }

        expression = new EqExpression(left, right);
        return true;
    }
}
