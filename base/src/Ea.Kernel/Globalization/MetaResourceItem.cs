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

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class MetaResourceItem
    {
        private readonly string name;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        protected MetaResourceItem(string name)
        {
            this.name = name;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        internal abstract void LoadXml(XmlNode root);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        internal void WriteXml(XmlWriter writer)
        {
            writer.WriteStartElement("data");
            writer.WriteAttributeString("type", XmlTypeName);
            writer.WriteAttributeString("name", name);
            WriteChildXml(writer);
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected abstract void WriteChildXml(XmlWriter writer);

        /// <summary>
        /// 
        /// </summary>
        protected abstract string XmlTypeName
        {
            get;
        }
    }
}
