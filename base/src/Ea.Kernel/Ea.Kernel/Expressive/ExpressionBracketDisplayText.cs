using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionBracketDisplayText: ExpressionDisplayText
    {
        /// <summary>
        /// 左括号
        /// </summary>
        public static readonly ExpressionBracketDisplayText Left = new ExpressionBracketDisplayText(false);

        /// <summary>
        /// 右括号
        /// </summary>
        public static readonly ExpressionBracketDisplayText Right = new ExpressionBracketDisplayText(true);

        private readonly bool isRight;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isRight"></param>
        private ExpressionBracketDisplayText(bool isRight)
        {
            this.isRight = isRight;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRight
        {
            get { return isRight; }
        }
    }
}
