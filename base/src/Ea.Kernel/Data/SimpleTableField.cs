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
using System.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 简单表字段定义
    /// </summary>
    [Serializable]
    public sealed class SimpleTableField
    {
        private readonly string name;
        private readonly Type dataType;

        /// <summary>
        /// Initializes a new instance of the <see cref="SimpleTableField"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="dataType">Type of the data.</param>
        public SimpleTableField(string name, Type dataType)
        {
            this.name = name;
            this.dataType = dataType;
        }

        /// <summary>
        /// 字段名
        /// </summary>
        public string Name
        {
            get { return name; }
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public Type DataType
        {
            get { return dataType; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        /// <returns></returns>
        internal static SimpleTableField Parse(XmlNode rootNode)
        {
#if DEBUG
            Debug.AssertIsNotNull(rootNode);
#endif
            string fieldName = rootNode.Attributes["Name"].Value;
            Type dataType = Type.GetType(rootNode.Attributes["DataType"].Value);
            return new SimpleTableField(fieldName, dataType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteXml(XmlWriter writer)
        {
#if DEBUG
            Debug.AssertIsNotNull(writer);
#endif
            writer.WriteStartElement("Field");
            writer.WriteAttributeString("Name", Name);
            writer.WriteAttributeString("DataType", DataType.FullName);
            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleTableField Clone()
        {
            return new SimpleTableField(name, dataType);
        }
    }
}