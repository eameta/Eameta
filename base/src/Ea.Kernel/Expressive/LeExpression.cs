using System.Collections;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LeExpression : RelationalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "<=";

        /// <summary>
        /// 
        /// </summary>
        internal LeExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public LeExpression( Expression left, Expression right )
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
            return RelationalOperator.Le;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override RelationalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return RelationalExpressionOperatorDisplayText.Le; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new LeExpression();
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
            return BaseTypeUtil.Compare(leftValue, rightValue) <= 0;
        }
    }
}