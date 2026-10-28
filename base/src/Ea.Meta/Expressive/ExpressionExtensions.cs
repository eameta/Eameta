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
        /// <returns></returns>
        public static string GetDisplayHtml(this Expression expression, IRunningContext runningContext, ExpressionResource expressionResource)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            return new ExpressionPatternFlatter(runningContext.Kernel, expression).GetDisplayHtml(runningContext, expressionResource);
        }

        /// <summary>
        /// 获取表达式的友好文本（纯文本）
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        public static string GetDisplayPlain(this Expression expression, IRunningContext runningContext, ExpressionResource expressionResource)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(expressionResource), expressionResource);
            return new ExpressionPatternFlatter(runningContext.Kernel, expression).GetDisplayPlain(runningContext, expressionResource);
        }
    }
}
