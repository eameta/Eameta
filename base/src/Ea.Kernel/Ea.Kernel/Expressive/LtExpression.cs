using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LtExpression: RelationalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "<";

        /// <summary>
        /// 
        /// </summary>
        internal LtExpression()
        {
        }
                
        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public LtExpression( Expression left, Expression right )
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
            return RelationalOperator.Lt;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override RelationalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return RelationalExpressionOperatorDisplayText.Lt; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new LtExpression();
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
            return BaseTypeUtil.Compare(leftValue, rightValue) < 0;
        }
    }
}
