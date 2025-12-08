using System.Collections;
using System.Collections.Generic;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionCollection : IEnumerable<Expression>
    {
        private readonly List<Expression> list;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        internal ExpressionCollection(IEnumerable<Expression> expressions)
        {
            if (expressions != null)
            {
                list = new List<Expression>(expressions);
            }
            else
            {
                list = new List<Expression>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Expression this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T First<T>() where T : Expression
        {
            if (list.Count == 0)
            {
                throw new EaException();
            }
            return (T) list[0];
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Expression> IEnumerable<Expression>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}