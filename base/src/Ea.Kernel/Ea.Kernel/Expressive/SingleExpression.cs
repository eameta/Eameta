using System;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SingleExpression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly SingleExpression Zero = new SingleExpression(float.Epsilon);

        /// <summary>
        /// 
        /// </summary>
        public static readonly SingleExpression Max = new SingleExpression(float.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly SingleExpression Min = new SingleExpression(float.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Single";

        private readonly float value;

        /// <summary>
        /// 
        /// </summary>
        public SingleExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public SingleExpression(float value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public float Value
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
            builder.Append(value).Append("f");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new SingleExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new SingleExpression(value);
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