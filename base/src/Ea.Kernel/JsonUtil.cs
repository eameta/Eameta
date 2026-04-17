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
        public static JsonDictionary Serialize(Kernel kernel, object instance)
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
        public static JsonDictionary Serialize(Kernel kernel, bool ignoreTypeId, object instance)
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
        public static T Deserialize<T>(Kernel kernel, JsonDictionary json)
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
        public static object Deserialize(Kernel kernel, JsonDictionary json)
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
            return new JsonDeserializer(XmlClass.GetPool(kernel)).Deserialize<T>(kernel, JsonObject.Deserialize(jsonString).As<JsonDictionary>());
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
            JsonArray jsonArray = (JsonArray) JsonObject.Deserialize(jsonString);
            T[] results = new T[jsonArray.Count];
            JsonDeserializer deserializer = new JsonDeserializer(XmlClass.GetPool(kernel));
            for (int i = 0; i < jsonArray.Count; i++)
            {
                results[i] = deserializer.Deserialize<T>(kernel, (JsonDictionary)jsonArray[i]);
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="jsonPath">https://goessner.net/articles/JsonPath/</param>
        /// <returns></returns>
        public static string Peek(JsonObject jsonObject, string jsonPath)
        {
            JsonObject resultJson = SearchImpl(jsonObject, jsonPath);
            return resultJson == null ? null : resultJson.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="jsonPath">https://goessner.net/articles/JsonPath/</param>
        /// <returns></returns>
        public static JsonObject Search(JsonObject jsonObject, string jsonPath)
        {
            return SearchImpl(jsonObject, jsonPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="jPath">https://goessner.net/articles/JsonPath/</param>
        /// <returns></returns>
        public static bool Contains(JsonObject jsonObject, string jPath)
        {
            return ContainsImpl(jsonObject, jPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="jsonPath"></param>
        /// <returns></returns>
        private static JsonObject SearchImpl(JsonObject jsonObject, string jsonPath)
        {
            if (jsonObject == null)
            {
                return null;
            }

            JsonObject currentJsonObject = jsonObject;
            if (string.IsNullOrEmpty(jsonPath) || jsonPath == "$")
            {
                return currentJsonObject;
            }

            if (jsonPath.StartsWith("$."))
            {
                jsonPath = jsonPath.Substring(2);
            }

            string[] jPathSegments = jsonPath.Split('.');
            foreach (string jPathSegment in jPathSegments)
            {
                JsonDictionary jsonDictionary = currentJsonObject as JsonDictionary;
                if (jsonDictionary != null)
                {
                    currentJsonObject = jsonDictionary[jPathSegment];
                }
                else
                {
                    JsonArray jsonArray = currentJsonObject as JsonArray;
                    if (jsonArray != null)
                    {
                        currentJsonObject = jsonArray[Int32.Parse(jPathSegment)];
                    }
                }
            }

            return currentJsonObject;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonObject"></param>
        /// <param name="jPath"></param>
        /// <returns></returns>
        private static bool ContainsImpl(JsonObject jsonObject, string jPath)
        {
            if (jsonObject == null)
            {
                return false;
            }

            if (string.IsNullOrEmpty(jPath) || jPath == "$")
            {
                return true;
            }

            if (jPath.StartsWith("$."))
            {
                jPath = jPath.Substring(2);
            }

            JsonObject currentJsonObject = jsonObject;
            string[] jPathSegments = jPath.Split('.');
            foreach (string jPathSegment in jPathSegments)
            {
                JsonDictionary jsonDictionary = currentJsonObject as JsonDictionary;
                if (jsonDictionary != null)
                {
                    if (!jsonDictionary.TryGet(jPathSegment, out currentJsonObject))
                    {
                        return false;
                    }
                }
                else
                {
                    JsonArray jsonArray = currentJsonObject as JsonArray;
                    if (jsonArray == null)
                    {
                        return false;
                    }

                    int index;
                    if (!Int32.TryParse(jPathSegment, out index))
                    {
                        return false;
                    }

                    if (index < jsonArray.Count && index >= 0)
                    {
                        currentJsonObject = jsonArray[index];
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
