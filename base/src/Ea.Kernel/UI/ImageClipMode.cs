using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.UI
{
    /// <summary>
    /// 图片裁剪模式
    /// </summary>
    public enum ImageClipMode
    {
        /// <summary>
        /// 上左对齐
        /// </summary>
        LeftTop,
        /// <summary>
        /// 上中对齐
        /// </summary>
        CenterTop,
        /// <summary>
        /// 上右对齐
        /// </summary>
        RightTop,
        /// <summary>
        /// 中左对齐
        /// </summary>
        LeftMiddle,
        /// <summary>
        /// 中中对齐
        /// </summary>
        CenterMiddle,
        /// <summary>
        /// 中右对齐
        /// </summary>
        RightMiddle,
        /// <summary>
        /// 左下对齐
        /// </summary>
        LeftBottom,
        /// <summary>
        /// 中下对齐
        /// </summary>
        CenterBottom,
        /// <summary>
        /// 右下对齐
        /// </summary>
        RightBottom
    }
}
