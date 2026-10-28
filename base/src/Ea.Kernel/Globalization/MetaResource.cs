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
