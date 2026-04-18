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
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    sealed class Int32ExpressionShortcutSelect : AbstractExpressionShortcutSelect
    {
        private AbstractHtmlElementControl valueContainer;
        private HtmlInputInt32 valueInput;

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateOthers()
        {
            base.CreateOthers();

            Controls.Add(valueContainer = Create<HtmlDiv>(valueInput = new HtmlInputInt32()).AddCss(LayoutCssName.ColAuto));
            valueInput.IsShowClientId = true;
            valueContainer.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (InitialValue is Int32Expression int32)
            {
                valueInput.InitialValue = int32.Value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetAdvancedOptionValue()
        {
            if (InitialValue is Int32Expression)
            {
                return "##";
            }
            return base.GetAdvancedOptionValue();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="map"></param>
        protected override void AddAdvancedOptionElement(IList<(ControlDataItem<string>, string)> map)
        {
            base.AddAdvancedOptionElement(map);
            map.Add((new ControlDataItem<string>("指定值", "##", "高级"), valueContainer.ClientId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionString"></param>
        /// <returns></returns>
        protected override string GetPostBackValue(string expressionString)
        {
            if (expressionString == "##")
            {
                return new Int32Expression(valueInput.GetPostBackValue()).ToString();
            }
            return base.GetPostBackValue(expressionString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddVariable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!(field.DataType is Int32Type))
            {
                return;
            }

            VariableExpression variableExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="field"></param>
        protected override void AddQueriable(ICollection<UsualExpression> expressions, string sourcePrefix, string joinPrefix, EntityField field)
        {
            if (!(field.DataType is Int32Type))
            {
                return;
            }

            VariableExpression variableExpression = new VariableName(sourcePrefix, joinPrefix, field.Name).CreateVariable();
            expressions.Add(new UsualExpression(VariableExpressionDisplayTextUtil.Get(RunningContext, EditExpressionResource, variableExpression), variableExpression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        protected override bool IsMatch(IParameter parameter)
        {
            return parameter.GetDataType(RunningContext) is Int32Type;
        }
    }
}
