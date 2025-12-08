using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 插件类型
    /// </summary>
    [Flags]
    public enum AddinTypes
    {
        /// <summary>
        /// 无类型
        /// </summary>
        None = 0,
        /// <summary>
        /// 设计类插件
        /// </summary>
        Design = 0x1,
        /// <summary>
        /// 测试类插件
        /// </summary>
        Test = 0x2,
        /// <summary>
        /// 调试类插件（启用调试时会自动加载）
        /// </summary>
        Debug = 0x04,
        /// <summary>
        /// WEB类插件
        /// </summary>
        Web = 0x08,
        /// <summary>
        /// 窗体类插件
        /// </summary>
        WinForm = 0x10,
        /// <summary>
        /// 全部
        /// </summary>
        All = Design | Test | Debug | Web | WinForm
    }
}
