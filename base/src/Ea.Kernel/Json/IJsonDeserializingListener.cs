using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Json
{
    /// <summary>
    /// Json反序列化侦听器
    /// </summary>
    public interface IJsonDeserializingListener
    {
        /// <summary>
        /// 是否调用属性反序列化后方法
        /// </summary>
        bool IsInvokePropertiesDeserialized { get; }

        /// <summary>
        /// 属性反序列化后
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        void PropertiesDeserialized(Kernel kernel, JsonDeserializer deserializer, JsonDictionary json, object instance);
    }
}
