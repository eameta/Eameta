using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int16Expression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int16Expression Zero = new Int16Expression(0);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int16Expression Max = new Int16Expression(Int16.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int16Expression Min = new Int16Expression(Int16.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Int16";

        private readonly short value;

        /// <summary>
        /// 
        /// </summary>
        internal Int16Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public Int16Expression( short value )
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public short Value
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
            builder.Append( value );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="options"></param>
        protected override void InnerWriteDisplayText(ExpressionDisplayTextBuilder builder, ExpressionDisplayOptions options)
        {
            builder.Append(new Int16ExpressionDisplayText(value));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new Int16Expression( value );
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
