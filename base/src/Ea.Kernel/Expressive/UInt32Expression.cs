using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UInt32Expression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly UInt32Expression Zero = new UInt32Expression(0u);

        /// <summary>
        /// 
        /// </summary>
        public static readonly UInt32Expression Max = new UInt32Expression(uint.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly UInt32Expression Min = new UInt32Expression(uint.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UInt32";

        private readonly uint value;

        /// <summary>
        /// 
        /// </summary>
        internal UInt32Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public UInt32Expression( uint value )
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public uint Value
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
            builder.Append(value).Append("u");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new UInt32ExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new UInt32Expression( value );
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
