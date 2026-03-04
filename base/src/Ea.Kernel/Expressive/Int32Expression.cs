using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Int32Expression : ValueExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly Int32Expression Zero = new Int32Expression(0);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int32Expression Max = new Int32Expression(int.MaxValue);

        /// <summary>
        /// 
        /// </summary>
        public static readonly Int32Expression Min = new Int32Expression(int.MinValue);

        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Int32";

        private readonly int value;

        /// <summary>
        /// 
        /// </summary>
        internal Int32Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public Int32Expression( int value )
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Value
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
            builder.Append(new Int32ExpressionDisplayText(this));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new Int32Expression( value );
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
