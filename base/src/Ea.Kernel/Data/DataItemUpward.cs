using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 标记数据项可由下级收集并存储到声明该数据项的数据上下文中
    /// </summary>
    public sealed class DataItemUpward
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly DataItemUpward Instance = new DataItemUpward();

        /// <summary>
        /// 
        /// </summary>
        private DataItemUpward()
        {
        }
    }
}
