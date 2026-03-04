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
