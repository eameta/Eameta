using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class RelationalExpressionOperatorDisplayText : ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Eq = new RelationalExpressionOperatorDisplayText(RelationalOperator.Eq);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Ne = new RelationalExpressionOperatorDisplayText(RelationalOperator.Ne);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Ge = new RelationalExpressionOperatorDisplayText(RelationalOperator.Ge);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Gt = new RelationalExpressionOperatorDisplayText(RelationalOperator.Gt);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Le = new RelationalExpressionOperatorDisplayText(RelationalOperator.Le);
        /// <summary>
        /// 
        /// </summary>
        public static readonly RelationalExpressionOperatorDisplayText Lt = new RelationalExpressionOperatorDisplayText(RelationalOperator.Lt);

        private readonly RelationalOperator _operator;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operator"></param>
        private RelationalExpressionOperatorDisplayText(RelationalOperator @operator)
        {
            _operator = @operator;
        }

        /// <summary>
        /// 
        /// </summary>
        public RelationalOperator Operator
        {
            get { return _operator; }
        }
    }
}
