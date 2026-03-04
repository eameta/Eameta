using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 常用时间
    /// </summary>
    [GuidAttribute("30806e03-7042-40d1-b588-3fd423cf196c")] //036e80304270d140b5883fd423cf196c
    public enum UsualTime
    {
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 最小值（0时0分）
        /// </summary>
        Min,
        /// <summary>
        /// 中午之前（11点59分59秒）
        /// </summary>
        BeforeNoon,
        /// <summary>
        /// 中午（12点0分）
        /// </summary>
        Noon,
        /// <summary>
        /// 最大值（23点59分59秒）
        /// </summary>
        Max
    }
}
