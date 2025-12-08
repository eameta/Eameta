using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJsonDeserializingListener : IJsonDeserializingListener
    {
        /// <summary>
        /// 是否调用属性反序列化后方法
        /// </summary>
        public virtual bool IsInvokePropertiesDeserialized
        {
            get { return false; }
        }

        /// <summary>
        /// 属性反序列化后
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        public virtual void PropertiesDeserialized(Kernel kernel, JsonDeserializer deserializer, JsonDictionary json, object instance)
        {
        }
    }
}
