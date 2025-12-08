using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int64Expression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int64Expression Zero = new Int64Expression(0L);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int64Expression Max = new Int64Expression(long.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int64Expression Min = new Int64Expression(long.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Int64";

        private readonly long value;

        /// <summary>
        /// 
        /// </summary>
        internal Int64Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public Int64Expression(long value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public long Value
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
        protected override void InnerSerialize( StringBuilder builder )
        {
            builder.Append(Value).Append("l");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new Int64ExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new Int64Expression( value );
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
