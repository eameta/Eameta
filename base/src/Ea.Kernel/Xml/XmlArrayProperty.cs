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
    public sealed class XmlArrayProperty : XmlProperty
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="enumerableItemType"></param>
        /// <param name="ignoreDynamicPredict"></param>
        internal XmlArrayProperty(XmlClass xmlClass, PropertyInfo propertyInfo, Type enumerableItemType, IXmlEnumerableIgnoreDynamicPredict ignoreDynamicPredict)
            : base(xmlClass, propertyInfo, false)
        {
            ItemType = enumerableItemType;
            IgnoreDynamicPredict = ignoreDynamicPredict;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="enumerableItemTypes"></param>
        /// <param name="ignoreDynamicPredict"></param>
        internal XmlArrayProperty(Kernel kernel, XmlClass xmlClass, PropertyInfo propertyInfo, Type[] enumerableItemTypes, IXmlEnumerableIgnoreDynamicPredict ignoreDynamicPredict)
            : base(xmlClass, propertyInfo, false)
        {
            ItemTypes = new XmlEnumerableTypeCollection(kernel, enumerableItemTypes);
            IgnoreDynamicPredict = ignoreDynamicPredict;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type ItemType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public XmlEnumerableTypeCollection ItemTypes
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IXmlEnumerableIgnoreDynamicPredict IgnoreDynamicPredict
        {
            get;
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
                if (IgnoreDynamicPredict != null && IgnoreDynamicPredict.Predict(kernel, XmlClass, this, instance, member))
                {
                    continue;
                }

                if (first)
                {
                    // 写入根标签（所有项目的根标签，而不是项目标签）
                    writer.WriteStartElement(Name);
                    first = false;
                }

                XmlClass memberXmlClass = serializer.ClassPool.Get(member.GetType());
                if (listener != null && listener.IsInvokeCustomSerializing)
                {
                    listener.CustomSerialize(kernel, serializer, memberXmlClass, writer, null, member);
                }
                else
                {
                    memberXmlClass.InternalSerialize(kernel, serializer, writer, null, member);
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
                if (IgnoreDynamicPredict != null && IgnoreDynamicPredict.Predict(kernel, XmlClass, this, instance, member))
                {
                    continue;
                }

                XmlClass memberXmlClass = serializer.ClassPool.Get(member.GetType());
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
                foreach(Type itemType in ItemTypes)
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

            ArrayList arrayList = new ArrayList();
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
                    Type itemType = GetArrayItemType(kernel, reader, deserializer);
                    object enumerableItemInstance = kernel.CreateInstance(itemType);
                    deserializeStack.Push(propertyInstance);
                    XmlClass itemXmlClass = deserializer.ClassPool.Get(itemType);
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
                    arrayList.Add(enumerableItemInstance);
                    deserializeStack.Pop();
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
            SetValue(instance, arrayList.ToArray(DataType.GetElementType()));

            if (listener != null && listener.IsInvokeEnumerablePropertyDeserialized)
            {
                //listener.EnumerablePropertyDeserialized(kernel, deserializer, this, reader, deserializeStack, instance, propertyInstance);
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
            Array propertyInstance = Array.CreateInstance(DataType.GetElementType(), jsonArray.Count);
            SetValue(instance, propertyInstance);
            int index = 0;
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
                    propertyInstance.SetValue(enumerableItemInstance, index++);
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
            Array sourceArray = (Array)GetValue(source);
            if (sourceArray == null)
            {
                return;
            }
            Array targetArray = (Array)sourceArray.Clone();
            XmlClassPool classPool = cloner.ClassPool;
            for(int i = 0; i < targetArray.Length; i++)
            {
                object sourceItem = targetArray.GetValue(i);
                Type itemType = sourceItem.GetType();
                object targetItem = kernel.CreateInstance(itemType);
                classPool.Get(itemType).InternalClone(kernel, cloner, sourceItem, targetItem);
                targetArray.SetValue(targetItem, i);
            }
        }

        #endregion

        #region 填充范例数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        internal override void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            ArrayList arrayList = new ArrayList(2);
            if (ItemType != null)
            {
                for (int i = 0; i < 2; i++)
                {
                    arrayList.Add(CreateItem(kernel, xmlClassPool, ItemType));
                }
            }
            else
            {
                foreach(Type itemType in ItemTypes.Types)
                {
                    arrayList.Add(CreateItem(kernel, xmlClassPool, itemType));
                }
            }

            SetValue(target, arrayList.ToArray(DataType.GetElementType()));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="itemType"></param>
        /// <returns></returns>
        private object CreateItem(Kernel kernel, XmlClassPool xmlClassPool, Type itemType)
        {
            XmlClass itemXmlClass = xmlClassPool.Get(itemType);
            object itemInstance = kernel.CreateInstance(itemType);
            itemXmlClass.InternalFillSample(kernel, xmlClassPool, itemInstance);
            return itemInstance;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="reader"></param>
        /// <param name="deserializer"></param>
        /// <returns></returns>
        private Type GetArrayItemType(Kernel kernel, XmlReader reader, XmlDeserializer deserializer)
        {
            if (ItemType == null)
            {
                return ItemTypes.Get(kernel, reader);
            }

            // 简单类型（可 Plain 序列化）不参与 type-id/名称解析
            if (kernel.Plain.IsSerializable(ItemType))
            {
                return ItemType;
            }

            XmlClass itemXmlClass;
            if (XmlTypeResolver.TryResolve(deserializer.ClassPool,
                                           reader.GetAttribute(XmlClass.PROPERTY_TYPE_ID),
                                           reader.Name,
                                           ItemType,
                                           !ItemType.IsSealed,
                                           out itemXmlClass))
            {
                return itemXmlClass.Type;
            }

            // type-id 与元素名都无法在候选范围内定位时，退回声明类型（非抽象）
            if (!ItemType.IsAbstract)
            {
                return ItemType;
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
            return ItemType ?? ItemTypes.Get(kernel, json.AsObject());
        }
    }
}