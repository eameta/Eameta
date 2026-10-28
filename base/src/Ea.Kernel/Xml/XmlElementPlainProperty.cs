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

namespace Ea.Xml
{
    /// <summary>
    /// 序列化为Xml标签的简单属性（默认简单属性都是作为Xml的Attribute）
    /// </summary>
    public sealed class XmlElementPlainProperty: XmlProperty
    {
        private readonly bool cdata;
        private readonly bool isRaw;

        /// <summary>
        /// 是否以 CDATA 段序列化（<see cref="XmlElementAttribute"/> 声明）
        /// </summary>
        internal bool Cdata
        {
            get { return cdata; }
        }

        /// <summary>
        /// 是否作为直接的 Xml 或 Json 片段序列化（<see cref="XmlElementAttribute"/> 声明）
        /// </summary>
        internal bool IsRaw
        {
            get { return isRaw; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlClass"></param>
        /// <param name="propertyInfo"></param>
        /// <param name="isNullable"></param>
        /// <param name="cdata"></param>
        /// <param name="isRaw">直接的Xml或Json片段</param>
        internal XmlElementPlainProperty(XmlClass xmlClass, PropertyInfo propertyInfo, bool isNullable, bool cdata, bool isRaw)
            : base(xmlClass, propertyInfo, isNullable)
        {
            this.cdata = cdata;
            this.isRaw = isRaw;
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
            if (instance == null)
            {
                return;
            }

            string value = kernel.Plain.Serialize(instance);
            writer.WriteStartElement(Name);
            if (isRaw)
            {
                writer.WriteRaw(value);
            }
            else if (cdata)
            {
                writer.WriteCData(value);
            }
            else
            {
                writer.WriteValue(value);
            }
            writer.WriteEndElement();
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

            AddJsonComment(kernel, serializer, json);
            string value = kernel.Plain.Serialize(instance);
            if (isRaw)
            {
                json.Add(Name, JsonNode.Parse(value));
            }
            else
            {
                json.AddValue(Name, value);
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
            string valueString = reader.ReadString();
            if (isRaw)
            {
                SetValue(instance, valueString);
            }
            else
            {
                object propertyInstance = kernel.Plain.Deserialize(DataType, valueString);
                SetValue(instance, propertyInstance);
            }
            reader.ReadEndElement();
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
            string jsonString = (string)json.AsValue().Value;
            if (isRaw)
            {
                SetValue(instance, jsonString);
            }
            else
            {
                object value = kernel.Plain.Deserialize(DataType, jsonString);
                SetValue(instance, value);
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
