using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 文本填充方式
    /// </summary>
    public enum TextPaddingType
    {
        /// <summary>
        /// 不填充
        /// </summary>
        None,
        /// <summary>
        /// 左填充（文本右对齐）
        /// </summary>
        Left,
        /// <summary>
        /// 右填充（文本左对齐）
        /// </summary>
        Right
    }
}
