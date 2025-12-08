using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 模态窗口返回动作（返回是指点击按钮执行后关闭）
    /// </summary>
    public enum ModalReturnAction
    {
        /// <summary>
        /// 无动作
        /// </summary>
        None,
        /// <summary>
        /// 刷新调用者
        /// </summary>
        RefreshOpener
    }
}
