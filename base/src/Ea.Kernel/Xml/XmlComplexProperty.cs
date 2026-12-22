// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using Ea.Json;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// 复杂属性，即拥有自己独立序列化的类型的数据
    /// </summary>
    public sealed class XmlComplexProperty : XmlProperty
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        internal XmlComplexProperty(XmlClass xmlClass, PropertyInfo propertyInfo)
            : base(xmlClass, propertyInfo, false)
        {
        }

        #region 序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="writer"></param>
        /// <param name="instance"></param>
        internal override void Serialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, object instance)
        {
            if (instance == null)
            {
                return;
            }

            IXmlSerializingListener listener = serializer.Listener;

            XmlClass propertyXmlClass = serializer.RegisterInstanceInternal(instance);
            if (listener != null && listener.IsInvokeCustomSerializing)
            {
                listener.CustomSerialize(kernel, serializer, propertyXmlClass, writer, Name, instance);
            }
            else
            {
                propertyXmlClass.InternalSerialize(kernel, serializer, writer, Name, instance);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal override void Serialize(Kernel kernel, JsonSerializer serializer, JsonObject json, object instance)
        {
            if (instance == null)
            {
                return;
            }

            IJsonSerializingListener listener = serializer.Listener;
            XmlClass propertyXmlClass = serializer.ClassPool.Get(instance.GetType());
            AddJsonComment(kernel, serializer, json);

            JsonNode instanceJson;
            if (propertyXmlClass.IsJsonArray)
            {
                instanceJson = new JsonArray();
            }
            else
            {
                instanceJson = new JsonObject();
            }
            json.Add(Name, instanceJson);
            if (listener != null && listener.IsInvokeCustomSerializing)
            {
                listener.CustomSerialize(kernel, serializer, propertyXmlClass, instanceJson, instance);
            }
            else
            {
                propertyXmlClass.InternalSerialize(kernel, serializer, instanceJson, instance);
            }
        }

        #endregion

        #region 反序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        internal override void Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
            // type-id 能解析时仍以它为准；缺失、格式非法或未注册时按声明类型回退
            XmlClass propertyXmlClass = null;
            Exception typeIdException = null;
            string propertyTypeIdString = reader.GetAttribute(XmlClass.PROPERTY_TYPE_ID);
            try
            {
                if (propertyTypeIdString == null)
                {
                    throw new XmlException(Resources.Ex_Ea_Xml_XmlDeserializer_TypeIdIsNull);
                }
                Comb propertyTypeId = Plain.DeserializeComb(propertyTypeIdString);
                propertyXmlClass = deserializer.ClassPool.Get(propertyTypeId);
            }
            catch (Exception ex)
            {
                typeIdException = ex;
            }

            if (propertyXmlClass == null)
            {
                // 声明类型已注册且非抽象时直接使用
                XmlClass declaredXmlClass;
                if (!DataType.IsAbstract && deserializer.ClassPool.TryGet(DataType, out declaredXmlClass))
                {
                    propertyXmlClass = declaredXmlClass;
                }
                else
                {
                    // 复杂属性的元素名是属性名，只在声明类型的派生范围内按元素名唯一匹配，不做全池匹配
                    XmlClass namedXmlClass;
                    if (deserializer.ClassPool.TryGetByName(reader.Name, DataType, out namedXmlClass))
                    {
                        propertyXmlClass = namedXmlClass;
                    }
                }
            }

            if (propertyXmlClass == null)
            {
                throw new XmlException(String.Format("无法分析Xml标签{0}的反序列化类型", reader.Name), typeIdException);
            }

            IXmlDeserializingListener listener = deserializer.Listener;

            object propertyInstance = kernel.CreateInstance(propertyXmlClass.Type);
            deserializeStack.Push(instance);
            if (listener == null)
            {
                propertyXmlClass.InternalDeserialize(kernel, deserializer, reader, deserializeStack, propertyInstance);
            }
            else
            {
                if (listener.IsInvokeCustomDeserializing)
                {
                    listener.CustomDeserialize(kernel, deserializer, propertyXmlClass, reader, deserializeStack, propertyInstance);
                }
                else
                {
                    if (listener.IsInvokeObjectCreated)
                    {
                        listener.ObjectCreated(kernel, deserializer, reader, deserializeStack, propertyInstance);
                    }
                    propertyXmlClass.InternalDeserialize(kernel, deserializer, reader, deserializeStack, propertyInstance);
                }
            }
            SetValue(instance, propertyInstance);
            deserializeStack.Pop();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal override void Deserialize(Kernel kernel, JsonDeserializer deserializer, JsonNode json, object instance)
        {
            object propertyInstance = deserializer.InternalDeserialize(kernel, json, DataType);
            SetValue(instance, propertyInstance);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        internal override void Clone(Kernel kernel, XmlCloner cloner, object source, object target)
        {
            object propertyValue = GetValue(source);
            if (propertyValue == null)
            {
                return;
            }

            Type propertyType = propertyValue.GetType();

            object propertyValueClone = kernel.CreateInstance(propertyType);
            cloner.ClassPool.Get(propertyType).InternalClone(kernel, cloner, propertyValue, propertyValueClone);
            SetValue(target, propertyValueClone);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        internal override void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            if (DataType.IsAbstract)
            {
                // 暂不支持
                throw new NotImplementedException(String.Format("The property's type {0} is abstract, cannot be supported.", DataType.FullName));
            }

            object propertyValue = kernel.CreateInstance(DataType);
            xmlClassPool.Get(propertyValue.GetType()).InternalFillSample(kernel, xmlClassPool, propertyValue);
            SetValue(target, propertyValue);
        }
    }
}