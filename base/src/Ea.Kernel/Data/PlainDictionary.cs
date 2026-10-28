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
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 只存储简单值的字典
    /// </summary>
    [XmlSerializable]
    [Serializable]
    [GuidAttribute("90d77403-09e5-44fb-951f-c6db8dfbbbe2")] //0374d790e509fb44951fc6db8dfbbbe2
    public sealed class PlainDictionary : IEnumerable<KeyValuePair<string, object>>, IXmlSerialization, IXmlIgnoreDynamic
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private const string TAG_ITEM = "Item";
        private const string ATTR_KEY = "Key";
        private const string ATTR_TYPE = "Type";
        private const string ATTR_TYPE2 = "Type2";
        private readonly Dictionary<string, object> dictionary = new Dictionary<string, object>();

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
        /// <returns></returns>
        public bool Contains(string key)
        {
            return dictionary.ContainsKey(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        [XmlIgnore]
        public object this[string key]
        {
            get
            {
                try
                {
                    return dictionary[key];
                }
                catch(KeyNotFoundException ex)
                {
                    throw new KeyNotFoundException(String.Format("Cannot find key {0}.", key), ex);
                }
            }
            set
            {
                ArgumentValidation.CheckNull(nameof(value), value);
                dictionary[key] = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public T Get<T>(Kernel kernel, string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);

            object value = dictionary[key];
            if (value is T)
            {
                return (T) value;
            }

            string valueString = value as string;
            if (valueString != null)
            {
                return kernel.Plain.Deserialize<T>(valueString);
            }

            throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Data_PlainDictionary_UnexpectedValueType, key, typeof(T)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(string key, out object value)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return dictionary.TryGetValue(key, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet<T>(string key, out T value)
        {
            ArgumentValidation.CheckNull(nameof(key), key);

            object objectValue;
            if (dictionary.TryGetValue(key, out objectValue))
            {
                value = (T) objectValue;
                return true;
            }

            value = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return dictionary.Remove(key);
        }

        #region IXmlSerialization实现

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
            writer.WriteStartElement(tagName ?? xmlClass.Type.Name);
            writer.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, Plain.Serialize(xmlClass.Id));

            foreach (KeyValuePair<string, object> pair in dictionary)
            {
                writer.WriteStartElement(TAG_ITEM);
                writer.WriteAttributeString(ATTR_KEY, pair.Key);

                Type type = pair.Value.GetType();
                BaseType baseType = BaseTypeUtil.GetBaseType(type);
                writer.WriteAttributeString(ATTR_TYPE, baseType.ToString());
                if (baseType == BaseType.Other)
                {
                    writer.WriteAttributeString(ATTR_TYPE2, kernel.Plain.Serialize(type));
                }

                writer.WriteValue(kernel.Plain.Serialize(pair.Value));
                writer.WriteEndElement();
            }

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
            bool isEmptyElement = reader.IsEmptyElement;
            if (isEmptyElement)
            {
                return;
            }

            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.EndElement)
                {
                    break;
                }

                if (reader.NodeType != XmlNodeType.Element)
                {
                    continue;
                }

                try
                {
                    string key = reader.GetAttribute(ATTR_KEY);
                    if (string.IsNullOrEmpty(key))
                    {
                        XmlClass.InternalSkipNode(reader);
                        continue;
                    }

                    BaseType baseType = Plain.DeserializeEnum<BaseType>(reader.GetAttribute(ATTR_TYPE));
                    Type type = baseType == BaseType.Other
                        ? kernel.Plain.Deserialize<Type>(reader.GetAttribute(ATTR_TYPE2))
                        : BaseTypeUtil.GetType(baseType);
                    object value = kernel.Plain.Deserialize(type, reader.ReadString());
                    dictionary.Add(key, value);
                }
                catch (Exception ex)
                {
                    string position = null;
                    if (reader is IXmlLineInfo lineInfo && lineInfo.HasLineInfo())
                    {
                        position = $"行：{lineInfo.LineNumber}列：{lineInfo.LinePosition}";
                    }

                    string errorMessage = Formatter.String(Resources.Ex_Ea_Xml_XmlClass_InternalDeserialize_PropertyDeserializeFailed, typeof(PlainDictionary), reader.Name, position);
                    Logger.Error(errorMessage, ex);
                    if (deserializer.Options.SkipError)
                    {
                        deserializer.RegisterException(new Xml.XmlException(errorMessage, ex));
                        XmlClass.InternalSkipNode(reader);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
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
            PlainDictionary targetDictionary = (PlainDictionary) target;
            foreach (KeyValuePair<string, object> pair in dictionary)
            {
                targetDictionary[pair.Key] = pair.Value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="serializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        /// <param name="value"></param>
        void IXmlSerialization.Serialize(Kernel kernel, JsonSerializer serializer, XmlClass xmlClass, JsonNode json, object value)
        {
            foreach (KeyValuePair<string, object> pair in dictionary)
            {
                json.AsObject().AddValue(pair.Key, pair.Value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="deserializer"></param>
        /// <param name="xmlClass"></param>
        /// <param name="json"></param>
        void IXmlSerialization.Deserialize(Kernel kernel, JsonDeserializer deserializer, XmlClass xmlClass, JsonNode json)
        {
            foreach (KeyValuePair<string, JsonNode> pair in json.AsObject())
            {
                if (pair.Key == XmlClass.PROPERTY_TYPE_ID)
                {
                    continue;
                }
                dictionary.Add(pair.Key, pair.Value.AsValue().Value);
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

        #endregion

        #region IXmlIgnoreDynamic.IsXmlIgnore

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => Count == 0;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string SerializeZipBase64Url(Kernel kernel)
        {
            return Util.ZipBase64Url(XmlUtil.Serialize(kernel, this));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public static PlainDictionary FromBase64UrlUnzipDeserialize(Kernel kernel, string text)
        {
            return XmlUtil.Deserialize<PlainDictionary>(kernel, Util.UnzipBase64Url(text));
        }
    }
}