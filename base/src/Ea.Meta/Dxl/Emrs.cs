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

using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Dxl
{
    /// <summary>
    /// API变更结果集合
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("10977603-8ea1-48ca-bb26-f3ef3a3475fb")] //03769710a18eca48bb26f3ef3a3475fb
    public sealed class Emrs: IXmlSerialization
    {
        private readonly Dictionary<string, Emr> dictionary = new Dictionary<string, Emr>();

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
        /// <param name="key"></param>
        /// <returns></returns>
        public Emr this[string key]
        {
            get
            {
                ArgumentValidation.CheckEmpty(nameof(key), key);
                return dictionary[key];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="emr"></param>
        public void Add(string key, Emr emr)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(emr), emr);
            dictionary.Add(key, emr);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        #region IXmlSerialization 接口实现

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
            throw new NotImplementedException();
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
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        void IXmlSerialization.Serialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonObject json, object value)
        {
            foreach (KeyValuePair<string, Emr> pair in dictionary)
            {
                JsonDictionary itemJson = new JsonDictionary();
                json.As<JsonDictionary>().Add(pair.Key, itemJson);
                serializer.Serialize(kernel, itemJson, pair.Value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, JsonDeserializer deserializer, XmlClass xmlClass, JsonObject json)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xmlClassPool"></param>
        /// <param name="target"></param>
        void IXmlSerialization.FillSample(Kernel kernel, XmlClassPool xmlClassPool, object target)
        {
            for (int i = 0; i < 2; i++)
            {
                Emr emr = new Emr();
                Add(string.Format("Key{0}", i), emr);
            }
        }

        #endregion
    }
}
