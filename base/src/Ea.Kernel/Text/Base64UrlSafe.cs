using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// Url友好的BASE64编码，部分符号替换为适合Url的符号
    /// </summary>
    public static class Base64UrlSafe
    {
        private static readonly char[] Padding = new char[] {'='};

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetString(byte[] value)
        {
            if (value == null)
            {
                return null;
            }
            if (value.Length == 0)
            {
                return String.Empty;
            }
            return Convert.ToBase64String(value).TrimEnd(Padding).Replace('+', '-').Replace('/', '_');
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static byte[] GetBytes(string value)
        {
            if (value == null)
            {
                return null;
            }
            if (value.Length == 0)
            {
                return new byte[0];
            }
            value = value.Replace('_', '/').Replace('-', '+');
            switch (value.Length%4)
            {
                case 2:
                    value += "==";
                    break;
                case 3:
                    value += "=";
                    break;
            }
            return Convert.FromBase64String(value);
        }
    }
}
