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
using System.Reflection;
using System.Xml;
using Ea.Json;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlEnumerableProperty : XmlProperty
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IXmlEnumerableIgnoreDynamicPredict ignoreDynamicPredict;
        private readonly Type enumerableItemType;
        private readonly bool itemTypeAllowDerived;
        private readonly XmlEnumerableTypeCollection enumerableItemTypes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="enumerableItemType"></param>
        /// <param name="ignoreDynamicPredict"></param>
        /// <param name="itemTypeAllowDerived">成员类型是否允许派生类型（XmlEnumerableAttribute 的 Inherit=false 时为 false，List&lt;T&gt; 时为 true）</param>
        internal XmlEnumerableProperty(XmlClass xmlClass, PropertyInfo propertyInfo, Type enumerableItemType, IXmlEnumerableIgnoreDynamicPredict ignoreDynamicPredict, bool itemTypeAllowDerived)
            : base(xmlClass, propertyInfo, false)
        {
            this.enumerableItemType = enumerableItemType;
            this.itemTypeAllowDerived = itemTypeAllowDerived;
            this.ignoreDynamicPredict = ignoreDynamicPredict;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="enumerableItemTypes"></param>
        /// <param name="ignoreDynamicPredict"></param>
        internal XmlEnumerableProperty(Kernel kernel, XmlClass xmlClass, PropertyInfo propertyInfo, Type[] enumerableItemTypes, IXmlEnumerableIgnoreDynamicPredict ignoreDynamicPredict)
            : base(xmlClass, propertyInfo, false)
        {
            this.enumerableItemTypes = new XmlEnumerableTypeCollection(kernel, enumerableItemTypes);
            this.ignoreDynamicPredict = ignoreDynamicPredict;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ItemType
        {
            get { return enumerableItemType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlEnumerableTypeCollection ItemTypes
        {
            get { return enumerableItemTypes; }
        }

        #region XML序列化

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

            bool first = true;
            foreach (object member in (IEnumerable) instance)
            {
                // 忽略符合动态条件的项
                if (ignoreDynamicPredict != null && ignoreDynamicPredict.Predict(kernel, XmlClass, this, instance, member))
                {
                    continue;
                }

                if (first)
                {
                    // 写入根标签（所有项目的根标签，而不是项目标签）
                    writer.WriteStartElement(Name);
                    first = false;
                }

                XmlClass memberXmlClass;
                if (serializer.ClassPool.TryGet(member.GetType(), out memberXmlClass))
                {
                    if (listener != null && listener.IsInvokeCustomSerializing)
                    {
                        listener.CustomSerialize(kernel, serializer, memberXmlClass, writer, null, member);
                    }
                    else
                    {
                        memberXmlClass.InternalSerialize(kernel, serializer, writer, null, member);
                    }
                }
                else
                {
                    // 简单类型
                    writer.WriteElementString(enumerableItemType.Name, kernel.Plain.Serialize(member));
                }
            }

            if (!first)
            {
                writer.WriteEndElement();
            }
        }

        #endregion

        #region JSON序列化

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

            JsonArray jsonArray = new JsonArray();
            AddJsonComment(kernel, serializer, json);
            json.Add(Name, jsonArray);
            foreach (object member in (IEnumerable)instance)
            {
                // 忽略符合动态条件的项
                if (ignoreDynamicPredict != null && ignoreDynamicPredict.Predict(kernel, XmlClass, this, instance, member))
                {
                    continue;
                }

                XmlClass memberXmlClass;
                if (serializer.ClassPool.TryGet(member.GetType(), out memberXmlClass))
                {
                    JsonObject memberJson = new JsonObject();
                    jsonArray.Add(memberJson);
                    if (listener != null && listener.IsInvokeCustomSerializing)
                    {
                        listener.CustomSerialize(kernel, serializer, memberXmlClass, memberJson, member);
                    }
                    else
                    {
                        memberXmlClass.InternalSerialize(kernel, serializer, memberJson, member);
                    }
                }
                else
                {
                    // 简单类型
                    jsonArray.Add(kernel.Plain.Serialize(member));
                }
            }

            if (jsonArray.Count == 0)
            {
                json.Remove(Name);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        protected override string GetTypeName(Kernel kernel)
        {
            if (ItemType != null)
            {
                return base.GetTypeName(kernel);
            }
            else
            {
                List<string> list = new List<string>();
                foreach (Type itemType in ItemTypes)
                {
                    list.Add(itemType.Name);
                }
                return String.Format("{{{0}[]}}", CUtil.Join(list, "/"));
            }
        }

        #endregion

        #region XML反序列化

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
            if (reader.IsEmptyElement)
            {
                return;
            }

            IXmlDeserializingListener listener = deserializer.Listener;
            object propertyInstance = GetValue(instance);
            deserializeStack.Push(instance);

            // 逐一读取每个成员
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

                try
                {
                    Type itemType = GetEnumerableItemType(kernel, reader, deserializer);
                    XmlClass itemXmlClass;
                    if (deserializer.ClassPool.TryGet(itemType, out itemXmlClass))
                    {
                        object enumerableItemInstance = kernel.CreateInstance(itemType);
                        deserializeStack.Push(propertyInstance);
                        if (listener == null)
                        {
                            itemXmlClass.InternalDeserialize(kernel, deserializer, reader, deserializeStack, enumerableItemInstance);
                        }
                        else
                        {
                            if (listener.IsInvokeCustomDeserializing)
                            {
                                listener.CustomDeserialize(kernel, deserializer, itemXmlClass, reader, deserializeStack, enumerableItemInstance);
                            }
                            else
                            {
                                if (listener.IsInvokeObjectCreated)
                                {
                                    listener.ObjectCreated(kernel, deserializer, reader, deserializeStack, enumerableItemInstance);
                                }
                                itemXmlClass.InternalDeserialize(kernel, deserializer, reader, deserializeStack, enumerableItemInstance);
                            }
                        }
                        AddItem(propertyInstance, enumerableItemInstance);
                        deserializeStack.Pop();
                    }
                    else
                    {
                        // 简单类型
                        object enumerableItemInstance =  kernel.Plain.Deserialize(itemType, reader.ReadElementContentAsString());
                        AddItem(propertyInstance, enumerableItemInstance);
                    }
                }
                catch (Exception ex)
                {
                    string errorMessage = Formatter.String(Resources.Ex_Ea_Xml_XmlEnumerableProperty_ItemDeserializeFailed, instance.GetType(), Name, reader.Name);
                    Logger.Error(errorMessage, ex);
                    if (deserializer.Options.SkipError)
                    {
                        deserializer.RegisterException(new XmlException(errorMessage, ex));
                        XmlClass.InternalSkipNode(reader);
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            if (listener != null && listener.IsInvokeEnumerablePropertyDeserialized)
            {
                listener.EnumerablePropertyDeserialized(kernel, deserializer, this, reader, deserializeStack, instance, propertyInstance);
            }
            deserializeStack.Pop();
        }

        #endregion

        #region JSON反序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal override void Deserialize(Kernel kernel, JsonDeserializer deserializer, JsonNode json, object instance)
        {
            JsonArray jsonArray = json.AsArray();

            if (jsonArray.Count == 0)
            {
                return;
            }

            // 逐一读取每个成员
            object propertyInstance = GetValue(instance);
            foreach(JsonNode memberJson in jsonArray)
            {
                try
                {
                    Type itemType = GetEnumerableItemType(kernel, memberJson);
                    object enumerableItemInstance;
                    if (kernel.Plain.IsSerializable(itemType) && memberJson is JsonValue memberJsonValue)
                    {
                        enumerableItemInstance = kernel.Plain.Deserialize(itemType, memberJsonValue.Value.ToString());
                    }
                    else
                    {
                        enumerableItemInstance = kernel.CreateInstance(itemType);
                        XmlClass itemXmlClass = deserializer.ClassPool.Get(itemType);
                        itemXmlClass.InternalDeserialize(kernel, deserializer, memberJson, enumerableItemInstance);
                    }
                    AddItem(propertyInstance, enumerableItemInstance);
                }
                catch (Exception ex)
                {
                    if (deserializer.SkipError)
                    {
                        deserializer.RegisterException(new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlEnumerableProperty_ItemDeserializeFailed, instance.GetType(), Name, memberJson.ToJsonString()), ex));
                    }
                    else
                    {
                        throw;
                    }
                }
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
        internal override void Clone(Kernel kernel, XmlCloner cloner, object source, object target)
        {
            object sourceEnumerable = GetValue(source);
            object targetEnumerable = GetValue(target);
            XmlClassPool classPool = cloner.ClassPool;
            foreach (object sourceItem in (IEnumerable) sourceEnumerable)
            {
                // 忽略符合动态条件的项
                if (ignoreDynamicPredict != null && ignoreDynamicPredict.Predict(kernel, XmlClass, this, source, sourceItem))
                {
                    continue;
                }

                Type itemType = sourceItem.GetType();
                object targetItem = kernel.CreateInstance(itemType);
                classPool.Get(itemType).InternalClone(kernel, cloner, sourceItem, targetItem);

                AddItem(targetEnumerable, targetItem);
            }
        }

        #endregion

        #region 装填范例数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        internal override void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            object propertyInstance = GetValue(target);

            if (ItemType != null)
            {
                for (int i = 0; i < 2; i++)
                {
                    CreateItemAndAddTo(kernel, xmlClassPool, propertyInstance, ItemType);
                }
            }
            else
            {
                foreach (Type itemType in ItemTypes.Types)
                {
                    CreateItemAndAddTo(kernel, xmlClassPool, propertyInstance, itemType);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="propertyInstance"></param>
        /// <param name="itemType"></param>
        private void CreateItemAndAddTo(Kernel kernel, XmlClassPool xmlClassPool, object propertyInstance, Type itemType)
        {
            XmlClass itemXmlClass = xmlClassPool.Get(itemType);
            object itemInstance = kernel.CreateInstance(itemType);
            itemXmlClass.InternalFillSample(kernel, xmlClassPool, itemInstance);

            AddItem(propertyInstance, itemInstance);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyInstance"></param>
        /// <param name="itemInstance"></param>
        private void AddItem(object propertyInstance, object itemInstance)
        {
            if (propertyInstance is IXmlEnumerable xmlEnumerable)
            {
                xmlEnumerable.Add(itemInstance);
            }
            else
            {
                MethodInfo methodInfo = PropertyInfo.PropertyType.GetMethod(nameof(List<string>.Add));
                methodInfo.Invoke(propertyInstance, new object[] { itemInstance });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="reader"></param>
        /// <param name="deserializer"></param>
        /// <returns></returns>
        private Type GetEnumerableItemType(Kernel kernel, XmlReader reader, XmlDeserializer deserializer)
        {
            if (enumerableItemType == null)
            {
                return enumerableItemTypes.Get(kernel, reader);
            }

            // 简单类型（可 Plain 序列化）不参与 type-id/名称解析
            if (kernel.Plain.IsSerializable(enumerableItemType))
            {
                return enumerableItemType;
            }

            XmlClass itemXmlClass;
            if (XmlTypeResolver.TryResolve(deserializer.ClassPool,
                                           reader.GetAttribute(XmlClass.PROPERTY_TYPE_ID),
                                           reader.Name,
                                           enumerableItemType,
                                           itemTypeAllowDerived,
                                           out itemXmlClass))
            {
                return itemXmlClass.Type;
            }

            // type-id 与元素名都无法在候选范围内定位时，退回声明类型（非抽象）
            if (!enumerableItemType.IsAbstract)
            {
                return enumerableItemType;
            }

            throw new XmlException(String.Format("无法分析Xml标签{0}的反序列化类型", reader.Name));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        private Type GetEnumerableItemType(Kernel kernel, JsonNode json)
        {
            return enumerableItemType ?? enumerableItemTypes.Get(kernel, json.AsObject());
        }
    }
}