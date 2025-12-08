using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// 序列化侦听器
    /// </summary>
    public interface IXmlSerializingListener
    {
        /// <summary>
        /// 是否调用自定义的序列化
        /// </summary>
        bool IsInvokeCustomSerializing { get; }

        /// <summary>
        /// 自定义序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        void CustomSerialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance);
    }
}
