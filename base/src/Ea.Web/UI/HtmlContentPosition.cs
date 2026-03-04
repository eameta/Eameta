using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// HTML内容（直接文本或HTML文本）的呈现位置
    /// </summary>
    public enum HtmlContentPosition
    {
        /// <summary>
        /// 前面
        /// </summary>
        Begin,
        /// <summary>
        /// 前面（后留空白间隔）
        /// </summary>
        BeginSpace,
        /// <summary>
        /// 末尾
        /// </summary>
        End,
        /// <summary>
        /// 末尾（前留空白间隔）
        /// </summary>
        SpaceEnd
    }
}
