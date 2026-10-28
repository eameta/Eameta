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

using Ea.Data;
using Ea.Xml;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using System.Xml;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [TypeAbbreviation(nameof(JsonNode))]
    public abstract class JsonNode : IXmlSerialization
    {
        /// <summary>
        /// 
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JsonArray AsArray()
        {
            return (JsonArray)this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JsonObject AsObject()
        {
            return (JsonObject)this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JsonValue AsValue()
        {
            return (JsonValue)this;
        }

        /// <summary>
        /// 获取值并自动转换为目标类型。
        /// 仅 <see cref="JsonValue"/> 支持值转换，<see cref="JsonObject"/>、<see cref="JsonArray"/> 等容器节点调用时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public virtual T GetValue<T>()
        {
            throw new InvalidOperationException(string.Format("Cannot get value from {0}, only {1} supports value conversion.", GetType().Name, nameof(JsonValue)));
        }

        /// <summary>
        /// 尝试获取值并自动转换为目标类型。
        /// 仅 <see cref="JsonValue"/> 支持值转换，<see cref="JsonObject"/>、<see cref="JsonArray"/> 等容器节点调用时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual bool TryGetValue<T>(out T value)
        {
            throw new InvalidOperationException(string.Format("Cannot get value from {0}, only {1} supports value conversion.", GetType().Name, nameof(JsonValue)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal abstract void ReadJson(ref Utf8JsonReader reader);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal abstract void WriteJson(Utf8JsonWriter writer);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal abstract void ReadJson(ref StreamUtf8JsonReader reader);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Obsolete]
        public override string ToString()
        {
            return ToJsonString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string ToJsonString()
        {
            JsonWriterOptions writerOptions = new()
            {
                Indented = false,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            using MemoryStream ms = new();
            using (Utf8JsonWriter writer = new Utf8JsonWriter(ms, writerOptions))
            {
                WriteJson(writer);
                writer.Flush();
            }
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string ToJavascript()
        {
            JsonWriterOptions writerOptions = new()
            {
                Indented = false,
                Encoder = JavaScriptEncoder.Default
            };
            using MemoryStream ms = new();
            using (Utf8JsonWriter writer = new Utf8JsonWriter(ms, writerOptions))
            {
                WriteJson(writer);
                writer.Flush();
            }
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract JsonNode Clone();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        public void CopyTo(JsonNode target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            if (GetType() != target.GetType())
            {
                throw new NotSupportedException("JsonNode Type Not Match!");
            }
            InnerCopyTo(target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        protected abstract void InnerCopyTo(JsonNode target);

        #region Xml序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="writer"></param>
        /// <param name="tagName"></param>
        /// <param name="instance"></param>
        void IXmlSerialization.Serialize(Kernel kernel, XmlSerializer serializer, XmlClass xmlClass, XmlWriter writer, string tagName, object instance)
        {
            writer.WriteStartElement(tagName ?? xmlClass.Type.Name);
            writer.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, Plain.Serialize(xmlClass.Id));
            writer.WriteString(ToString());
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="reader"></param>
        /// <param name="instance"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, XmlDeserializer deserializer, XmlClass xmlClass, XmlReader reader, object instance)
        {
            string jsonString = reader.ReadString();
            if (string.IsNullOrEmpty(jsonString))
            {
                return;
            }

            JsonNode jsonObject = Parse(jsonString);
            jsonObject.InnerCopyTo(this);
            reader.ReadEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="xmlClass"></param>
        /// <param name="target"></param>
        void IXmlSerialization.Clone(Kernel kernel, XmlCloner cloner, XmlClass xmlClass, object target)
        {
            JsonNode targetJsonObject = (JsonNode)target;
            InnerCopyTo(targetJsonObject);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        void IXmlSerialization.Serialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonNode json, object value)
        {
            json.AsObject().Add("Json", ((JsonNode)value).Clone());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, JsonDeserializer deserializer, XmlClass xmlClass, JsonNode json)
        {
            json.AsObject().Get<JsonNode>("Json").InnerCopyTo(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        void IXmlSerialization.FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        internal static JsonNode InternalDeserialize(ref Utf8JsonReader reader, string comment)
        {
            JsonNode jsonObject;
            switch (reader.TokenType)
            {
                case JsonTokenType.StartArray:
                    // 数组
                    jsonObject = new JsonArray();
                    break;

                case JsonTokenType.StartObject:
                    // 字典
                    jsonObject = new JsonObject();
                    break;

                default:
                    // 值
                    jsonObject = new JsonValue();
                    break;
            }
            jsonObject.Comment = comment;
            jsonObject.ReadJson(ref reader);
            return jsonObject;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonString"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        public static JsonNode Parse(string jsonString, int maxDepth = 64)
        {
            ArgumentValidation.CheckEmpty(nameof(jsonString), jsonString);
            return DeserializeImpl(jsonString, maxDepth);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonString"></param>
        /// <param name="maxDepth"></param>
        /// <returns></returns>
        private static JsonNode DeserializeImpl(string jsonString, int maxDepth = 64)
        {

            byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonString);
            try
            {
                Utf8JsonReader reader = new Utf8JsonReader(jsonBytes,
                    new JsonReaderOptions() { MaxDepth = maxDepth, AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Allow });

                StringBuilder commentBuilder = new StringBuilder();
                while (reader.Read() && reader.TokenType == JsonTokenType.Comment)
                {
                    commentBuilder.Append(reader.GetComment());
                }

                // 格式异常
                if (reader.TokenType == JsonTokenType.None)
                {
                    throw new JsonException(jsonString);
                }

                return InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString());
            }
            catch (Exception ex)
            {
                throw new JsonException(jsonString, ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        internal static JsonNode InternalDeserialize(ref StreamUtf8JsonReader reader, string comment)
        {
            JsonNode jsonObject;
            switch (reader.TokenType)
            {
                case JsonTokenType.StartArray:
                    // 数组
                    jsonObject = new JsonArray();
                    break;

                case JsonTokenType.StartObject:
                    // 字典
                    jsonObject = new JsonObject();
                    break;

                default:
                    // 值
                    jsonObject = new JsonValue();
                    break;
            }
            jsonObject.Comment = comment;
            jsonObject.ReadJson(ref reader);
            return jsonObject;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inStream"></param>
        /// <param name="maxDepth"></param>
        /// <param name="bufferSize"></param>
        /// <returns></returns>
        public static JsonNode Deserialize(Stream inStream, int maxDepth = 64, int bufferSize = 1024 * 16)
        {
            ArgumentValidation.CheckNull(nameof(inStream), inStream);
            ArgumentValidation.CheckRange(nameof(bufferSize), bufferSize, 1, int.MaxValue);

            try
            {
                StreamUtf8JsonReader reader = new StreamUtf8JsonReader(inStream,
                    new JsonReaderOptions() { MaxDepth = maxDepth, AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Allow }, bufferSize);

                StringBuilder commentBuilder = new StringBuilder();
                while (reader.Read() && reader.TokenType == JsonTokenType.Comment)
                {
                    commentBuilder.Append(reader.GetComment());
                }

                // 格式异常
                if (reader.TokenType == JsonTokenType.None)
                {
                    throw new JsonException("");
                }

                return InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString());
            }
            catch (Exception ex)
            {
                throw new JsonException("", ex);
            }
        }
    }
}
