using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 层叠数据资源创建方式
    /// </summary>
    public enum DataResourceCreatingType
    {
        /// <summary>
        /// 不创建，直接使用父级数据资源（默认值）
        /// </summary>
        None,
        /// <summary>
        /// 继承式创建（用于本级有新数据提供的情况）
        /// </summary>
        Inherit,
        /// <summary>
        /// 继承式创建并清除多数据项（用于排除父级多数据项的干扰）
        /// </summary>
        InheritClearMulti,
        /// <summary>
        /// 继承式创建并展平多数据项（一般仅用于重复式控件）
        /// </summary>
        InheritFlatten
    }
}
