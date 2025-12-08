namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EqExpression : RelationalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "==";

        /// <summary>
        /// 
        /// </summary>
        public EqExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public EqExpression( Expression left, Expression right )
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
            return RelationalOperator.Eq;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override RelationalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return RelationalExpressionOperatorDisplayText.Eq; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Sixth; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new EqExpression();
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
            return BaseTypeUtil.Compare(leftValue, rightValue) == 0;
        }
    }
}