using Ea.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式模式，用于提供友好的表达式编辑功能
    /// </summary>
    public interface IExpressionPattern
    {
        /// <summary>
        /// 支持的表达式类型集合（用于快速排除不匹配模式，提高匹配效率）
        /// </summary>
        IEnumerable<Type> SupportTypes { get; }

        /// <summary>
        /// 指定表达式是否匹配当前模式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression);

        /// <summary>
        /// 写入Html格式的友好文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, HtmlWriter writer);

        /// <summary>
        /// 写入友好文本（无格式）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, StringWriter writer);
    }
}
