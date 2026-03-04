using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractXmlSerializingListener : IXmlSerializingListener
    {
        /// <summary>
        /// 是否支持自定义的序列化
        /// </summary>
        public virtual bool IsInvokeCustomSerializing
        {
            get { return false; }
        }

        /// <summary>
        /// 自定义序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        public virtual void CustomSerialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance)
        {
        }
    }
}
