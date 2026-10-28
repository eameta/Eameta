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
    public sealed class MetaResourceFileItem : MetaResourceItem
    {
        internal const string XML_TYPE = "File";

        private byte[] value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public MetaResourceFileItem(string name)
            : base(name)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public byte[] Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        internal override void LoadXml(XmlNode root)
        {
            string base64Value = XmlUtil.ReadElementInnerText(root, "value", null);
            value = Convert.FromBase64String(base64Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void WriteChildXml(XmlWriter writer)
        {
            writer.WriteStartElement("value");
            writer.WriteBase64(value, 0, value.Length);
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string XmlTypeName
        {
            get { return XML_TYPE; }
        }
    }
}
