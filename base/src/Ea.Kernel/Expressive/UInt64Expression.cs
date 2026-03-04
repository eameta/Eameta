using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UInt64Expression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly UInt64Expression Zero = new UInt64Expression(0ul);

        /// <summary>
        /// 
        /// </summary>
        public static readonly UInt64Expression Max = new UInt64Expression(ulong.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly UInt64Expression Min = new UInt64Expression(ulong.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UInt64";

        private readonly ulong value;

        /// <summary>
        /// 
        /// </summary>
        internal UInt64Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public UInt64Expression(ulong value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public ulong Value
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
            builder.Append(Value).Append("ul");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new UInt64ExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new UInt64Expression( value );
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
