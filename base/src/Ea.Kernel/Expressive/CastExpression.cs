using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CastExpression : Expression
    {
        /// <summary>
        /// 
        /// </summary>
        internal CastExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="argument"></param>
        public CastExpression( Expression type, Expression argument )
            : base( type, argument )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Type
        {
            get => Children[0];
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Argument
        {
            get => Children[1];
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
            return new CastExpression();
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
            Type type = Type.EvaluateInternal<Type>(runningContext, expressionContext);
            object value = Argument.EvaluateInternal(runningContext, expressionContext, resultType);
            return Convert.ChangeType(value, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(Formatter.LEFT_BRACKET);
            Type.Serialize(builder);
            builder.Append(Formatter.RIGHT_BRACKET);
            Argument.Serialize(builder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(ExpressionBracketDisplayText.Left);
            Type.WriteDisplayText(builder, options);
            builder.Append(ExpressionBracketDisplayText.Right);
            Argument.WriteDisplayText(builder, options);
        }
    }
}
