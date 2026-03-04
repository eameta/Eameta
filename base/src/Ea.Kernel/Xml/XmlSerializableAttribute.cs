using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 标记类型可Xml序列化
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class XmlSerializableAttribute: Attribute
    {
        /// <summary>
        /// 跳过不进行序列化的属性
        /// </summary>
        public string[] IgnoreProperties
        {
            get;
            set;
        }

        /// <summary>
        /// 是否序列化为JsonArray（默认序列化为JsonDictionary）
        /// </summary>
        public bool IsJsonArray
        {
            get;
            set;
        }
    }
}
