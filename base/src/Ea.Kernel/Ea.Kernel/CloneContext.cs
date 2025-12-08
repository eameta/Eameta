using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CloneContext
    {
        private readonly Hashtable dictionary = new Hashtable();

        /// <summary>
        /// 注册已克隆对象
        /// </summary>
        /// <param name="original"></param>
        public void Register( object original )
        {
            ArgumentValidation.CheckNull( "original", original );
            dictionary[original] = original;
        }

        /// <summary>
        /// 尝试获取已注册的克隆对象，避免重复克隆
        /// </summary>
        /// <param name="original"></param>
        /// <param name="clone"></param>
        /// <returns></returns>
        public bool TryGet( object original, out object clone )
        {
            ArgumentValidation.CheckNull( "original", original );
            clone = dictionary[original];
            return clone != null;
        }
    }
}
