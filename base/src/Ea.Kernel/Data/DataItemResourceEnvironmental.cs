using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 标记由环境提供的变量或参数等，标记<see cref="DataItemResource"/>是由环境提供的变量，不可更改，以及排序时候排在后面
    /// </summary>
    public sealed class DataItemResourceEnvironmental
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly DataItemResourceEnvironmental Instance = new ();

        /// <summary>
        /// 
        /// </summary>
        private DataItemResourceEnvironmental()
        {
        }
    }
}
