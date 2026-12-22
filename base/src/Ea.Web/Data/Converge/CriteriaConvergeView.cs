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
using System.Runtime.InteropServices;
using Ea.Data.Expressive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Converge
{
    /// <summary>
    /// 任意聚合表达式查看控件：显示表达式在所在列表页当前查询条件下的聚合结果。
    /// 表达式必须包含聚合函数（如 <c>sum(Amount) * 1.13</c>）。
    /// </summary>
    [ControlTag(ControlTag.Data)]
    [XmlSerializable]
    [GuidAttribute("c8f3d0b5-6e29-4a14-9d7c-3b0e2f5a8c71")]
    public sealed class CriteriaConvergeView : AbstractConvergeView
    {
        /// <summary>
        /// 聚合表达式
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Expression))]
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool CanConverge
        {
            get
            {
                return IsConvergingExpression(Expression);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string DesigningText
        {
            get
            {
                return Expression.IsNullOrEmpty(Expression) ? "聚合表达式" : Expression.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression CreateConvergingExpression()
        {
            return Expression;
        }

        /// <summary>
        /// 配置了表达式却不含聚合函数时明确提示，而不是交给标量查询返回第一行。
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (!Expression.IsNullOrEmpty(Expression) && !DataExpression.CheckAggregation(Expression))
            {
                writer.Write("聚合表达式必须包含聚合函数。");
                return;
            }

            base.Render(writer);
        }

        /// <summary>
        /// 表达式是否可作为页面聚合表达式：非空且包含聚合函数。
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        internal static bool IsConvergingExpression(Expression expression)
        {
            return !Expression.IsNullOrEmpty(expression) && DataExpression.CheckAggregation(expression);
        }
    }
}
