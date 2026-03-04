using System;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DecimalExpression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly DecimalExpression Zero = new DecimalExpression(decimal.Zero);

        /// <summary>
        /// 
        /// </summary>
        public static readonly DecimalExpression Max = new DecimalExpression(decimal.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly DecimalExpression Min = new DecimalExpression(decimal.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Decimal";

        private readonly decimal value;

        /// <summary>
        /// 
        /// </summary>
        public DecimalExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public DecimalExpression(decimal value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public decimal Value
        {
            get { return value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override object ObjectValue => Value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        protected override void InnerSerialize(StringBuilder builder)
        {
            builder.Append(Value).Append("m");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new DecimalExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new DecimalExpression(value);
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
            return value;
        }
    }
}