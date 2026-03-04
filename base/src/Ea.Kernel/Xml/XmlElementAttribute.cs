using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Xml
{
    /// <summary>
    /// 声明属性序列化为单独的Xml属性（即强制简单属性按复杂属性序列化）
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class XmlElementAttribute: Attribute
    {
        private readonly bool cdata;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cdata"></param>
        public XmlElementAttribute(bool cdata)
        {
            this.cdata = cdata;
        }

        /// <summary>
        /// 采用CDATA方式存储数据
        /// </summary>
        public bool Cdata
        {
            get { return cdata; }
        }

        /// <summary>
        /// 是否为原始片段（即序列化和反序列化时直接使用，不做处理）
        /// </summary>
        public bool IsRaw
        {
            get;
            set;
        }
    }
}
