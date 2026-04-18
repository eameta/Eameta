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
    [XmlSerializable(IsJsonArray = true)]
    [GuidAttribute("1a9c7603-cb0a-43b1-a09b-1e0e4595d0fb")] //03769c1a0acbb143a09b1e0e4595d0fb
    public sealed class EqlFields: IEnumerable<EqlField>, IXmlSerialization
    {
        private readonly List<EqlField> list = new List<EqlField>();
        private readonly Dictionary<string, EqlField> dictionary = new Dictionary<string, EqlField>();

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
        /// <param name="field"></param>
        public void Add(EqlField field)
        {
            ArgumentValidation.CheckNull(nameof(field), field);
            AddImpl(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        private void AddImpl(EqlField field)
        {
            dictionary.Add(field.Name, field);
            list.Add(field);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<EqlField> IEnumerable<EqlField>.GetEnumerator()
        {
            return list.GetEnumerator();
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
            JsonArray jsonArray = json.As<JsonArray>();
            foreach (EqlField eqlField in list)
            {
                if (eqlField.IsPlain)
                {
                    jsonArray.Add(eqlField.Name);
                }
                else
                {
                    jsonArray.Add(serializer.Serialize(kernel, eqlField));
                }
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
            foreach (JsonObject jsonMember in json.As<JsonArray>())
            {
                JsonValue jsonValue = jsonMember as JsonValue;
                if (jsonValue != null)
                {
                    AddImpl(new EqlField() { Name = (string)jsonValue.Value });
                }
                else
                {
                    AddImpl(deserializer.Deserialize<EqlField>(kernel, jsonMember.As<JsonDictionary>()));
                }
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
            AddImpl(new EqlField() { Name = "f1" });
            AddImpl(new EqlField() { Name = "f2" });
            AddImpl(new EqlField() { Name = "fn", Format="N" });
        }

        #endregion
    }
}
