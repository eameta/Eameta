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
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Serializable]
    [TypeAbbreviation(nameof(JsonObject))]
    [GuidAttribute("90d77403-77b8-4772-9c99-37e08499e274")] //0374d790b87772479c9937e08499e274
    public sealed class JsonObject: JsonNode, IEnumerable<KeyValuePair<string, JsonNode>>
    {
        private readonly Dictionary<string, JsonNode> dictionary = new Dictionary<string, JsonNode>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        public JsonObject Set(string name, JsonNode jsonObject)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            dictionary[name] = jsonObject ?? new JsonValue(null);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public JsonObject Add(string name, JsonNode jsonObject)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            dictionary.Add(name, jsonObject ?? new JsonValue(null));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonObject AddValue(string name, object value)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            try
            {
                dictionary.Add(name, value is JsonNode ? (JsonNode) value : new JsonValue(value));
            }
            catch(ArgumentException ex)
            {
                throw new JsonException(Formatter.String(Resources.Ex_Ea_Data_Json_JsonDictionary_KeyIsExisted, name), ex);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        public JsonObject AddValueIf(string name, object value, bool condition)
        {
            return condition ? AddValue(name, value) : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="conditionHandler"></param>
        /// <returns></returns>
        public JsonObject AddIf(string name, object value, Func<object, bool> conditionHandler)
        {
            return conditionHandler(value) ? AddValue(name, value) : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonObject AddValueIfNotNull(string name, object value)
        {
            return value == null ? this : AddValue(name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonObject AddValueIfNotNullOrEmpty(string name, string value)
        {
            return string.IsNullOrEmpty(value) ? this : AddValue(name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Remove(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return dictionary.Remove(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private JsonNode Get(string name)
        {
            try
            {
                return dictionary[name];
            }
            catch (KeyNotFoundException ex)
            {
                throw new KeyNotFoundException(string.Format("Key \"{0}\" didn't be found.", name), ex);
            }
        }

        /// <summary>
        /// 获取指定名称的值，并自动转换为目标类型（参照标准JSON库方式：数值互转、字符串与数值/布尔/日期/枚举互转、Guid/Comb/DataKey 文本解析、Base64 转字节数组等）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="KeyNotFoundException">指定名称不存在时抛出</exception>
        /// <exception cref="InvalidCastException">指定名称对应的节点不是 JsonValue 时抛出</exception>
        /// <exception cref="JsonException">值无法转换为目标类型时抛出（替代原 InvalidCastException）</exception>
        public T GetValue<T>(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            // 类型转换委托给 JsonValue.GetValue<T>()
            return Get<JsonValue>(name).GetValue<T>();
        }

        /// <summary>
        /// 获取指定名称的值，并自动转换为目标类型；指定名称不存在时返回默认值。值为 null 时返回目标类型的默认值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="_defaultValue"></param>
        /// <returns></returns>
        /// <exception cref="InvalidCastException">指定名称对应的节点不是 JsonValue 时抛出</exception>
        /// <exception cref="JsonException">值无法转换为目标类型时抛出（替代原 InvalidCastException）</exception>
        public T GetValue<T>(string name, T _defaultValue)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            JsonNode valueObject;
            if (dictionary.TryGetValue(name, out valueObject))
            {
                return valueObject.AsValue().GetValue<T>();
            }
            return _defaultValue;
        }

        /// <summary>
        /// 尝试获取指定名称的值并转换为目标类型。
        /// 键不存在、值为 null 或无法转换时均返回 false（参照标准JSON库的Try语义，不抛出异常）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetValue<T>(string name, out T value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            JsonNode valueObject;
            if (dictionary.TryGetValue(name, out valueObject))
            {
                try
                {
                    return valueObject.AsValue().TryGetValue(out value);
                }
                catch (InvalidCastException)
                {
                    // 节点不是值节点，参照标准JSON库的Try语义返回false
                    value = default(T);
                    return false;
                }
            }

            value = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public T Get<T>(string name) where T : JsonNode
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return (T) Get(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="names"></param>
        /// <returns></returns>
        public T Get<T>(params string[] names) where T: JsonNode
        {
            JsonNode result = GetImpl(this, names);
            return (T)result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public bool TryGet<T>(string name, out T jsonObject) where T: JsonNode
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            JsonNode result;
            if (dictionary.TryGetValue(name, out result))
            {
                jsonObject = (T) result;
                return true;
            }

            jsonObject = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public bool TryGet<T>(string[] names, out T jsonObject) where T : JsonNode
        {
            ArgumentValidation.CheckNull(nameof(names), names);
            JsonNode result = NullSafeGetImpl(this, names);
            if (result == null)
            {
                jsonObject = null;
                return false;
            }

            jsonObject = (T)result;
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="names"></param>
        /// <returns></returns>
        public JsonNode NullSafeGet(params string[] names)
        {
            return NullSafeGetImpl(this, names);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="names"></param>
        /// <returns></returns>
        public T NullSafeGet<T>(params string[] names) where T : JsonNode
        {
            JsonNode result = NullSafeGetImpl(this, names);
            return result == null ? default(T) : (T)result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <param name="names"></param>
        /// <returns></returns>
        private static JsonNode GetImpl(JsonObject root, string[] names)
        {
            JsonNode current = root;
            foreach(string name in names)
            {
                current = current.AsObject()[name];
                if(current == null)
                {
                    throw new JsonException(String.Format("Cannot find JsonNode by names \"{0}\" ({1}).", string.Join(Formatter.DOT, names), name));
                }
            }
            return current;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <param name="names"></param>
        /// <returns></returns>
        private static JsonNode NullSafeGetImpl(JsonObject root, string[] names)
        {
            JsonNode current = root;
            foreach (string name in names)
            {
                if (!current.AsObject().TryGet(name, out current))
                {
                    // 找不到返回空
                    return null;
                }
            }
            return current;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public JsonNode this[string name]
        {
            get
            {
                ArgumentValidation.CheckEmpty(nameof(name), name);
                return dictionary[name];
            }
            set { Set(name, value); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool ContainsKey(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            return dictionary.ContainsKey(name);
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> Keys
        {
            get { return dictionary.Keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<JsonNode> Values
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal override void ReadJson(ref Utf8JsonReader reader)
        {
            StringBuilder commentBuilder = new StringBuilder();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType == JsonTokenType.Comment)
                {
                    commentBuilder.Append(reader.GetComment());
                    continue;
                }

                string name = reader.GetString();

                reader.Read();
                JsonNode value = InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString());
                commentBuilder.Clear();

                dictionary.Add(name, value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal override void ReadJson(ref StreamUtf8JsonReader reader)
        {
            StringBuilder commentBuilder = new StringBuilder();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                if (reader.TokenType == JsonTokenType.Comment)
                {
                    commentBuilder.Append(reader.GetComment());
                    continue;
                }

                string name = reader.GetString();

                reader.Read();
                JsonNode value = InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString());
                commentBuilder.Clear();

                dictionary.Add(name, value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal override void WriteJson(Utf8JsonWriter writer)
        {
            writer.WriteStartObject();
            if(!string.IsNullOrEmpty(Comment))
            {
                writer.WriteCommentValue(Comment);
            }
            foreach(KeyValuePair<string, JsonNode> item in dictionary)
            {
                writer.WritePropertyName(JsonEncodedText.Encode(item.Key, System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping));
                item.Value.WriteJson(writer);
            }
            writer.WriteEndObject();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override JsonNode Clone()
        {
            JsonObject clone = new JsonObject();
            InnerCopyTo(clone);
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        protected override void InnerCopyTo(JsonNode target)
        {
            JsonObject targetJson = (JsonObject) target;
            foreach(KeyValuePair<string, JsonNode> pair in this)
            {
                targetJson.Add(pair.Key, pair.Value.Clone());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<KeyValuePair<string, JsonNode>> IEnumerable<KeyValuePair<string, JsonNode>>.GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }
    }
}
