using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 二元组（可用于传递数据）
    /// </summary>
    public class Duality<T1, T2>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="one"></param>
        /// <param name="two"></param>
        public Duality(T1 one, T2 two)
        {
            One = one;
            Two = two;
        }

        /// <summary>
        /// 
        /// </summary>
        public T2 Two
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public T1 One
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            if (One != null)
            {
                if (Two != null)
                {
                    return One.GetHashCode() ^ Two.GetHashCode();
                }
                else
                {
                    return One.GetHashCode();
                }
            }
            else
            {
                if (Two != null)
                {
                    return Two.GetHashCode();
                }
                else
                {
                    return 0;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            Duality<T1, T2> target = (Duality<T1, T2>)obj;
            return Equals(target.One, One) && Equals(target.Two, Two);
        }
    }
}
