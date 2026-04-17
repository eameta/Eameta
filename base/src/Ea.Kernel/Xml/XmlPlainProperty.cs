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

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlPlainProperty : XmlProperty
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="isNullable"></param>
        internal XmlPlainProperty(XmlClass xmlClass, PropertyInfo propertyInfo, bool isNullable)
            : base(xmlClass, propertyInfo, isNullable)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="writer"></param>
        /// <param name="instance"></param>
        internal override void Serialize(Kernel kernel, XmlSerializer serializer, XmlWriter writer, object instance)
        {
            if (instance != null)
            {
                writer.WriteAttributeString(Name, kernel.Plain.Serialize(instance));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal override void Serialize(Kernel kernel, JsonSerializer serializer, JsonDictionary json, object instance)
        {
            if (instance == null)
            {
                return;
            }

            AddJsonComment(kernel, serializer, json);
            if (DataType.IsArray)
            {
                JsonArray jsonArray = new JsonArray();
                if (JsonValue.IsSupport(DataType.GetElementType()))
                {
                    foreach (object item in (Array)instance)
                    {
                        jsonArray.Add(item);
                    }
                }
                else
                {
                    foreach (object item in (Array)instance)
                    {
                        jsonArray.Add(kernel.Plain.Serialize(item));
                    }
                }
                json.Add(Name, jsonArray);
            }
            else
            {
                if (JsonValue.IsSupport(DataType))
                {
                    json.Add(Name, instance);
                }
                else
                {
                    json.Add(Name, kernel.Plain.Serialize(instance));
                }
            }
        }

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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="json"></param>
        /// <param name="instance"></param>
        internal override void Deserialize(Kernel kernel, JsonDeserializer deserializer, JsonObject json, object instance)
        {
            if (json is JsonValue)
            {
                object jsonValue = json.As<JsonValue>().Value;
                if (jsonValue == null)
                {
                    return;
                }

                Type valueType = jsonValue.GetType();
                if (valueType == DataType)
                {
                    SetValue(instance, jsonValue);
                    return;
                }

                string jsonValueString = jsonValue as string;
                SetValue(instance, jsonValueString != null ? kernel.Plain.Deserialize(DataType, jsonValueString) : Convert.ChangeType(jsonValue, DataType));
            }
            else
            {
                JsonArray jsonArray = (JsonArray)json;
                ArrayList arrayList = new ArrayList(jsonArray.Count);
                Type itemType = DataType.GetElementType();
                foreach (JsonValue itemJsonValue in jsonArray)
                {
                    object jsonValue = itemJsonValue.Value;
                    if (jsonValue == null)
                    {
                        arrayList.Add(null);
                        continue;
                    }

                    Type valueType = jsonValue.GetType();
                    if (valueType == itemType)
                    {
                        arrayList.Add(jsonValue);
                        continue;
                    }

                    string jsonValueString = jsonValue as string;
                    arrayList.Add(jsonValueString != null ? kernel.Plain.Deserialize(itemType, jsonValueString) : Convert.ChangeType(jsonValue, itemType));
                }

                SetValue(instance, arrayList.ToArray(itemType));
            }
        }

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
            if (propertyValue != null)
            {
                SetValue(target, propertyValue);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        internal override void FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            object propertyValue = GetSampleValue(kernel, target);
            if (propertyValue != null)
            {
                SetValue(target, propertyValue);
            }
        }
    }
}