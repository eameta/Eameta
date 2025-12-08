using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 引用删除模式
    /// </summary>
    public enum CiteDeletingMode
    {
        /// <summary>
        /// 自动（等同于“检查”）
        /// </summary>
        Auto,
        /// <summary>
        /// 检查
        /// </summary>
        Check,
        /// <summary>
        /// 断开关系
        /// </summary>
        Break,
        /// <summary>
        /// 级联删除
        /// </summary>
        Cascading
    }
}
