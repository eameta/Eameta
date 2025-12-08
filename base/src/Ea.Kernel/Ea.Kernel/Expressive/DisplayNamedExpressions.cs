using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 具有显示名的表达式组
    /// </summary>
    public sealed class DisplayNamedExpressions
    {
        /// <summary>
        /// 
        /// </summary>
        public DisplayNamedExpressions()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        public DisplayNamedExpressions(Expression expression)
        {
            DisplayName = expression.ToString();
            Expressions = new Expression[] { expression };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="expression"></param>
        public DisplayNamedExpressions(string displayName, Expression expression)
        {
            DisplayName = displayName ?? expression.ToString();
            Expressions = new Expression[] { expression };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="expression1"></param>
        /// <param name="expression2"></param>
        public DisplayNamedExpressions(string displayName, Expression expression1, Expression expression2)
        {
            DisplayName = displayName?? expression1.ToString();
            Expressions = new Expression[] { expression1, expression2 };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="expressions"></param>
        public DisplayNamedExpressions(string displayName, params Expression[] expressions)
        {
            DisplayName = displayName;
            Expressions = expressions;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>
        /// 分组
        /// </summary>
        public string Group
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression[] Expressions
        {
            get;
            set;
        }
    }
}
