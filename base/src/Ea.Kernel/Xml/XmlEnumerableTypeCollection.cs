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
using System.Management;
using System.Xml;
using Ea.Json;
using Ea.Properties;

namespace Ea.Xml
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class XmlEnumerableTypeCollection: IEnumerable<Type>
    {
        private readonly Dictionary<Comb, Type> idDictionary = new Dictionary<Comb, Type>();
        private readonly Dictionary<string, Type> nameDictionary = new Dictionary<string, Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="types"></param>
        internal XmlEnumerableTypeCollection(Kernel kernel, Type[] types)
        {
            ArgumentValidation.CheckNull("types", types);

            Dictionary<string, string> confuseds = new Dictionary<string, string>();
            foreach (Type type in types)
            {
                Comb typeId = kernel.InternalGetTypeId(type);
                try
                {
                    idDictionary.Add(typeId, type);
                }
                catch(ArgumentException ex)
                {
                    throw new XmlException(Formatter.String(Resources.Ex_Ea_Xml_XmlEnumerableTypeCollection_TypeIdIsExisted, type.FullName, idDictionary[typeId].FullName), ex);
                }

                if (confuseds.ContainsKey(type.Name))
                {
                    continue;
                }

                if (nameDictionary.ContainsKey(type.Name))
                {
                    nameDictionary.Remove(type.Name);
                    confuseds.Add(type.Name, type.Name);
                }
                else
                {
                    nameDictionary.Add(type.Name, type);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return idDictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<Type> Types
        {
            get { return idDictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="reader"></param>
        /// <returns></returns>
        internal Type Get(Kernel kernel, XmlReader reader)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(reader);
#endif
            string typeIdString = reader.GetAttribute(XmlClass.PROPERTY_TYPE_ID);
            return Get(typeIdString, reader.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        internal Type Get(Kernel kernel, JsonObject json)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
            Debug.AssertIsNotNull(json);
#endif
            return Get(json.GetValue<string>(XmlClass.PROPERTY_TYPE_ID), null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeIdString"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
        private Type Get(string typeIdString, string typeName)
        {
            Exception typeIdException = null;
            if (!String.IsNullOrEmpty(typeIdString))
            {
                try
                {
                    Comb typeId = Plain.DeserializeComb(typeIdString);
                    Type type;
                    if (idDictionary.TryGetValue(typeId, out type))
                    {
                        return type;
                    }

                    typeIdException = new XmlException(String.Format("找不到标识为“{0}”的类型。", typeIdString));
                }
                catch (Exception ex)
                {
                    typeIdException = new XmlException(String.Format("通过类型标识“{0}”获取类型时发生异常。", typeIdString), ex);
                }
            }

            // type-id 缺失、格式非法或不在当前集合的候选范围内时，按元素名在候选集合内匹配
            if (!String.IsNullOrEmpty(typeName))
            {
                try
                {
                    return nameDictionary[typeName];
                }
                catch (KeyNotFoundException ex)
                {
                    throw new XmlException(String.Format("找不到名称为“{0}”的类型。", typeName), typeIdException ?? ex);
                }
            }

            if (typeIdException != null)
            {
                throw typeIdException;
            }

            throw new XmlException("无法获取当前节点的数据类型。");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Type> IEnumerable<Type>.GetEnumerator()
        {
            return idDictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return idDictionary.Values.GetEnumerator();
        }
    }
}