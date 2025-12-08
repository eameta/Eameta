using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 按钮后续动作
    /// </summary>
    public enum ButtonFollowupAction
    {
        /// <summary>
        /// 继承上下文设置
        /// </summary>
        Inherit,
        /// <summary>
        /// 无
        /// </summary>
        None,
        /// <summary>
        /// 返回
        /// </summary>
        Return,
        /// <summary>
        /// 本页跳转
        /// </summary>
        Jump,
        /// <summary>
        /// 重载本页
        /// </summary>
        Reload
    }
}
