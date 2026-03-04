using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MinusExpression : Expression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string OPERATOR = "-";

        /// <summary>
        /// 
        /// </summary>
        internal MinusExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public MinusExpression( Expression argument )
            : base( argument )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Argument
        {
            get => Children[0];
        }

        /// <summary>
        /// 
        /// </summary>
        internal override OperatorPriority Priority
        {
            get { return OperatorPriority.Fifth; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new MinusExpression();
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
            object value = Argument.EvaluateInternal(runningContext, expressionContext, resultType);
            return Eval.Subtract(runningContext.Kernel, 0, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append("-");
            if (Argument.Priority != OperatorPriority.None && Priority > Argument.Priority)
            {
                builder.Append(Formatter.LEFT_BRACKET);
                Argument.Serialize(builder);
                builder.Append(Formatter.RIGHT_BRACKET);
            }
            else
            {
                Argument.Serialize(builder);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(MinusExpressionDisplayText.Instance);
            if (Argument.Priority != OperatorPriority.None && Priority > Argument.Priority)
            {
                builder.Append(ExpressionBracketDisplayText.Left);
                Argument.WriteDisplayText(builder, options);
                builder.Append(ExpressionBracketDisplayText.Right);
            }
            else
            {
                Argument.WriteDisplayText(builder, options);
            }
        }
    }
}
