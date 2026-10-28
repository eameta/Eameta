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
using System.Xml;
using System.Xml.Linq;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// Xml相关工具类
    /// </summary>
    public static class XmlUtil
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly XmlNode[] EmptyXmlNodes = new XmlNode[0];

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool IsSerializable(Kernel kernel, Type type)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(type), type);
            return XmlClass.GetPool(kernel).ContainsInternal(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xPath1"></param>
        /// <param name="xPath2"></param>
        /// <returns></returns>
        public static string CombineXPath(string xPath1, string xPath2)
        {
            if (string.IsNullOrEmpty(xPath1))
            {
                return xPath2;
            }

            if (string.IsNullOrEmpty(xPath2))
            {
                return xPath1;
            }

            return string.Concat(xPath1.TrimEnd('/'), "/", xPath2.TrimStart('/'));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="endXPath"></param>
        /// <returns></returns>
        public static string GetXPath(XmlNode xmlNode, string endXPath)
        {
            return CombineXPath(GetXPath(xmlNode), endXPath);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <returns></returns>
        public static string GetXPath(XmlNode xmlNode)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            return RecursiveGetXPath(xmlNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <returns></returns>
        private static string RecursiveGetXPath(XmlNode xmlNode)
        {
            if (xmlNode == null)
            {
                return string.Empty;
            }

            switch(xmlNode.NodeType)
            {
                case XmlNodeType.Element:
                    return RecursiveGetXPath(xmlNode.ParentNode) + "/" + xmlNode.LocalName;

                case XmlNodeType.Attribute:
                    return RecursiveGetXPath(xmlNode.ParentNode) + "/@" + xmlNode.LocalName;

                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentNode"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static XmlElement CreateChildElement(XmlNode parentNode, string name)
        {
            ArgumentValidation.CheckNull(nameof(parentNode), parentNode);
            ArgumentValidation.CheckNull($"{nameof(parentNode)}.{nameof(parentNode.OwnerDocument)}", parentNode.OwnerDocument);
            ArgumentValidation.CheckEmpty(nameof(name), name);

            XmlElement element = parentNode.OwnerDocument.CreateElement(name);
            parentNode.AppendChild(element);
            return element;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentNode"></param>
        /// <param name="elementName"></param>
        /// <returns></returns>
        public static XmlElement EnsureElement(XmlElement parentNode, string elementName)
        {
            ArgumentValidation.CheckNull(nameof(parentNode), parentNode);
            ArgumentValidation.CheckNull($"{nameof(parentNode)}.{nameof(parentNode.OwnerDocument)}", parentNode.OwnerDocument);
            ArgumentValidation.CheckEmpty(nameof(elementName), elementName);

            XmlNode result = parentNode.SelectSingleNode(elementName);
            if (result == null)
            {
                result = parentNode.OwnerDocument.CreateElement(elementName);
                parentNode.AppendChild(result);
            }
            return (XmlElement)result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentNode"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        public static XmlComment EnsureComment(XmlElement parentNode, string comment)
        {
            ArgumentValidation.CheckNull(nameof(parentNode), parentNode);
            ArgumentValidation.CheckNull($"{nameof(parentNode)}.{nameof(parentNode.OwnerDocument)}", parentNode.OwnerDocument);
            ArgumentValidation.CheckEmpty(nameof(comment), comment);

            XmlComment xmlComment = parentNode.OwnerDocument.CreateComment(comment);
            parentNode.AppendChild(xmlComment);
            return xmlComment;
        }

        /// <summary>
        /// 加入属性
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static XmlAttribute AddAttribute(XmlNode xmlNode, string name, string value)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckEmpty(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(value), value);

            XmlAttribute attr = xmlNode.OwnerDocument.CreateAttribute(name);
            attr.Value = value;
            xmlNode.Attributes.Append(attr);
            return attr;
        }

        /// <summary>
        /// 设置属性（没有属性时自动创建）
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static XmlAttribute SetAttribute(XmlNode xmlNode, string name, string value)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckEmpty(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(value), value);

            XmlAttribute attr = xmlNode.Attributes[name];
            if (attr == null)
            {
                attr = xmlNode.OwnerDocument.CreateAttribute(name);
                xmlNode.Attributes.Append(attr);
            }
            attr.Value = value;
            return attr;
        }

        /// <summary>
        /// 读取属性值，没有属性时抛出异常
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <returns></returns>
        public static string ReadAttr(XmlNode xmlNode, string attrName)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckNull(nameof(attrName), attrName);

            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                throw new EaException(String.Format("在节点“{0}”上找不到名为“{1}”的属性。", GetNodePath(xmlNode), attrName));
            }
            return attribute.Value;
        }

        /// <summary>
        /// 读取属性值，没有属性时返回默认值
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public static string ReadAttr(XmlNode xmlNode, string attrName, string defaultValue)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckNull(nameof(attrName), attrName);

            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                return defaultValue;
            }
            return attribute.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public static bool ReadAttrBoolean(XmlNode xmlNode, string attrName, bool _default)
        {
            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                return _default;
            }
            return Plain.DeserializeBoolean(attribute.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public static Int32 ReadAttrInt32(XmlNode xmlNode, string attrName, Int32 _default)
        {
            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                return _default;
            }
            return Plain.DeserializeInt32(attribute.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public static Int64 ReadAttrInt64(XmlNode xmlNode, string attrName, Int64 _default)
        {
            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                return _default;
            }
            return Plain.DeserializeInt64(attribute.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public static DateTime ReadAttrDateTime(XmlNode xmlNode, string attrName, DateTime _default)
        {
            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                return _default;
            }
            return Plain.DeserializeDateTime(attribute.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="attrName"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        public static DateTimeOffset ReadAttrDateTimeOffset(XmlNode xmlNode, string attrName, DateTimeOffset _default)
        {
            XmlAttribute attribute = xmlNode.Attributes[attrName];
            if (attribute == null)
            {
                return _default;
            }
            return Plain.DeserializeDateTimeOffset(attribute.Value);
        }

        /// <summary>
        /// 获取节点路径（用于标注位置）
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        private static string GetNodePath(XmlNode node)
        {
            XmlNode current = node;
            List<string> names = new List<string>();
            while (current != null && !String.IsNullOrEmpty(current.LocalName))
            {
                names.Insert(0, current.LocalName);
                current = current.ParentNode;
            }
            return String.Join("/", names.ToArray());
        }

        #region 根据路径读取属性值

        /// <summary>
        /// 读取属性值
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="xPath"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        /// <remarks>
        /// XPath范例：ElementName1/ElementName2、ElementName1/ElementName2/@Attr1、@Attr1
        /// </remarks>
        public static string ReadAttrByPath(XmlNode xmlNode, string xPath, string _default)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckNull(nameof(xPath), xPath);

            XmlAttribute attribute = (XmlAttribute) xmlNode.SelectSingleNode(xPath);
            return attribute == null ? _default : attribute.Value;
        }

        /// <summary>
        /// 读取属性值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="xmlNode"></param>
        /// <param name="xPath"></param>
        /// <returns></returns>
        /// <remarks>
        /// XPath范例：ElementName1/ElementName2、ElementName1/ElementName2/@Attr1、@Attr1
        /// </remarks>
        public static T ReadAttrByPath<T>(IRunningContext runningContext, XmlNode xmlNode, string xPath)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckNull(nameof(xPath), xPath);

            XmlAttribute attribute = (XmlAttribute) xmlNode.SelectSingleNode(xPath);
            if (attribute != null)
            {
                return runningContext.Plain.Deserialize<T>(attribute.Value);
            }
            throw new EaException(String.Format("找不到路径为“{0}”的节点。", xPath));
        }

        /// <summary>
        /// 读取属性值 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="xmlNode"></param>
        /// <param name="xPath"></param>
        /// <param name="_default"></param>
        /// <returns></returns>
        /// <remarks>
        /// XPath范例：ElementName1/ElementName2、ElementName1/ElementName2/@Attr1、@Attr1
        /// </remarks>
        public static T ReadAttrByPath<T>(IRunningContext runningContext, XmlNode xmlNode, string xPath, T _default)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckNull(nameof(xPath), xPath);
            XmlAttribute attribute = (XmlAttribute) xmlNode.SelectSingleNode(xPath);
            try
            {
                if (attribute != null)
                {
                    return runningContext.Plain.Deserialize<T>(attribute.Value);
                }
                return _default;
            }
            catch
            {
                return _default;
            }
        }

        #endregion

        /// <summary>
        /// 读取值
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="xPath">XPath，为空表示本节点</param>
        /// <returns></returns>
        /// <remarks>
        /// XPath范例：ElementName1/ElementName2
        /// </remarks>
        public static string ReadElementInnerText(XmlNode xmlNode, string xPath)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            XmlElement xmlElement = (XmlElement)(string.IsNullOrEmpty(xPath) ? xmlNode : xmlNode.SelectSingleNode(xPath));
            if (xmlElement == null)
            {
                throw new EaException(String.Format("找不到路径为“{0}”的节点。", xPath));
            }
            return xmlElement.InnerText;
        }

        /// <summary>
        /// 读取值
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="xPath">XPath，为空表示本节点</param>
        /// <param name="_default"></param>
        /// <returns></returns>
        /// <remarks>
        /// XPath范例：ElementName1/ElementName2
        /// </remarks>
        public static string ReadElementInnerText(XmlNode xmlNode, string xPath, string _default)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);

            XmlElement xmlElement = (XmlElement) (string.IsNullOrEmpty(xPath) ? xmlNode : xmlNode.SelectSingleNode(xPath));
            return xmlElement == null ? _default : xmlElement.InnerText;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlWriter"></param>
        /// <param name="elementName"></param>
        /// <param name="data"></param>
        public static void XmlWriteCDate(XmlWriter xmlWriter, string elementName, string data)
        {
            ArgumentValidation.CheckNull(nameof(xmlWriter), xmlWriter);
            ArgumentValidation.CheckEmpty(nameof(elementName), elementName);
            xmlWriter.WriteStartElement(elementName);
            xmlWriter.WriteCData(data);
            xmlWriter.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reader"></param>
        /// <returns></returns>
        public static XmlElement GetXmlElement(XmlReader reader)
        {
            ArgumentValidation.CheckNull(nameof(reader), reader);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(reader);
            return xmlDoc.DocumentElement;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="indent"></param>
        /// <returns></returns>
        public static XmlWriterSettings CreateSettings(int indent)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = new string(' ', indent);
            return settings;
        }

        /// <summary>
        /// 创建XML写入器
        /// </summary>
        /// <param name="sw"></param>
        /// <param name="indent"></param>
        /// <returns></returns>
        public static XmlWriter CreateWriter(EncodingStringWriter sw, int indent)
        {
            if (indent > 0)
            {
                return XmlWriter.Create(sw, CreateSettings(indent));
            }
            return XmlWriter.Create(sw);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlDoc"></param>
        /// <param name="indent"></param>
        /// <returns></returns>
        public static string Format(XmlDocument xmlDoc, int indent)
        {
            return Format(xmlDoc, indent, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="indent"></param>
        /// <param name="omitXmlDeclaration"></param>
        /// <returns></returns>
        public static string Format(XmlNode xmlNode, int indent, bool omitXmlDeclaration)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);

            EncodingStringWriter sw = new EncodingStringWriter();
            XmlWriterSettings settings = new XmlWriterSettings();
            if (indent > 0)
            {
                settings.Indent = true;
                settings.IndentChars = new string(' ', indent);
            }
            settings.OmitXmlDeclaration = omitXmlDeclaration;
            using (XmlWriter writer = XmlWriter.Create(sw, settings))
            {
                xmlNode.WriteTo(writer);
                writer.Flush();
            }

            return sw.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static string Serialize(Kernel kernel, object instance)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return instance == null ? null : new XmlSerializer(XmlClass.GetPool(kernel)).Serialize(kernel, instance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <param name="indent"></param>
        /// <param name="omitXmlDeclaration"></param>
        /// <returns></returns>
        public static string Serialize(Kernel kernel, object instance, int indent, bool omitXmlDeclaration)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return Serialize(kernel, instance, indent, omitXmlDeclaration, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <param name="indent"></param>
        /// <param name="omitXmlDeclaration"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        public static string Serialize(Kernel kernel, object instance, int indent, bool omitXmlDeclaration, string comment)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            if (instance == null)
            {
                return null;
            }

            EncodingStringWriter sw = new EncodingStringWriter();
            XmlWriterSettings settings = new XmlWriterSettings();
            if (indent > 0)
            {
                settings.Indent = true;
                settings.IndentChars = new string(' ', indent);
            }
            settings.OmitXmlDeclaration = omitXmlDeclaration;
            using (XmlWriter writer = XmlWriter.Create(sw, settings))
            {
                new XmlSerializer(XmlClass.GetPool(kernel)).SetComment(comment).Serialize(kernel, writer, instance);
            }

            return sw.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="xml"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static T Deserialize<T>(Kernel kernel, string xml, XmlDeserializationOptions options = null)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(xml), xml);
            return new XmlDeserializer(XmlClass.GetPool(kernel), options, null).Deserialize<T>(kernel, xml);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="xml"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static object Deserialize(Kernel kernel, string xml, XmlDeserializationOptions options = null)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(xml), xml);
            return new XmlDeserializer(XmlClass.GetPool(kernel), options, null).Deserialize(kernel, xml);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static T Clone<T>(Kernel kernel, T instance)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            if (Equals(instance, default(T)))
            {
                return default(T);
            }

            return (T) new XmlCloner(XmlClass.GetPool(kernel)).Clone(kernel, instance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public static object Clone(Kernel kernel, object instance)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(instance), instance);
            return new XmlCloner(XmlClass.GetPool(kernel)).Clone(kernel, instance);
        }

        /// <summary>
        /// 创建范例数据
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static object CreateSample(Kernel kernel, Type type)
        {
            object instance = kernel.CreateInstance(type);
            XmlClassPool xmlClassPool = XmlClass.GetPool(kernel);
            XmlClass xmlClass = xmlClassPool.Get(type);
            xmlClass.InternalFillSample(kernel, xmlClassPool, instance);
            return instance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        /// <param name="xPath"></param>
        /// <returns></returns>
        public static string Peek(XmlNode xmlNode, string xPath)
        {
            ArgumentValidation.CheckNull(nameof(xmlNode), xmlNode);
            ArgumentValidation.CheckNull(nameof(xPath), xPath);

            XmlNode targetNode = xmlNode.SelectSingleNode(xPath);
            if (targetNode == null)
            {
                return null;
            }

            XmlAttribute attr = targetNode as XmlAttribute;
            if (attr != null)
            {
                return attr.Value;
            }

            XmlElement element = targetNode as XmlElement;
            if (element != null)
            {
                return element.InnerText;
            }

            return null;
        }
    }
}