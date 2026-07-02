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
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Serializable]
    [TypeAbbreviation(nameof(JsonArray))]
    [GuidAttribute("90d77403-a191-4397-9436-74a566aa127c")] //0374d79091a19743943674a566aa127c
    public sealed class JsonArray : JsonObject, IEnumerable<JsonObject>
    {
        private readonly List<JsonObject> list = new List<JsonObject>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public JsonArray Insert(int index, JsonObject jsonObject)
        {
            ArgumentValidation.CheckNull(nameof(jsonObject), jsonObject);
            list.Insert(index, jsonObject);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <returns></returns>
        public JsonArray Add(JsonObject jsonObject)
        {
            ArgumentValidation.CheckNull(nameof(jsonObject), jsonObject);
            list.Add(jsonObject);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonArray Add(object value)
        {
            list.Add(value is JsonObject ? (JsonObject) value : new JsonValue(value));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonArray Add(string value)
        {
            list.Add(new JsonValue(value));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public JsonArray Add(params string[] values)
        {
            foreach (string value in values)
            {
                list.Add(new JsonValue(value));
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public JsonArray Add(params object[] values)
        {
            foreach (object value in values)
            {
                list.Add(value is JsonObject ? (JsonObject) value : new JsonValue(value));
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="condition"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public JsonArray AddIf(bool condition, object value)
        {
            if (condition)
            {
                Add(value);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public JsonArray AddRange<T>(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);

            foreach (T item in enumerable)
            {
                Add(item);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="converter"></param>
        /// <returns></returns>
        public JsonArray AddRange<T>(IEnumerable<T> enumerable, Func<T, object> converter)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            ArgumentValidation.CheckNull(nameof(converter), converter);

            foreach (T item in enumerable)
            {
                Add(converter(item));
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public JsonObject this[int index]
        {
            get { return list[index]; }
            set { list[index] = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal override void ReadJson(ref Utf8JsonReader reader)
        {
            StringBuilder commentBuilder = new StringBuilder();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                if (reader.TokenType == JsonTokenType.Comment)
                {
                    commentBuilder.Append(reader.GetComment());
                    continue;
                }

                list.Add(InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString()));
                commentBuilder.Clear();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        internal override void ReadJson(ref StreamUtf8JsonReader reader)
        {
            StringBuilder commentBuilder = new StringBuilder();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
            {
                if (reader.TokenType == JsonTokenType.Comment)
                {
                    commentBuilder.Append(reader.GetComment());
                    continue;
                }

                list.Add(InternalDeserialize(ref reader, commentBuilder.Length == 0 ? null : commentBuilder.ToString()));
                commentBuilder.Clear();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal override void WriteJson(Utf8JsonWriter writer)
        {
            writer.WriteStartArray();
            foreach (JsonObject jsonObject in list)
            {
                jsonObject.WriteJson(writer);
            }
            writer.WriteEndArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override JsonObject Clone()
        {
            JsonArray clone = new JsonArray();
            InnerCopyTo(clone);
            return clone;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        protected override void InnerCopyTo(JsonObject target)
        {
            JsonArray targetJson = (JsonArray) target;
            foreach(JsonObject child in this)
            {
                targetJson.Add(child.Clone());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comparer"></param>
        public void Sort(IComparer<JsonObject> comparer)
        {
            list.Sort(comparer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="comparer"></param>
        public void Sort(Comparison<JsonObject> comparison)
        {
            list.Sort(comparison);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<object> GetValueList()
        {
            List<object> results = new List<object>();
            foreach(JsonValue item in this)
            {
                results.Add(item.Value);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object[] GetValues()
        {
            return GetValueList().ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<T> GetValueList<T>()
        {
            List<T> results = new List<T>();
            foreach (JsonValue item in this)
            {
                object value = item.Value;
                if (!(value is T))
                {
                    value = Convert.ChangeType(item.Value, typeof(T));
                }
                results.Add((T)value);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T[] GetValues<T>()
        {
            return GetValueList<T>().ToArray();
        }

        IEnumerator<JsonObject> IEnumerable<JsonObject>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}