using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 扁平化后的表达式包装类
    /// </summary>
    public sealed class FlattenedExpression
    {
        /// <summary>
        /// 扁平化后的表达式包装类
        /// </summary>
        /// <param name="expression"></param>
        internal FlattenedExpression(Expression expression)
        {
            Expression = expression;
        }

        /// <summary>
        /// 扁平化后的表达式包装类
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="pattern"></param>
        internal FlattenedExpression(Expression expression, IExpressionPattern pattern): this(expression)
        {
            Pattern = pattern;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IExpressionPattern Pattern
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Expression.ToString();
        }
    }
}
