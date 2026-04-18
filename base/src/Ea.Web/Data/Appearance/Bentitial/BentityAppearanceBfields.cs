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
using System.Runtime.InteropServices;
using System.Xml;
using Ea.Data;
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("cad37403-c7b2-485c-90f9-e24bc7804dc7")] //0374d3cab2c75c4890f9e24bc7804dc7
    public sealed class BentityAppearanceBfields : IXmlSerialization
    {
        private BentityAppearance parent;
        private readonly HashSet<string> set = new HashSet<string>();

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceBfields()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal BentityAppearanceBfields(BentityAppearance parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        internal BentityAppearance Parent
        {
            get { return parent; }
            set { parent = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public bool Contains(string bfieldName)
        {
            ArgumentValidation.CheckNull("bfieldName", bfieldName);
            return set.Contains(bfieldName);
        }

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
            if (Parent == null || Parent.Bentity == null)
            {
                return;
            }

            writer.WriteStartElement(tagName ?? xmlClass.Type.Name);
            writer.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, Plain.Serialize(xmlClass.Id));

            List<string> bfieldNames = new List<string>();
            foreach(Bfield bfield in Parent.Bentity.Fields)
            {
                bfieldNames.Add(bfield.Name);
            }
            writer.WriteString(Plain.Serialize(bfieldNames.ToArray()));

            writer.WriteEndElement();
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
            string valueString = reader.ReadString();
            if (!string.IsNullOrEmpty(valueString))
            {
                foreach (string bfieldName in CsvUtil.Split(valueString))
                {
                    set.Add(bfieldName);
                }
            }
            reader.ReadEndElement();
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
            BentityAppearanceBfields targetBfields = (BentityAppearanceBfields) target;
            targetBfields.set.UnionWith(set);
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
            if (Parent == null || Parent.Bentity == null)
            {
                return;
            }

            JsonArray jsonArray = new JsonArray();
            foreach (Bfield bfield in Parent.Bentity.Fields)
            {
                jsonArray.Add(bfield.Name);
            }
            json.As<JsonDictionary>().Add("array", jsonArray);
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
            JsonArray jsonArray;
            if (!json.As<JsonDictionary>().TryGet("array", out jsonArray))
            {
                return;
            }

            foreach(JsonValue jsonValue in jsonArray)
            {
                set.Add((string) jsonValue.Value);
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
        }
    }
}