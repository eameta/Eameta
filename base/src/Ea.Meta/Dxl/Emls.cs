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
    [GuidAttribute("68937603-3796-4774-9970-d158f40b5c6c")] //03769368963774479970d158f40b5c6c
    public sealed class Emls: Dxl, IEnumerable<KeyValuePair<string, Eml>>, IXmlSerialization
    {
        private readonly Dictionary<string, Eml> dictionary = new Dictionary<string, Eml>();

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Eml Parent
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
        public Eml this[string key]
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
        /// <param name="eml"></param>
        public void Add(string key, Eml eml)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(eml), eml);
            dictionary.Add(key, eml);
            eml.Container = this;
            eml.KeyInContainer = key;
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

        #region 执行

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Emrs Do(IRunningContext runningContext)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext));
            return Do(runningContext, null, expressionContext, new Stack<Emr>());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal Emrs Do(IRunningContext runningContext, string parentKey, ExpressionContext expressionContext, Stack<Emr> dataItemStack)
        {
            Emrs emrs = new Emrs();

            if (Count == 0)
            {
                return emrs;
            }

            foreach (KeyValuePair<string, Eml> pair in dictionary)
            {
                Eml eml = pair.Value;
                if (eml.Precondition != null && !eml.Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    continue;
                }
                emrs.Add(pair.Key, pair.Value.Do(runningContext, parentKey, pair.Key, expressionContext, dataItemStack));
            }

            return emrs;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Emrs Simulate(IRunningContext runningContext)
        {
            Emrs emrs = new Emrs();

            if (Count == 0)
            {
                return emrs;
            }

            foreach (KeyValuePair<string, Eml> pair in dictionary)
            {
                emrs.Add(pair.Key, pair.Value.Simulate(runningContext));
            }

            return emrs;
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
            foreach (KeyValuePair<string, Eml> pair in dictionary)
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
            foreach (KeyValuePair<string, JsonObject> pair in json.As<JsonDictionary>())
            {
                if (pair.Key == XmlClass.PROPERTY_TYPE_ID)
                {
                    continue;
                }

                Add(pair.Key, deserializer.Deserialize<Eml>(kernel, pair.Value.As<JsonDictionary>()));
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
                Eml eml = new Eml();
                Add(string.Format("Key{0}", i), eml);
                xmlClassPool.Get(eml.GetType()).FillSample(kernel, xmlClassPool, eml);
            }
        }

        #endregion

        IEnumerator<KeyValuePair<string, Eml>> IEnumerable<KeyValuePair<string, Eml>>.GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return dictionary.GetEnumerator();
        }
    }
}
