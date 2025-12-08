using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionDisplayTextBuilder: IEnumerable<ExpressionDisplayText>
    {
        private readonly List<ExpressionDisplayText> list = new List<ExpressionDisplayText>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public ExpressionDisplayTextBuilder Append(ExpressionDisplayText text)
        {
            if (text != null)
            {
                list.Add(text);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="texts"></param>
        /// <returns></returns>
        public ExpressionDisplayTextBuilder Append(params ExpressionDisplayText[] texts)
        {
            foreach(ExpressionDisplayText text in texts)
            {
                if (text != null)
                {
                    list.Add(text);
                }
            }
            return this;
        }

        IEnumerator<ExpressionDisplayText> IEnumerable<ExpressionDisplayText>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
