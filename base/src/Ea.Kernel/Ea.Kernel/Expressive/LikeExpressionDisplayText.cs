using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LikeExpressionDisplayText: ExpressionDisplayText
    {
        private readonly LikeExpression value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal LikeExpressionDisplayText(LikeExpression value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public LikeExpression Value
        {
            get { return value; }
        }
    }
}
