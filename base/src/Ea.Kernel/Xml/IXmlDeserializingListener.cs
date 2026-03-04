using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// 反序列化侦听器
    /// </summary>
    public interface IXmlDeserializingListener
    {
        /// <summary>
        /// 是否调用自定义的反序列化
        /// </summary>
        bool IsInvokeCustomDeserializing { get; }

        /// <summary>
        /// 自定义反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        void CustomDeserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, Stack<object> deserializeStack, object instance);

        /// <summary>
        /// 是否调用对象创建后（即尚未对任何属性赋值前）方法
        /// </summary>
        bool IsInvokeObjectCreated { get; }

        /// <summary>
        /// 对象创建后（即尚未对任何属性赋值前）
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        void ObjectCreated(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance);

        /// <summary>
        /// 是否调用内联属性反序列化后方法
        /// </summary>
        bool IsInvokeInbuiltPropertiesDeserialized { get; }

        /// <summary>
        /// 内联属性反序列化后
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        void InbuiltPropertiesDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance);

        /// <summary>
        /// 是否调用可枚举属性反序列化后方法
        /// </summary>
        bool IsInvokeEnumerablePropertyDeserialized { get; }

        /// <summary>
        /// 可枚举属性反序列化后
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlProperty"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <param name="propertyInstance"></param>
        void EnumerablePropertyDeserialized(Kernel kernel, XmlDeserializer deserializer, XmlEnumerableProperty xmlProperty, XmlReader reader, Stack<object> deserializeStack, object instance, object propertyInstance);
    }
}
