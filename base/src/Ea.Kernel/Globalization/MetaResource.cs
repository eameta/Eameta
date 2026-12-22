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
using System.Xml;
using Ea.Meta;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResource
    {
        private readonly MetaStoreType storeType;
        private readonly string path;
        private MetaResourceItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="path"></param>
        public MetaResource(MetaStoreType storeType, string path)
        {
            this.storeType = storeType;
            this.path = path;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaStoreType StoreType
        {
            get { return storeType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Path
        {
            get { return path; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string GetString(string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            MetaResourceItem item;
            if (Items.TryGet(name, out item))
            {
                MetaResourceStringItem stringItem = item as MetaResourceStringItem;
                if (stringItem != null)
                {
                    return stringItem.Value;
                }
            }
            return null;
        }

        /// <summary>
        /// 判断资源XML中是否有资源项的名称包含指定文本
        /// </summary>
        /// <param name="xml">资源XML</param>
        /// <param name="value">要查找的文本</param>
        /// <returns></returns>
        public static bool ContainsItemName(string xml, string value)
        {
            ArgumentValidation.CheckNull(nameof(xml), xml);
            ArgumentValidation.CheckNull(nameof(value), value);

            foreach (string name in GetItemNames(xml))
            {
                if (name.Contains(value))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 替换资源XML中资源项名称包含的指定文本（只替换资源项名称，不替换显示值）
        /// </summary>
        /// <param name="xml">资源XML</param>
        /// <param name="oldValue">原文本</param>
        /// <param name="newValue">新文本</param>
        /// <returns></returns>
        public static string ReplaceItemName(string xml, string oldValue, string newValue)
        {
            ArgumentValidation.CheckNull(nameof(xml), xml);
            ArgumentValidation.CheckNull(nameof(oldValue), oldValue);
            ArgumentValidation.CheckNull(nameof(newValue), newValue);

            string result = xml;
            foreach (string name in GetItemNames(xml))
            {
                if (name.Contains(oldValue))
                {
                    // 按完整的属性值做精确替换，避免改变资源XML的缩进、换行等格式
                    result = result.Replace("name=\"" + name + "\"", "name=\"" + name.Replace(oldValue, newValue) + "\"");
                }
            }
            return result;
        }

        /// <summary>
        /// 获取资源XML中所有资源项的名称
        /// </summary>
        /// <param name="xml">资源XML</param>
        /// <returns></returns>
        private static List<string> GetItemNames(string xml)
        {
            List<string> names = new List<string>();
            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.LoadXml(xml);
            }
            catch (XmlException)
            {
                // 内容不是合法的资源XML时，不作为资源项处理
                return names;
            }

            XmlNode root = xmlDoc.DocumentElement;
            if (root == null)
            {
                return names;
            }

            foreach (XmlNode childNode in root.ChildNodes)
            {
                if (childNode.Attributes == null)
                {
                    continue;
                }

                XmlAttribute nameAttribute = childNode.Attributes["name"];
                if (nameAttribute != null)
                {
                    names.Add(nameAttribute.Value);
                }
            }
            return names;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaResourceItemCollection Items
        {
            get { return items ?? (items = new MetaResourceItemCollection()); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xml"></param>
        internal void LoadXml(string xml)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);

            XmlNode root = xmlDoc.DocumentElement;
            if (root == null)
            {
                return;
            }

            MetaResourceItemCollection collection = Items;
            foreach (XmlNode childNode in root.ChildNodes)
            {
                if (childNode.Attributes == null)
                {
                    return;
                }

                string type = childNode.Attributes["type"].Value;
                string name = childNode.Attributes["name"].Value;

                MetaResourceItem item;
                switch(type)
                {
                    case MetaResourceStringItem.XML_TYPE:
                        item = new MetaResourceStringItem(name);
                        break;

                    case MetaResourceFileItem.XML_TYPE:
                        item = new MetaResourceFileItem(name);
                        break;

                    default:
                        throw new NotSupportedException();
                }
                item.LoadXml(childNode);
                collection.Add(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void WriteXml(XmlWriter writer)
        {
            writer.WriteStartElement("root");
            foreach (MetaResourceItem item in Items)
            {
                item.WriteXml(writer);
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public MetaItem ToMetaItem(int lcid)
        {
            MetaItem metaItem = new MetaItem(storeType, path, lcid);

            EncodingStringWriter sw = new EncodingStringWriter(Encoding.UTF8);
            XmlWriter writer = XmlUtil.CreateWriter(sw, 3);
            WriteXml(writer);
            writer.Flush();

            metaItem.SetContent(sw.ToString(), true);
            return metaItem;
        }
    }
}
