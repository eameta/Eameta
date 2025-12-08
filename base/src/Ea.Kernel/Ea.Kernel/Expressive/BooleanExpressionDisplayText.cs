using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BooleanExpressionDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly BooleanExpressionDisplayText True = new BooleanExpressionDisplayText(true);

        /// <summary>
        /// 
        /// </summary>
        public static readonly BooleanExpressionDisplayText False = new BooleanExpressionDisplayText(false);

        private readonly bool value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        private BooleanExpressionDisplayText(bool value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Value
        {
            get { return value; }
        }
    }
}
