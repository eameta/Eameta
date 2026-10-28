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
using System.Text;
using Ea.Json;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class JsonUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static JsonObject Serialize(Kernel kernel, object instance)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            return instance == null ? null : new JsonSerializer(XmlClass.GetPool(kernel), false).Serialize(kernel, instance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="ignoreTypeId"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static JsonObject Serialize(Kernel kernel, bool ignoreTypeId, object instance)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            return instance == null ? null : new JsonSerializer(XmlClass.GetPool(kernel), ignoreTypeId).Serialize(kernel, instance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public static T Deserialize<T>(Kernel kernel, JsonObject json)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(json), json);
            return new JsonDeserializer(XmlClass.GetPool(kernel)).Deserialize<T>(kernel, json);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static object Deserialize(Kernel kernel, JsonObject json)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(json), json);
            return new JsonDeserializer(XmlClass.GetPool(kernel)).InternalDeserialize(kernel, json, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static T Deserialize<T>(Kernel kernel, string jsonString)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(jsonString), jsonString);
            return new JsonDeserializer(XmlClass.GetPool(kernel)).Deserialize<T>(kernel, JsonNode.Parse(jsonString).AsObject());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static T[] DeserializeArray<T>(Kernel kernel, string jsonString)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(jsonString), jsonString);
            JsonArray jsonArray = (JsonArray) JsonNode.Parse(jsonString);
            T[] results = new T[jsonArray.Count];
            JsonDeserializer deserializer = new JsonDeserializer(XmlClass.GetPool(kernel));
            for (int i = 0; i < jsonArray.Count; i++)
            {
                results[i] = deserializer.Deserialize<T>(kernel, (JsonObject)jsonArray[i]);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonNode"></param>
        /// <param name="jsonPath">https://goessner.net/articles/JsonPath/</param>
        /// <returns></returns>
        public static string Peek(JsonNode jsonNode, string jsonPath)
        {
            ArgumentValidation.CheckNull(nameof(JsonNode), jsonNode);
            JsonNode resultJson = SelectImpl(jsonNode, jsonPath);

            if (resultJson == null)
            {
                return null;
            }

            if (resultJson is JsonValue jsonValue)
            {
                if (jsonValue.TryGetValue(out string stringValue))
                {
                    // 对于字符串直接调用ToJsonString()会返回经过严格的JSON序列化规范的文本，
                    // 如字符串Alice会返回"\"Alice\""，这显然违背了Peek设计初衷。
                    return stringValue;
                }
            }

            return resultJson.ToJsonString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonNode"></param>
        /// <param name="jsonPath">https://goessner.net/articles/JsonPath/</param>
        /// <returns></returns>
        public static JsonNode Select(JsonNode jsonNode, string jsonPath)
        {
            try
            {
                return SelectImpl(jsonNode, jsonPath);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonNode"></param>
        /// <param name="jsonPath">https://goessner.net/articles/JsonPath/</param>
        /// <returns></returns>
        public static bool Contains(JsonNode jsonNode, string jsonPath)
        {
            return SelectImpl(jsonNode, jsonPath) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="jsonPath"></param>
        /// <returns></returns>
        private static JsonNode SelectImpl(JsonNode jsonObject, string jsonPath)
        {
            if (jsonObject == null)
            {
                return null;
            }

            JsonNode currentJsonObject = jsonObject;
            if (string.IsNullOrEmpty(jsonPath) || jsonPath == "$")
            {
                return currentJsonObject;
            }

            // 1. 处理标准的根节点前缀 "$."
            if (jsonPath.StartsWith("$."))
            {
                jsonPath = jsonPath.Substring(2);
            }
            // 兼容用户省略了 '.' 的情况，例如 "$store"
            else if (jsonPath.StartsWith("$"))
            {
                jsonPath = jsonPath.Substring(1);
            }

            string[] jPathSegments = jsonPath.Split('.');

            foreach (string jPathSegment in jPathSegments)
            {
                if (currentJsonObject == null) return null;

                string propertyName = jPathSegment;
                int index = -1;
                bool isArrayAccess = false;

                // 2. 解析数组访问语法，例如 "book[0]" 或 "book[-1]"
                int bracketIndex = jPathSegment.IndexOf('[');
                if (bracketIndex != -1)
                {
                    // 提取属性名
                    propertyName = jPathSegment.Substring(0, bracketIndex);

                    // 提取索引并验证格式
                    int closeBracketIndex = jPathSegment.IndexOf(']');
                    if (closeBracketIndex == -1) return null; // 语法错误，缺少 ']'

                    string indexStr = jPathSegment.Substring(bracketIndex + 1, closeBracketIndex - bracketIndex - 1);
                    if (!int.TryParse(indexStr, out index))
                    {
                        return null; // 索引不是合法的整数
                    }
                    isArrayAccess = true;
                }

                // 3. 先通过属性名向下查找
                if (currentJsonObject is JsonObject jsonDictionary)
                {
                    currentJsonObject = jsonDictionary[propertyName];
                }
                else
                {
                    // 当前节点不是字典，无法通过属性名查找
                    return null;
                }

                // 4. 如果包含数组访问，继续处理索引
                if (isArrayAccess)
                {
                    if (currentJsonObject is JsonArray jsonArray)
                    {
                        // 处理负数索引：-1 表示最后一个元素，-2 表示倒数第二个
                        int actualIndex = index >= 0 ? index : jsonArray.Count + index;

                        // 边界检查
                        if (actualIndex < 0 || actualIndex >= jsonArray.Count)
                        {
                            return null;
                        }

                        currentJsonObject = jsonArray[actualIndex];
                    }
                    else
                    {
                        // 目标节点不是数组，无法进行索引访问
                        return null;
                    }
                }
            }

            return currentJsonObject;
        }
    }
}
