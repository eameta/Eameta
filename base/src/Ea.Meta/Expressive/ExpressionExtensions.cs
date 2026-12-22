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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式方法扩展
    /// </summary>
    public static class ExpressionExtensions
    {
        /// <summary>
        /// 获取表达式的友好文本（Html格式）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="displayOptions">显示选项，空引用时按默认选项处理（默认隐藏“空(默认)”数据源的名称）</param>
        /// <returns></returns>
        public static string GetDisplayHtml(this Expression expression, IRunningContext runningContext, ExpressionResource expressionResource, ExpressionDisplayOptions displayOptions = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            return new ExpressionPatternFlatter(runningContext.Kernel, expression).GetDisplayHtml(runningContext, expressionResource, displayOptions);
        }

        /// <summary>
        /// 获取表达式的友好文本（纯文本）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="displayOptions">显示选项，空引用时按默认选项处理（默认隐藏“空(默认)”数据源的名称）</param>
        /// <returns></returns>
        public static string GetDisplayPlain(this Expression expression, IRunningContext runningContext, ExpressionResource expressionResource, ExpressionDisplayOptions displayOptions = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            return new ExpressionPatternFlatter(runningContext.Kernel, expression).GetDisplayPlain(runningContext, expressionResource, displayOptions);
        }

        /// <summary>
        /// 获取表达式的友好文本（纯文本），直接值优先按目标字段翻译（如元枚举项的名称）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <param name="valueBfield">表达式结果所属的字段，用于翻译直接值；空引用时按普通表达式显示</param>
        /// <param name="displayOptions">显示选项，空引用时按默认选项处理（默认隐藏“空(默认)”数据源的名称）</param>
        /// <returns></returns>
        public static string GetDisplayPlain(this Expression expression, IRunningContext runningContext, ExpressionResource expressionResource, AbstractNativeBfield valueBfield, ExpressionDisplayOptions displayOptions = null)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            if (expression == null)
            {
                return null;
            }

            // 直接值按字段的友好文本显示（例如元枚举项的显示名），其余交给常规表达式显示
            if (valueBfield != null && expression is ValueExpression valueExpression)
            {
                string displayText = valueBfield.GetValueDisplayText(runningContext, valueExpression.ObjectValue);
                if (!string.IsNullOrEmpty(displayText))
                {
                    return displayText;
                }
            }
            return expression.GetDisplayPlain(runningContext, expressionResource, displayOptions);
        }
    }
}
