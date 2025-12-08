using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GeExpression: RelationalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = ">=";

        /// <summary>
        /// 
        /// </summary>
        internal GeExpression()
        {
        }
                
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public GeExpression( Expression left, Expression right )
            : base( new Expression[] {left, right} )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Operator
        {
            get { return OPERATOR; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override RelationalOperator GetRelationalOperator()
        {
            return RelationalOperator.Ge;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override RelationalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return RelationalExpressionOperatorDisplayText.Ge; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new GeExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="leftValue"></param>
        /// <param name="rightValue"></param>
        /// <returns></returns>
        protected override bool Evaluate(IRunningContext runningContext, object leftValue, object rightValue)
        {
            return BaseTypeUtil.Compare(leftValue, rightValue) >= 0;
        }
    }
}
