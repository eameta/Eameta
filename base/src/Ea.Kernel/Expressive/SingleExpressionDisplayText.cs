using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SingleExpressionDisplayText: ExpressionDisplayText
    {
        private readonly float value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal SingleExpressionDisplayText(float value)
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
    }
}
