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
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Xml;
using Ea.Data;
using Ea.Json;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Meta;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlClass
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string PROPERTY_TYPE_ID = "type-id";

        /// <summary>
        /// 
        /// </summary>
        public static readonly Type XmlSerializableAttributeType = typeof (XmlSerializableAttribute);
        private static readonly Type XmlElementAttributeType = typeof (XmlElementAttribute);
        private static readonly Type InterfaceEnumerableType = typeof (IEnumerable);
        private static readonly Type XmlIgnoreAttributeType = typeof (XmlIgnoreAttribute);
        private static readonly Type XmlEnumerableAttributeType = typeof (XmlEnumerableAttribute);
        private static readonly Type XmlEnumerableInterfaceType = typeof(IXmlEnumerable);
        internal static readonly Type NullableType = typeof (Nullable<>);

        private readonly Type type;
        private readonly Comb id;
        private readonly string idString;
        private readonly XmlPropertyCollection properties;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        public XmlClass(Kernel kernel, Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);

            this.type = type;
            id = kernel.InternalGetTypeId(type);
            idString = StringPool.Intern(id.ToString());

            List<XmlProperty> propertyList = new List<XmlProperty>();
            XmlSerializableAttribute serializableAttr = (XmlSerializableAttribute) type.GetCustomAttributes(XmlSerializableAttributeType, false)[0];
            HashSet<string> ignoreProperties = serializableAttr.IgnoreProperties == null ? null : new HashSet<string>(serializableAttr.IgnoreProperties);
            IsJsonArray = serializableAttr.IsJsonArray;
            foreach (PropertyInfo propertyInfo in type.GetProperties())
            {
                if (!propertyInfo.CanRead || propertyInfo.GetGetMethod() == null || (ignoreProperties != null && ignoreProperties.Contains(propertyInfo.Name)))
                {
                    // 1. 跳过不支持读的属性
                    // 2. 跳过读方法不是公用方法的属性
                    // 3. 跳过在类型特征上指明要忽略的属性
                    continue;
                }

                // 是否声明忽略
                if (propertyInfo.GetCustomAttributes(XmlIgnoreAttributeType, false).Length > 0)
                {
                    continue;
                }

                Type propertyType = propertyInfo.PropertyType;

                if (propertyInfo.CanWrite)
                {
                    // 跳过写方法不是公共方法的属性
                    if (propertyInfo.GetSetMethod() == null)
                    {
                        continue;
                    }

                    bool isNullable = propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == NullableType;

                    if (propertyType.IsEnum || kernel.Plain.IsSerializableInternal(propertyType) || isNullable)
                    {
                        object[] attrs = propertyInfo.GetCustomAttributes(XmlElementAttributeType, false);
                        if (attrs.Length > 0)
                        {
                            // 特殊声明按复杂属性方式序列化的，处理为复杂属性
                            XmlElementAttribute attr = (XmlElementAttribute)attrs[0];
                            propertyList.Add(new XmlElementPlainProperty(this, propertyInfo, isNullable, attr.Cdata, attr.IsRaw));
                        }
                        else
                        {
                            // 简单属性
                            propertyList.Add(new XmlPlainProperty(this, propertyInfo, isNullable));
                        }
                    }
                    else if (propertyType.IsArray)
                    {
                        // 成员类型无法序列化的数组类型
                        if (propertyType.GetArrayRank() == 1)
                        {
                            Type arrayType = propertyType.GetElementType();
                            if (arrayType.IsSealed)
                            {
                                // 仅有唯一成员类型
                                propertyList.Add(new XmlArrayProperty(this, propertyInfo, arrayType, null));
                            }
                            else
                            {
                                Expression expression = ExtensionExpression.AttributeSimpleClass(arrayType, Util.GuidAttributeType, false);
                                IList<Type> arrayTypes = kernel.Extension.Get(expression).Types;
                                if (arrayTypes.Count == 1)
                                {
                                    propertyList.Add(new XmlArrayProperty(this, propertyInfo, arrayType, null));
                                }
                                else if (arrayTypes.Count > 1)
                                {
                                    // 有多个成员类型
                                    propertyList.Add(new XmlArrayProperty(kernel, this, propertyInfo, new List<Type>(arrayTypes).ToArray(), null));
                                }
                            }
                        }
                    }
                    else
                    {
                        // 复杂属性
                        propertyList.Add(new XmlComplexProperty(this, propertyInfo));
                    }
                }
                else if (InterfaceEnumerableType.IsAssignableFrom(propertyType))
                {
                    // 集合属性
                    object[] attrs = propertyType.GetCustomAttributes(XmlEnumerableAttributeType, false);
                    if (attrs.Length > 0)
                    {
                        if (!XmlEnumerableInterfaceType.IsAssignableFrom(propertyType))
                        {
                            throw new NotSupportedException(propertyType.FullName);
                        }

                        object[] ignoreDynamicAttributes = propertyType.GetCustomAttributes(typeof (XmlEnumerableIgnoreDynamicAttribute), true);
                        IXmlEnumerableIgnoreDynamicPredict ignoreDynamicPredict = ignoreDynamicAttributes.Length >= 1
                                                                                                         ? kernel.CreateInstance<IXmlEnumerableIgnoreDynamicPredict>(((XmlEnumerableIgnoreDynamicAttribute) ignoreDynamicAttributes[0]).PredictType)
                                                                                                         : null;

                        XmlEnumerableAttribute firstAttr = (XmlEnumerableAttribute)attrs[0];
                        if (attrs.Length == 1 && !firstAttr.Inherit)
                        {
                            // 仅有唯一成员类型
                            propertyList.Add(new XmlEnumerableProperty(this, propertyInfo, firstAttr.Type, ignoreDynamicPredict));
                        }
                        else
                        {
                            // 有多类型成员，需要找出所有符合条件的类型成员
                            List<Type> types = new List<Type>();
                            foreach (XmlEnumerableAttribute attr in attrs)
                            {
                                if (attr.Inherit)
                                {
                                    Expression expression = ExtensionExpression.AttributeSimpleClass(attr.Type, Util.GuidAttributeType, false);
                                    types.AddRange(kernel.Extension.Get(expression).Types);
                                }
                                else
                                {
                                    types.Add(attr.Type);
                                }
                            }
                            propertyList.Add(new XmlEnumerableProperty(kernel, this, propertyInfo, types.ToArray(), ignoreDynamicPredict));
                        }
                    }
                    else
                    {
                        // 特殊处理List<T>类型属性
                        if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                        {
                            Type memberType = propertyType.GetGenericArguments()[0];
                            propertyList.Add(new XmlEnumerableProperty(this, propertyInfo, memberType, null));
                        }
                    }
                }
            }

            properties = new XmlPropertyCollection(kernel, this, propertyList);
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 是否序列化为JsonArray（默认为JsonDictionary）
        /// </summary>
        public bool IsJsonArray
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlPropertyCollection Properties
        {
            get { return properties; }
        }

        #region 序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteTypeId(XmlWriter writer)
        {
            ArgumentValidation.CheckNull(nameof(writer), writer);
            writer.WriteAttributeString(PROPERTY_TYPE_ID, idString);
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        public void Serialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, string tagName, object instance)
        {
            InternalSerialize(kernel, serializer, writer, tagName, instance, null);
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        /// <param name="ignoreDynamicPredict"></param>
        public void Serialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, string tagName, object instance, IXmlIgnoreDynamicPredict ignoreDynamicPredict)
        {
            InternalSerialize(kernel, serializer, writer, tagName, instance, ignoreDynamicPredict);
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="instance"></param>
        /// <param name="tagName"></param>
        /// <param name="writer"></param>
        internal void InternalSerialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, string tagName, object instance)
        {
            InternalSerialize(kernel, serializer, writer, tagName, instance, null);
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="instance"></param>
        /// <param name="tagName"></param>
        /// <param name="writer"></param>
        /// <param name="ignoreDynamicPredict"></param>
        internal void InternalSerialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, string tagName, object instance, IXmlIgnoreDynamicPredict ignoreDynamicPredict)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(serializer);
            Debug.AssertIsNotNull(writer);
            Debug.AssertIsNotNull(instance);
#endif

            // 优先采用自定义的Xml序列化
            IXmlSerialization xmlSerialization = instance as IXmlSerialization;
            if (xmlSerialization != null)
            {
                xmlSerialization.Serialize(kernel, serializer, this, writer, tagName, instance);
                return;
            }

            writer.WriteStartElement(tagName ?? type.Name);

            // 简单属性
            if (Properties.HasPlain)
            {
                IEnumerator<XmlProperty> plainEnumerator = Properties.GetPlainEnumerator();
                plainEnumerator.Reset();
                while (plainEnumerator.MoveNext())
                {
                    XmlProperty property = plainEnumerator.Current;

#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif

                    object propertyValue = property.GetValue(instance);

                    if (propertyValue == null || Equals(propertyValue, property.IgnoreValue)
                        || IsEmptyArray(property, propertyValue) || IsXmlIgnoreDynamic(propertyValue))
                    {
                        // 跳过空值，等于动态忽略值时跳过
                        continue;
                    }

                    try
                    {
                        // 动态忽略
                        // 属性上设置的忽略判断器
                        if (property.IgnoreDynamicPredictType != null)
                        {
                            if (kernel.CreateInstance<IXmlIgnoreDynamicPredict>(property.IgnoreDynamicPredictType).Predict(kernel, this, property, instance, propertyValue))
                            {
                                continue;
                            }
                        }

                        // 全局传入的忽略判断器
                        if (ignoreDynamicPredict != null && ignoreDynamicPredict.Predict(kernel, this, property, instance, propertyValue))
                        {
                            continue;
                        }

                        property.Serialize(kernel, serializer, writer, propertyValue);
                    }
                    catch (Exception ex)
                    {
                        throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_Serialize_PropertySerializeFailed, type, property.Name), ex);
                    }
                }
            }
            writer.WriteAttributeString(PROPERTY_TYPE_ID, idString);

            // 复杂属性
            if (Properties.HasElement)
            {
                IEnumerator<XmlProperty> complexEnumerator = Properties.GetElementEnumerator();
                complexEnumerator.Reset();
                while (complexEnumerator.MoveNext())
                {
                    XmlProperty property = complexEnumerator.Current;

#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif

                    object propertyValue = property.GetValue(instance);

                    if (propertyValue == null || Equals(propertyValue, property.IgnoreValue) || IsXmlIgnoreDynamic(propertyValue))
                    {
                        // 跳过空值，等于动态忽略值时跳过
                        continue;
                    }

                    try
                    {
                        // 动态忽略
                        if (property.IgnoreDynamicPredictType != null)
                        {
                            if (kernel.CreateInstance<IXmlIgnoreDynamicPredict>(property.IgnoreDynamicPredictType).Predict(kernel, this, property, instance, propertyValue))
                            {
                                continue;
                            }
                        }

                        // 传入忽略判断器
                        if (ignoreDynamicPredict != null && ignoreDynamicPredict.Predict(kernel, this, property, instance, propertyValue))
                        {
                            continue;
                        }

                        property.Serialize(kernel, serializer, writer, propertyValue);
                    }
                    catch(Exception ex)
                    {
                        throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_Serialize_PropertySerializeFailed, type, property.Name), ex);
                    }
                }
            }

            // 枚举属性
            if (Properties.HasEnumerable)
            {
                IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
                enumerableEnumerator.Reset();
                while (enumerableEnumerator.MoveNext())
                {
                    XmlEnumerableProperty property = enumerableEnumerator.Current;

#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif

                    object propertyValue = property.GetValue(instance);
                    try
                    {
                        if (IsXmlIgnoreDynamic(propertyValue))
                        {
                            continue;
                        }

                        // 动态忽略
                        if (property.IgnoreDynamicPredictType != null)
                        {
                            if (kernel.CreateInstance<IXmlIgnoreDynamicPredict>(property.IgnoreDynamicPredictType).Predict(kernel, this, property, instance, propertyValue))
                            {
                                continue;
                            }
                        }

                        // 传入忽略判断器
                        if (ignoreDynamicPredict != null && ignoreDynamicPredict.Predict(kernel, this, property, instance, propertyValue))
                        {
                            continue;
                        }

                        property.Serialize(kernel, serializer, writer, propertyValue);
                    }
                    catch (Exception ex)
                    {
                        throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_Serialize_PropertySerializeFailed, type, property.Name), ex);
                    }
                }
            }

            writer.WriteEndElement();
        }

        /// <summary>
        /// 是否为空数组
        /// </summary>
        /// <param name="xmlProperty"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        private static bool IsEmptyArray(XmlProperty xmlProperty, object propertyValue)
        {
            return xmlProperty.DataType.IsArray && ((Array)propertyValue).Length == 0;
        }

        /// <summary>
        /// 是否忽略
        /// </summary>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        private static bool IsXmlIgnoreDynamic(object propertyValue)
        {
            return propertyValue is IXmlIgnoreDynamic xmlIgnoreDynamic && xmlIgnoreDynamic.IsXmlIgnore;
        }

        #endregion

        #region 反序列化

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        public void Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
            InternalDeserialize(kernel, deserializer, reader, deserializeStack, instance, null);
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <param name="ignorePredict"></param>
        public void Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance, IXmlDeserializingIgnorePredict ignorePredict)
        {
            InternalDeserialize(kernel, deserializer, reader, deserializeStack, instance, ignorePredict);
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        internal void InternalDeserialize(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance)
        {
            InternalDeserialize(kernel, deserializer, reader, deserializeStack, instance, null);
        }

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="reader"></param>
        /// <param name="deserializeStack"></param>
        /// <param name="instance"></param>
        /// <param name="ignorePredict"></param>
        /// <returns></returns>
        internal void InternalDeserialize(Kernel kernel, XmlDeserializer deserializer, XmlReader reader, Stack<object> deserializeStack, object instance, IXmlDeserializingIgnorePredict ignorePredict)
        {
#if DEBUG
            Debug.AssertIsNotNull(deserializer);
            Debug.AssertIsNotNull(reader);
#endif

            // 优先采用自定义的反序列化
            IXmlSerialization xmlSerialization = instance as IXmlSerialization;
            if (xmlSerialization != null)
            {
                xmlSerialization.Deserialize(kernel, deserializer, this, reader, instance);
                return;
            }

            bool isEmptyElement = reader.IsEmptyElement;

            // 读取所有内嵌属性（简单属性）
            if (reader.MoveToFirstAttribute())
            {
                do
                {
                    XmlProperty xmlProperty;
                    if (!Properties.TryGet(reader.Name, out xmlProperty))
                    {
                        continue;
                    }

                    if (ignorePredict != null && ignorePredict.Predict(kernel, this, xmlProperty))
                    {
                        continue;
                    }

                    try
                    {
                        object value = kernel.Plain.Deserialize(xmlProperty.DataType, reader.Value);
                        xmlProperty.SetValue(instance, value);
                    }
                    catch(Exception ex)
                    {
                        string errorMessage = BuildExceptionMessage(kernel, reader, xmlProperty);
                        Logger.Error(errorMessage, ex, new StackTrace());
                        if (deserializer.Options.SkipError)
                        {
                            deserializer.RegisterException(new XmlException(errorMessage, ex));
                        }
                        else
                        {
                            throw new XmlException(errorMessage, ex);
                        }
                    }
                } while (reader.MoveToNextAttribute());
            }

            if (deserializer.Listener != null && deserializer.Listener.IsInvokeInbuiltPropertiesDeserialized)
            {
                deserializer.Listener.InbuiltPropertiesDeserialized(kernel, deserializer, reader, deserializeStack, instance);
            }

            // 读取其他属性
            if (isEmptyElement)
            {
                return;
            }

            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.EndElement)
                {
                    break;
                }

                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                XmlProperty xmlProperty;
                if (Properties.TryGet(reader.Name, out xmlProperty) && (ignorePredict == null || !ignorePredict.Predict(kernel, this, xmlProperty)))
                {
                    try
                    {
                        xmlProperty.Deserialize(kernel, deserializer, reader, deserializeStack, instance);
                    }
                    catch(Exception ex)
                    {
                        string errorMessage = BuildExceptionMessage(kernel, reader, xmlProperty);
                        Logger.Error(errorMessage, ex);
                        if (deserializer.Options.SkipError)
                        {
                            deserializer.RegisterException(new XmlException(errorMessage, ex));
                            InternalSkipNode(reader);
                        }
                        else
                        {
                            throw new XmlException(errorMessage, ex);
                        }
                    }
                }
                else
                {
                    // 继续读取，直到跳过这个无法识别的节点为止
                    InternalSkipNode(reader);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="reader"></param>
        /// <param name="xmlProperty"></param>
        /// <returns></returns>
        private static string BuildExceptionMessage(Kernel kernel, XmlReader reader, XmlProperty xmlProperty)
        {
            IXmlLineInfo lineInfo = reader as IXmlLineInfo;
            if (lineInfo?.HasLineInfo() == true)
            {
                return Formatter.String(Resources.Ex_Ea_Xml_XmlClass_InternalDeserialize_PropertyDeserializeFailed, xmlProperty.DataType, reader.Name, $"[{lineInfo.LineNumber},{lineInfo.LinePosition}]");
            }
            else
            {
                return Formatter.String(Resources.Ex_Ea_Xml_XmlClass_InternalDeserialize_PropertyDeserializeFailed, xmlProperty.DataType, reader.Name, "[-,-]");
            }
        }

        #endregion

        #region 克隆

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        internal void InternalClone(Kernel kernel, XmlCloner cloner, object source, object target)
        {
            IXmlCloningListener listener = cloner.Listener;

            IXmlSerialization xmlSerialization = source as IXmlSerialization;
            if (xmlSerialization != null)
            {
                xmlSerialization.Clone(kernel, cloner, this, target);
                return;
            }

            // 简单属性
            if (properties.HasPlain)
            {
                IEnumerator<XmlProperty> plainEnumerator = Properties.GetPlainEnumerator();
                plainEnumerator.Reset();
                while (plainEnumerator.MoveNext())
                {
                    XmlProperty property = plainEnumerator.Current;
#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif
                    property.Clone(kernel, cloner, source, target);
                }
            }

            // 复杂属性
            if (Properties.HasElement)
            {
                IEnumerator<XmlProperty> complexEnumerator = Properties.GetElementEnumerator();
                complexEnumerator.Reset();
                while (complexEnumerator.MoveNext())
                {
                    XmlProperty property = complexEnumerator.Current;
#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif
                    property.Clone(kernel, cloner, source, target);
                }
            }

            // 枚举属性
            if (Properties.HasEnumerable)
            {
                IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
                enumerableEnumerator.Reset();
                while (enumerableEnumerator.MoveNext())
                {
                    XmlEnumerableProperty property = enumerableEnumerator.Current;
#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif
                    property.Clone(kernel, cloner, source, target);
                }
            }

            // 调用自定义的克隆处理
            IXmlCloneable xmlCloneable = target as IXmlCloneable;
            if (xmlCloneable != null)
            {
                xmlCloneable.Clone(kernel, cloner, source);
            }

            if (listener != null && listener.IsInvokeCloned)
            {
                listener.Cloned(kernel, cloner, source, target);
            }
        }

        #endregion

        #region JSON序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        public void WriteTypeId(JsonSerializer serializer, JsonDictionary json)
        {
            ArgumentValidation.CheckNull("serializer", serializer);
            ArgumentValidation.CheckNull("json", json);
            if (serializer.IgnoreTypeId)
            {
                return;
            }
            json.Add(PROPERTY_TYPE_ID, idString);
        }

        /// <summary>
        /// JSON序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        public void Serialize(Kernel kernel, JsonSerializer serializer, JsonDictionary json, object instance)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            ArgumentValidation.CheckNull("serializer", serializer);
            ArgumentValidation.CheckNull("json", json);
            ArgumentValidation.CheckNull("instance", instance);
            InternalSerialize(kernel, serializer, json, instance);
        }

        /// <summary>
        /// JSON序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal void InternalSerialize(Kernel kernel, JsonSerializer serializer, JsonObject json, object instance)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(serializer);
            Debug.AssertIsNotNull(json);
            Debug.AssertIsNotNull(instance);
#endif

            // 优先采用自定义的序列化接口
            IXmlSerialization xmlSerialization = instance as IXmlSerialization;
            if (xmlSerialization != null)
            {
                xmlSerialization.Serialize(kernel, serializer, this, json, instance);
                if (!serializer.IgnoreTypeId && json is JsonDictionary)
                {
                    json.As<JsonDictionary>().Set(PROPERTY_TYPE_ID, idString);
                }
                return;
            }

            JsonDictionary jsonDictionary = json.As<JsonDictionary>();

            // 简单属性
            if (Properties.HasPlain)
            {
                IEnumerator<XmlProperty> plainEnumerator = Properties.GetPlainEnumerator();
                plainEnumerator.Reset();
                while (plainEnumerator.MoveNext())
                {
                    XmlProperty property = plainEnumerator.Current;

#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif

                    object propertyValue = property.GetValue(instance);

                    if (propertyValue == null || Equals(propertyValue, property.IgnoreValue) || IsXmlIgnoreDynamic(propertyValue))
                    {
                        // 跳过空值，等于动态忽略值时跳过
                        continue;
                    }

                    try
                    {
                        // 动态忽略
                        if (property.IgnoreDynamicPredictType != null)
                        {
                            if (kernel.CreateInstance<IXmlIgnoreDynamicPredict>(property.IgnoreDynamicPredictType).Predict(kernel, this, property, instance, propertyValue))
                            {
                                continue;
                            }
                        }

                        property.Serialize(kernel, serializer, jsonDictionary, propertyValue);
                    }
                    catch (Exception ex)
                    {
                        throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_Serialize_PropertySerializeFailed, type, property.Name), ex);
                    }
                }
            }

            // 复杂属性
            if (Properties.HasElement)
            {
                IEnumerator<XmlProperty> complexEnumerator = Properties.GetElementEnumerator();
                complexEnumerator.Reset();
                while (complexEnumerator.MoveNext())
                {
                    XmlProperty property = complexEnumerator.Current;

#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif

                    object propertyValue = property.GetValue(instance);

                    if (propertyValue == null || Equals(propertyValue, property.IgnoreValue) || IsXmlIgnoreDynamic(propertyValue))
                    {
                        // 跳过空值，等于动态忽略值时跳过
                        continue;
                    }

                    try
                    {
                        // 动态忽略
                        if (property.IgnoreDynamicPredictType != null)
                        {
                            if (kernel.CreateInstance<IXmlIgnoreDynamicPredict>(property.IgnoreDynamicPredictType).Predict(kernel, this, property, instance, propertyValue))
                            {
                                continue;
                            }
                        }

                        property.Serialize(kernel, serializer, jsonDictionary, propertyValue);
                    }
                    catch (Exception ex)
                    {
                        throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_Serialize_PropertySerializeFailed, type, property.Name), ex);
                    }
                }
            }

            // 枚举属性
            if (Properties.HasEnumerable)
            {
                IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
                enumerableEnumerator.Reset();
                while (enumerableEnumerator.MoveNext())
                {
                    XmlEnumerableProperty property = enumerableEnumerator.Current;

#if DEBUG
                    Debug.AssertIsNotNull(property);
                    if (property == null)
                    {
                        continue;
                    }
#endif

                    object propertyValue = property.GetValue(instance);
                    try
                    {
                        // 动态忽略
                        if (property.IgnoreDynamicPredictType != null)
                        {
                            if (kernel.CreateInstance<IXmlIgnoreDynamicPredict>(property.IgnoreDynamicPredictType).Predict(kernel, this, property, instance, propertyValue))
                            {
                                continue;
                            }
                        }

                        property.Serialize(kernel, serializer, jsonDictionary, propertyValue);
                    }
                    catch (Exception ex)
                    {
                        throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_Serialize_PropertySerializeFailed, type, property.Name), ex);
                    }
                }
            }

            if (serializer.EnableComment)
            {
                string typeDisplayName = kernel.Resource.GetString(Type);
                jsonDictionary.Add("?" + PROPERTY_TYPE_ID, String.Format("类型标识 {{Comb}} {0} {1}", Type.FullName, typeDisplayName));
            }
            if (!serializer.IgnoreTypeId)
            {
                jsonDictionary.Add(PROPERTY_TYPE_ID, idString);
            }
        }

        #endregion

        #region JSON 反序列化

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        internal void InternalDeserialize(Kernel kernel, JsonDeserializer deserializer, JsonObject json, object instance)
        {
#if DEBUG
            Debug.AssertIsNotNull(deserializer);
            Debug.AssertIsNotNull(json);
#endif

            // 优先采用自定义的反序列化
            IXmlSerialization xmlSerialization = instance as IXmlSerialization;
            if (xmlSerialization != null)
            {
                xmlSerialization.Deserialize(kernel, deserializer, this, json);
                return;
            }

            foreach(KeyValuePair<string, JsonObject> kvp in json.As<JsonDictionary>())
            {
                XmlProperty xmlProperty;
                if (!Properties.TryGet(kvp.Key, out xmlProperty))
                {
                    continue;
                }

                try
                {
                    xmlProperty.Deserialize(kernel, deserializer, kvp.Value, instance);
                }
                catch (Exception ex)
                {
                    if (deserializer.SkipError)
                    {
                        deserializer.RegisterException(new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlClass_InternalDeserialize_PropertyDeserializeFailed, xmlProperty.DataType, xmlProperty.Name), ex));
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            if (deserializer.Listener != null && deserializer.Listener.IsInvokePropertiesDeserialized)
            {
                deserializer.Listener.PropertiesDeserialized(kernel, deserializer, json.As<JsonDictionary>(), instance);
            }
        }

        #endregion

        #region 装填范例数据

        /// <summary>
        /// 装填范例数据
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        public void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(xmlClassPool), xmlClassPool);
            ArgumentValidation.CheckNull(nameof(target), target);
            InternalFillSample(kernel, xmlClassPool, target);
        }

        /// <summary>
        /// 装填范例数据
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        internal void InternalFillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            if (target is IXmlSerialization)
            {
                ((IXmlSerialization)target).FillSample(kernel, xmlClassPool, target);
                return;
            }

            // 简单属性
            if (properties.HasPlain)
            {
                IEnumerator<XmlProperty> plainEnumerator = Properties.GetPlainEnumerator();
                plainEnumerator.Reset();
                while (plainEnumerator.MoveNext())
                {
                    XmlProperty property = plainEnumerator.Current;
                    property.FillSample(kernel, xmlClassPool, target);
                }
            }

            // 复杂属性
            if (Properties.HasElement)
            {
                IEnumerator<XmlProperty> complexEnumerator = Properties.GetElementEnumerator();
                complexEnumerator.Reset();
                while (complexEnumerator.MoveNext())
                {
                    XmlProperty property = complexEnumerator.Current;
                    property.FillSample(kernel, xmlClassPool, target);
                }
            }

            // 可枚举属性
            if (Properties.HasEnumerable)
            {
                IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
                enumerableEnumerator.Reset();
                while (enumerableEnumerator.MoveNext())
                {
                    XmlEnumerableProperty property = enumerableEnumerator.Current;
                    property.FillSample(kernel, xmlClassPool, target);
                }
            }
        }

        #endregion

        #region 深度优先遍历所有可XML序列化的属性

        /// <summary>
        /// 深度优先遍历所有可高级序列化的属性
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <param name="handler"></param>
        public static void Recursive(Kernel kernel, object instance, Action<Kernel, XmlClass, object> handler)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            ArgumentValidation.CheckNull(nameof(handler), handler);
            XmlClassPool xmlClassPool = GetPool(kernel);
            xmlClassPool.Get(instance.GetType()).Recursive(kernel, xmlClassPool, instance, handler);
        }

        /// <summary>
        /// 深度优先遍历所有可XML序列化的属性
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="pool"></param>
        /// <param name="instance"></param>
        /// <param name="handler"></param>
        private void Recursive(Kernel kernel, XmlClassPool pool, object instance, Action<Kernel, XmlClass, object> handler)
        {
            handler(kernel, this, instance);

            IEnumerator<XmlProperty> elementEnumerator = Properties.GetElementEnumerator();
            elementEnumerator.Reset();
            while (elementEnumerator.MoveNext())
            {
                XmlProperty xmlProperty = elementEnumerator.Current;
                XmlClass propertyXmlClass;
                if (pool.TryGet(xmlProperty.DataType, out propertyXmlClass))
                {
                    // 高级属性
                    object propertyValue = xmlProperty.GetValue(instance);
                    if(propertyValue != null)
                    {
                        ISecondaryMetaModelEnumerable smme = propertyValue as ISecondaryMetaModelEnumerable;
                        if (smme != null)
                        {
                            foreach (object item in smme)
                            {
                                XmlClass itemXmlClass;
                                if (pool.TryGet(item.GetType(), out itemXmlClass))
                                {
                                    itemXmlClass.Recursive(kernel, pool, item, handler);
                                }
                            }
                        }
                        else
                        {
                            propertyXmlClass.Recursive(kernel, pool, propertyValue, handler);
                        }
                    }
                }
            }

            IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
            enumerableEnumerator.Reset();
            while (enumerableEnumerator.MoveNext())
            {
                XmlEnumerableProperty enumerableProperty = enumerableEnumerator.Current;
                IXmlEnumerable enumerable = (IXmlEnumerable)enumerableProperty.GetValue(instance);
                foreach (object item in enumerable)
                {
                    XmlClass itemXmlClass;
                    if (pool.TryGet(item.GetType(), out itemXmlClass))
                    {
                        itemXmlClass.Recursive(kernel, pool, item, handler);
                    }
                }
            }
        }

        /// <summary>
        /// 深度优先遍历所有可高级序列化的属性
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <param name="handler">遍历执行函数，返回值为真时继续向下遍历，为假时停止向下遍历</param>
        public static void Recursive(Kernel kernel, object instance, Func<Kernel, XmlClass, object, bool> handler)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            ArgumentValidation.CheckNull(nameof(handler), handler);
            XmlClassPool xmlClassPool = GetPool(kernel);
            xmlClassPool.Get(instance.GetType()).Recursive(kernel, xmlClassPool, instance, handler);
        }

        /// <summary>
        /// 深度优先遍历所有可XML序列化的属性
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="pool"></param>
        /// <param name="instance"></param>
        /// <param name="handler">遍历执行函数，返回值为真时继续向下遍历，为假时停止向下遍历</param>
        private void Recursive(Kernel kernel, XmlClassPool pool, object instance, Func<Kernel, XmlClass, object, bool> handler)
        {
            if (!handler(kernel, this, instance))
            {
                // 返回值为假，不需要继续向下遍历
                return;
            }

            IEnumerator<XmlProperty> elementEnumerator = Properties.GetElementEnumerator();
            elementEnumerator.Reset();
            while (elementEnumerator.MoveNext())
            {
                XmlProperty xmlProperty = elementEnumerator.Current;
                XmlClass propertyXmlClass;
                if (pool.TryGet(xmlProperty.DataType, out propertyXmlClass))
                {
                    // 高级属性
                    object propertyValue = xmlProperty.GetValue(instance);
                    if (propertyValue != null)
                    {
                        ISecondaryMetaModelEnumerable smme = propertyValue as ISecondaryMetaModelEnumerable;
                        if (smme != null)
                        {
                            foreach (object item in smme)
                            {
                                XmlClass itemXmlClass;
                                if (pool.TryGet(item.GetType(), out itemXmlClass))
                                {
                                    itemXmlClass.Recursive(kernel, pool, item, handler);
                                }
                            }
                        }
                        else
                        {
                            propertyXmlClass.Recursive(kernel, pool, propertyValue, handler);
                        }
                    }
                }
            }

            IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
            enumerableEnumerator.Reset();
            while (enumerableEnumerator.MoveNext())
            {
                XmlEnumerableProperty enumerableProperty = enumerableEnumerator.Current;
                IXmlEnumerable enumerable = (IXmlEnumerable)enumerableProperty.GetValue(instance);
                foreach (object item in enumerable)
                {
                    XmlClass itemXmlClass;
                    if (pool.TryGet(item.GetType(), out itemXmlClass))
                    {
                        itemXmlClass.Recursive(kernel, pool, item, handler);
                    }
                }
            }
        }

        #endregion

        #region 深度优先遍历所有可Xml序列化的属性

        /// <summary>
        /// 深度优先遍历所有可高级序列化的属性
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        /// <param name="handler"></param>
        public static void Recursive(Kernel kernel, Type type, Action<Kernel, XmlClass> handler)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            ArgumentValidation.CheckNull("type", type);
            ArgumentValidation.CheckNull("handler", handler);
            XmlClassPool xmlClassPool = GetPool(kernel);
            xmlClassPool.Get(type).Recursive(kernel, xmlClassPool, new HashSet<Type>(), handler);
        }

        /// <summary>
        /// 深度优先遍历所有可XML序列化的属性
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="pool"></param>
        /// <param name="recursived"></param>
        /// <param name="handler"></param>
        private void Recursive(Kernel kernel, XmlClassPool pool, HashSet<Type> recursived, Action<Kernel, XmlClass> handler)
        {
            if (recursived.Contains(Type))
            {
                return;
            }

            handler(kernel, this);
            recursived.Add(Type);

            IEnumerator<XmlProperty> elementEnumerator = Properties.GetElementEnumerator();
            elementEnumerator.Reset();
            while (elementEnumerator.MoveNext())
            {
                XmlProperty xmlProperty = elementEnumerator.Current;
                XmlClass propertyXmlClass;
                // ReSharper disable PossibleNullReferenceException
                if (pool.TryGet(xmlProperty.DataType, out propertyXmlClass))
                // ReSharper restore PossibleNullReferenceException
                {
                    propertyXmlClass.Recursive(kernel, pool, recursived, handler);
                }
            }

            IEnumerator<XmlEnumerableProperty> enumerableEnumerator = Properties.GetEnumerableEnumerator();
            enumerableEnumerator.Reset();
            while (enumerableEnumerator.MoveNext())
            {
                XmlEnumerableProperty enumerableProperty = enumerableEnumerator.Current;
#if DEBUG
                Debug.AssertIsNotNull(enumerableProperty);
                if (enumerableProperty == null)
                {
                    continue;
                }
#endif
                if (enumerableProperty.ItemType != null)
                {
                    XmlClass itemXmlClass;
                    if (pool.TryGet(enumerableProperty.ItemType, out itemXmlClass))
                    {
                        itemXmlClass.Recursive(kernel, pool, recursived, handler);
                    }
                }
                else
                {
                    foreach(Type itemType in enumerableProperty.ItemTypes)
                    {
                        XmlClass itemXmlClass;
                        if (pool.TryGet(itemType, out itemXmlClass))
                        {
                            itemXmlClass.Recursive(kernel, pool, recursived, handler);
                        }
                    }
                }
            }
        }

        #endregion

        #region 工具方法 - 跳过当前节点

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        public static void SkipNode(XmlReader reader)
        {
            ArgumentValidation.CheckNull("reader", reader);
            InternalSkipNode(reader);
        }

        /// <summary>
        /// 读取，直到跳过当前节点
        /// </summary>
        /// <param name="reader"></param>
        internal static void InternalSkipNode(XmlReader reader)
        {
#if DEBUG
            Debug.AssertIsNotNull(reader);
#endif

            if (reader.IsEmptyElement)
            {
                return;
            }

            int level = 1;
            while (level > 0 && reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && !reader.IsEmptyElement)
                {
                    level++;
                }
                else if (reader.NodeType == XmlNodeType.EndElement)
                {
                    level--;
                }
            }
        }

        #endregion

        #region 池

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static XmlClassPool GetPool(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<XmlClassPool>(delegate { return XmlClassPool.CreatePool(kernel); });
        }

        #endregion
    }
}