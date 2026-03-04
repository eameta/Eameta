using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 页面类型
    /// </summary>
    public enum PageType
    {
        /// <summary>
        /// 普通页面（即MDI内页）
        /// </summary>
        Mdi,
        /// <summary>
        /// MDI控制页面（即控制帧窗口的根页面）
        /// </summary>
        MdiController,
        /// <summary>
        /// MDI内嵌帧页面（在MDI页面内细分帧）
        /// </summary>
        MdiInbuiltFrame,
        /// <summary>
        /// 特殊页面
        /// </summary>
        Special
    }
}
