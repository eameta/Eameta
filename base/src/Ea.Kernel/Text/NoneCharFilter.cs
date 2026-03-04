using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 不过滤任何字符的过滤器
    /// </summary>
    public sealed class NoneCharFilter : ICharFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public bool IsInvalid(char c)
        {
            return false;
        }
    }
}
