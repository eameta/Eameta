using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件生命期阶段
    /// </summary>
    public enum ControlLifePeriod
    {
        /// <summary>
        /// 创建
        /// </summary>
        Create,
        /// <summary>
        /// 准备（可提前处理控件可见性，减少不必要的数据绑定等后续动作）
        /// </summary>
        Ready,
        /// <summary>
        /// 呈现前
        /// </summary>
        PreRender,
        /// <summary>
        /// 呈现
        /// </summary>
        Render
    }
}
