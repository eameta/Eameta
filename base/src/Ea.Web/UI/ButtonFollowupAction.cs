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
        /// 重置（按最初方式重新进入本页，目前简化处理为Get方式重入）
        /// </summary>
        Reset,
        /// <summary>
        /// 本页跳转
        /// </summary>
        Jump,
        /// <summary>
        /// 重载本页（按当前方式重新进入本页）
        /// </summary>
        Reload
    }
}
