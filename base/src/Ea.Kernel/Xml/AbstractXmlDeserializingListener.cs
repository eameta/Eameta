using System.Collections.Generic;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractXmlDeserializingListener : IXmlDeserializingListener
    {
        /// <summary>
        /// 是否支持自定义的反序列化
        /// </summary>
        public virtual bool IsInvokeCustomDeserializing
        {
            get { return false; }
        }

        /// <summary>
        /// 自定义反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public virtual void CustomDeserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsInvokeInbuiltPropertiesDeserialized
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public virtual void InbuiltPropertiesDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsInvokeEnumerablePropertyDeserialized
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <param name="propertyInstance"></param>
        public virtual void EnumerablePropertyDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlEnumerableProperty xmlProperty, XmlReader reader, Stack<object> deserializeStack, object instance, object propertyInstance)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsInvokeObjectCreated
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public virtual void ObjectCreated(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
        }
    }
}