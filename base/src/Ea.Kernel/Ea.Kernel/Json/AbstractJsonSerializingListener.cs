using System;
using System.Collections.Generic;
using System.Text;
using Ea.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractJsonSerializingListener : IJsonSerializingListener
    {
        /// <summary>
        /// 是否调用自定义的序列化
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
        /// <param name="json"></param>
        /// <param name="instance"></param>
        public virtual void CustomSerialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonObject json, object instance)
        {
        }
    }
}
