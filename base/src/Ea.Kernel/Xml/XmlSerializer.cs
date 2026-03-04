using Ea.Authorization;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using System.Xml;

namespace Ea.Xml
{
    /// <summary>
    /// Xml序列化器
    /// </summary>
    public sealed class XmlSerializer
    {
        private const int DEFAULT_INDENT = 4;

        private readonly XmlClassPool classPool;
        private readonly IXmlSerializingListener listener;

        private string comment;
        // 存放已序列化过的对象
        private readonly HashSet<object> instances = new HashSet<object>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        public XmlSerializer(XmlClassPool classPool) : this(classPool, null)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classPool"></param>
        /// <param name="listener"></param>
        public XmlSerializer(XmlClassPool classPool, IXmlSerializingListener listener)
        {
            ArgumentValidation.CheckNull(nameof(classPool), classPool);
            this.classPool = classPool;
            this.listener = listener;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlClassPool ClassPool
        {
            get { return classPool; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IXmlSerializingListener Listener
        {
            get { return listener; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        /// <returns></returns>
        internal XmlClass RegisterInstanceInternal(object instance)
        {
            if (instances.Contains(instance))
            {
                throw new CodeException("Xml serializer find loop invoking.");
            }

            instances.Add(instance);
            return ClassPool.Get(instance.GetType());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public XmlSerializer SetComment(string value)
        {
            comment = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="writer"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public void Serialize(Kernel kernel, XmlWriter writer, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(writer), writer);
            ArgumentValidation.CheckNull(nameof(value), value);

            InternalSerialize(kernel, writer, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string Serialize(Kernel kernel, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(value), value);

            EncodingStringWriter stringWriter = new EncodingStringWriter(Encoding.UTF8);
            XmlWriter xmlWriter = XmlUtil.CreateWriter(stringWriter, DEFAULT_INDENT);

            InternalSerialize(kernel, xmlWriter, value);

            return stringWriter.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="writer"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        internal void InternalSerialize(Kernel kernel, XmlWriter writer, object value)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(writer);
            Debug.AssertIsNotNull(value);
#endif

            Type valueType = value.GetType();
            if (valueType.IsEnum)
            {
                throw new NotSupportedException();
            }

            // 写入备注
            if (!string.IsNullOrEmpty(comment))
            {
                writer.WriteComment(comment);
            }

            XmlClass xmlClass = classPool.Get(valueType);
            if (listener != null && listener.IsInvokeCustomSerializing)
            {
                listener.CustomSerialize(kernel, this, xmlClass, writer, null, value);
            }
            else
            {
                xmlClass.InternalSerialize(kernel, this, writer, null, value);
            }
            writer.Flush();
        }
    }
}