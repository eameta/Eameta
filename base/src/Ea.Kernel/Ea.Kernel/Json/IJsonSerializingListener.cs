using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// JSON序列化侦听器
    /// </summary>
    public interface IJsonSerializingListener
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
        /// <param name="json"></param>
        /// <param name="instance"></param>
        void CustomSerialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonObject json, object instance);
    }
}
