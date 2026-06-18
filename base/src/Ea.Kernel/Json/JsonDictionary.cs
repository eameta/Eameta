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
    [TypeAbbreviation(nameof(JsonDictionary))]
    [GuidAttribute("90d77403-77b8-4772-9c99-37e08499e274")] //0374d790b87772479c9937e08499e274
    public sealed class JsonDictionary: JsonObject, IEnumerable<KeyValuePair<string, JsonObject>>
    {
        private readonly Dictionary<string, JsonObject> dictionary = new Dictionary<string, JsonObject>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        public JsonDictionary Set(string name, JsonObject jsonObject)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            dictionary[name] = jsonObject ?? new JsonValue(null);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public JsonDictionary Set(string name, Object value)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            dictionary[name] = value is JsonObject ? (JsonObject)value : new JsonValue(value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public JsonDictionary Add(string name, JsonObject jsonObject)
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
        public JsonDictionary Add(string name, object value)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            try
            {
                dictionary.Add(name, value is JsonObject ? (JsonObject) value : new JsonValue(value));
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
        /// <returns></returns>
         /// <param name="condition"></param>
       public JsonDictionary AddIf(string name, object value, bool condition)
        {
            return condition ? Add(name, value) : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="conditionHandler"></param>
        /// <returns></returns>
        public JsonDictionary AddIf(string name, object value, Func<object, bool> conditionHandler)
        {
            return conditionHandler(value) ? Add(name, value) : this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonDictionary AddIfNotNull(string name, object value)
        {
            return value == null ? this : Add(name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonDictionary AddIfNotNullOrEmpty(string name, string value)
        {
            return string.IsNullOrEmpty(value) ? this : Add(name, value);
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
        private JsonObject Get(string name)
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
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        public T GetValue<T>(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            return (T)Get<JsonValue>(name).Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="_defaultValue"></param>
        /// <returns></returns>
        public T GetValue<T>(string name, T _defaultValue)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            JsonObject valueObject;
            if (dictionary.TryGetValue(name, out valueObject))
            {
                return (T)valueObject.As<JsonValue>().Value;
            }
            return _defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetValue<T>(string name, out T value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            JsonObject valueObject;
            if (dictionary.TryGetValue(name, out valueObject))
            {
                value = (T) valueObject.As<JsonValue>().Value;
                return true;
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
        public T Get<T>(string name) where T : JsonObject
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
        public T Get<T>(params string[] names) where T: JsonObject
        {
            JsonObject result = GetImpl(this, names);
            return result.As<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public bool TryGet<T>(string name, out T jsonObject) where T: JsonObject
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            JsonObject result;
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
        public bool TryGet<T>(string[] names, out T jsonObject) where T : JsonObject
        {
            ArgumentValidation.CheckNull(nameof(names), names);
            JsonObject result = NullSafeGetImpl(this, names);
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
        public JsonObject NullSafeGet(params string[] names)
        {
            return NullSafeGetImpl(this, names);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="names"></param>
        /// <returns></returns>
        public T NullSafeGet<T>(params string[] names) where T : JsonObject
        {
            JsonObject result = NullSafeGetImpl(this, names);
            return result == null ? default(T) : result.As<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <param name="names"></param>
        /// <returns></returns>
        private static JsonObject GetImpl(JsonDictionary root, string[] names)
        {
            JsonObject current = root;
            foreach(string name in names)
            {
                current = current.As<JsonDictionary>()[name];
                if(current == null)
                {
                    throw new JsonException(String.Format("Cannot find JsonObject by names \"{0}\" ({1}).", string.Join(Formatter.DOT, names), name));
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
        private static JsonObject NullSafeGetImpl(JsonDictionary root, string[] names)
        {
            JsonObject current = root;
            foreach (string name in names)
            {
                if (!current.As<JsonDictionary>().TryGet(name, out current))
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
        public JsonObject this[string name]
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
        public bool Contains(string name)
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
        public ICollection<JsonObject> Values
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
                JsonObject value = InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString());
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
                JsonObject value = InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString());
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
            foreach(KeyValuePair<string, JsonObject> item in dictionary)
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
        public override JsonObject Clone()
        {
            JsonDictionary clone = new JsonDictionary();
            InnerCopyTo(clone);
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        protected override void InnerCopyTo(JsonObject target)
        {
            JsonDictionary targetJson = (JsonDictionary) target;
            foreach(KeyValuePair<string, JsonObject> pair in this)
            {
                targetJson.Add(pair.Key, pair.Value.Clone());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<KeyValuePair<string, JsonObject>> IEnumerable<KeyValuePair<string, JsonObject>>.GetEnumerator()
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
