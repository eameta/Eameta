namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    public static class CssUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="css1"></param>
        /// <param name="css2"></param>
        /// <returns></returns>
        public static string JoinName(string css1, string css2)
        {
            if (string.IsNullOrWhiteSpace(css1))
            {
                return css2?.Trim();
            }
            else if (string.IsNullOrWhiteSpace(css2))
            {
                return css1?.Trim();
            }
            return string.Concat(css1.Trim(), " ", css2.Trim());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="style1"></param>
        /// <param name="style2"></param>
        /// <returns></returns>
        public static string JoinStyle(string style1, string style2)
        {
            if (string.IsNullOrWhiteSpace(style1))
            {
                return style2?.Trim();
            }
            else if (string.IsNullOrWhiteSpace(style2))
            {
                return style1?.Trim();
            }

            style1 = style1.Trim();
            if (style1.EndsWith(';'))
            {
                return string.Concat(style1.Trim(), style2.Trim());
            }
            else
            {
                return string.Concat(style1.Trim(), ";", style2.Trim());
            }
        }
    }
}
