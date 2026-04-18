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
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b5877603-45d0-4b0a-a132-3a4e01788d64")] //037687b5d0450a4ba1323a4e01788d64
    public sealed class Eqls: Dxl, IEnumerable<KeyValuePair<string, Eql>>, IXmlSerialization
    {
        private readonly Dictionary<string, Eql> dictionary = new Dictionary<string, Eql>();

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Eql Parent
        {
            get;
            internal set;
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
        /// <param name="key"></param>
        /// <returns></returns>
        public Eql this[string key]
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
        /// <param name="eql"></param>
        public void Add(string key, Eql eql)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(eql), eql);
            try
            {
                dictionary.Add(key, eql);
                eql.Container = this;
                eql.KeyInContainer = key;
            }
            catch(ArgumentException ex)
            {
                throw new EaException(String.Format("键值{0}已存在，不能重复添加。", key), ex);
            }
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
        /// <param name="key"></param>
        public void Remove(string key)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            dictionary.Remove(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Eqrs DoQuery(IRunningContext runningContext)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext));
            return DoQuery(runningContext, null, expressionContext, new Stack<EqrData>());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentKey"></param>
        /// <param name="expressionContext"></param>
        /// <param name="dataItemStack"></param>
        /// <returns></returns>
        internal Eqrs DoQuery(IRunningContext runningContext, string parentKey, ExpressionContext expressionContext, Stack<EqrData> dataItemStack)
        {
            Eqrs eqrs = new Eqrs();
            foreach(KeyValuePair<string, Eql> pair in dictionary)
            {
                Eql eql = pair.Value;
                if (eql.Precondition != null && !eql.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    continue;
                }

                eqrs.Add(pair.Key, eql.DoQuery(runningContext, parentKey, pair.Key, expressionContext, dataItemStack));
            }
            return eqrs;
        }

        /// <summary>
        /// 模拟查询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Eqrs SimulateDoQuery(IRunningContext runningContext)
        {
            return SimulateDoQuery(runningContext, null, new Stack<EqrData>());
        }

        /// <summary>
        /// 模拟查询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentKey"></param>
        /// <param name="dataItemStack"></param>
        /// <returns></returns>
        internal Eqrs SimulateDoQuery(IRunningContext runningContext, string parentKey, Stack<EqrData> dataItemStack)
        {
            Eqrs eqrs = new Eqrs();
            foreach (string key in Keys)
            {
                Eql eql = this[key];
                eqrs.Add(key, eql.SimulateDoQuery(runningContext, parentKey, key, dataItemStack));
            }
            return eqrs;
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
            foreach (KeyValuePair<string, Eql> pair in dictionary)
            {
                json.As<JsonDictionary>().Add(pair.Key, serializer.Serialize(kernel, pair.Value));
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
            foreach(KeyValuePair<string, JsonObject> pair in json.As<JsonDictionary>())
            {
                if (pair.Key == XmlClass.PROPERTY_TYPE_ID)
                {
                    continue;
                }

                Add(pair.Key, deserializer.Deserialize<Eql>(kernel, pair.Value.As<JsonDictionary>()));
            }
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
                Eql eql = new Eql();
                Add(string.Format("Key{0}", i), eql);
            }
        }

        #endregion

        IEnumerator<KeyValuePair<string, Eql>> IEnumerable<KeyValuePair<string, Eql>>.GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }
    }
}
