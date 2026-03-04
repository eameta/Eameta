using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 可为空的布尔值，主要用于特征，因为特征不支持为空的布尔值
    /// </summary>
    public enum NullableBoolean
    {
        /// <summary>
        /// 
        /// </summary>
        False = -1,
        /// <summary>
        /// 
        /// </summary>
        Null = 0,
        /// <summary>
        /// 
        /// </summary>
        True = 1
    }
}
