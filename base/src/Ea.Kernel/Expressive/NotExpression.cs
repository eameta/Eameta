using System;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class NotExpression : LogicalExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "!";

        /// <summary>
        /// 
        /// </summary>
        internal NotExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public NotExpression(Expression argument)
            : base(new Expression[] {argument})
        {
            ArgumentValidation.CheckNull(nameof(argument), argument);
        }

        /// <summary>
        /// 
        /// </summary>
        public override Expression Right
        {
            get { return null; }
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
        public override LogicalExpressionOperatorDisplayText OperatorDisplayText
        {
            get { return LogicalExpressionOperatorDisplayText.Not; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Second; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="resultType"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override object SimpleEvaluate(Type resultType, ExpressionContext expressionContext)
        {
            return !(bool) Left.Evaluate(expressionContext, typeof (bool));
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(Operator);
            if (Left.Priority != OperatorPriority.None && Priority > Left.Priority || Left is NotExpression)
            {
                builder.Append(Formatter.LEFT_BRACKET);
                Left.Serialize(builder);
                builder.Append(Formatter.RIGHT_BRACKET);
            }
            else
            {
                Left.Serialize(builder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(OperatorDisplayText);
            if (Left.Priority != OperatorPriority.None && Priority > Left.Priority || Left is NotExpression)
            {
                builder.Append(ExpressionBracketDisplayText.Left);
                Left.WriteDisplayText(builder, options);
                builder.Append(ExpressionBracketDisplayText.Right);
            }
            else
            {
                Left.WriteDisplayText(builder, options);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new NotExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override Expression InnerReduce(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Expression reducedLeft = Left.Reduce(runningContext, expressionContext);

            if (reducedLeft.IsEvaluable(expressionContext.Resource))
            {
                return reducedLeft.EvaluateInternal<bool>(runningContext, expressionContext) ? (Expression)FalseExpression.Instance : TrueExpression.Instance;
            }

            NotExpression notExpression = reducedLeft as NotExpression;
            return notExpression != null ? (notExpression).Left : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            return !Left.EvaluateInternal<bool>(runningContext, expressionContext);
        }
    }
}