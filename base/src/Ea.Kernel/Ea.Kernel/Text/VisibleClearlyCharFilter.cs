using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 可见的、明确的字符的过滤器，参考亚马逊的 SKU 系统要求字符必须是可打印、无歧义的。https://www.coderbusy.com/archives/3865.html
    /// </summary>
    public sealed class VisibleClearlyCharFilter : ICharFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public bool IsInvalid(char c)
        {
            switch (c)
            {
                // 零宽字符
                case (char)0x200B: // 零宽空格 (ZWSP)
                case (char)0x200C: // 零宽非连接符 (ZWNJ)
                case (char)0x200D: // 零宽连接符 (ZWJ)
                case (char)0xFEFF: // BOM (零宽无内容字符)
                    return true;
                // 各种特殊空格
                case (char)0x00A0: // 不间断空格 (NBSP)
                case (char)0x1680: // Ogham 空格
                case (char)0x2000: // En Quad (恰好空格)
                case (char)0x2001: // Em Quad (六分之一空格)
                case (char)0x2002: // En Space (四分之一空格)
                case (char)0x2003: // Em Space (半空格)
                case (char)0x2004: // Three-Per-Em Space (1/3 空格)
                case (char)0x2005: // Four-Per-Em Space (1/5 空格)
                case (char)0x2006: // Six-Per-Em Space (1/6 空格)
                case (char)0x2007: // Figure Space (细空格)
                case (char)0x2008: // Punctuation Space (标点空格)
                case (char)0x2009: // Thin Space (薄空格)
                case (char)0x200A: // Hair Space (极薄空格)
                case (char)0x200E: // Left-To-Right Mark (LTR Mark, 左到右标记)
                case (char)0x202F: // Narrow NBSP (窄不间断空格)
                case (char)0x205F: // Medium Mathematical Space (中间空格)
                case (char)0x3000: // Ideographic Space (全角空格)
                    return true;
                // 行/段落分隔符
                case (char)0x2028: // 行分隔符
                case (char)0x2029: // 段落分隔符
                    return true;
                // ASCII 控制字符（0x00-0x1F, 0x7F）
                case <= (char)0x1F:
                case (char)0x7F: // DEL 字符
                    return true;
                default:
                    return false;
            }
        }
    }
}
