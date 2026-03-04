using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 反序列化参数
    /// </summary>
    public sealed class XmlDeserializationOptions
    {
        /// <summary>
        /// 跳过错误
        /// </summary>
        public bool SkipError
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static XmlDeserializationOptions CreateDefault()
        {
            XmlDeserializationOptions options = new XmlDeserializationOptions();
            options.SkipError = false;
            return options;
        }
    }
}
