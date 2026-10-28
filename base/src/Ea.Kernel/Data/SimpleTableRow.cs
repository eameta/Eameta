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
using Ea.Properties;
using ProtoBuf;

namespace Ea.Data
{
    /// <summary>
    /// 简单表行
    /// </summary>
    [ProtoContract]
    public sealed class SimpleTableRow
    {
        private readonly SimpleTableDefine tableDefine;
        private readonly object[] values;
        private Dictionary<string, object> items;

        /// <summary>
        /// 
        /// </summary>
        private SimpleTableRow()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableDefine"></param>
        internal SimpleTableRow(SimpleTableDefine tableDefine)
        {
#if DEBUG
            Debug.AssertIsNotNull(tableDefine);
#endif
            this.tableDefine = tableDefine;
            values = new object[tableDefine.Count];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableDefine"></param>
        /// <param name="values"></param>
        internal SimpleTableRow(SimpleTableDefine tableDefine, object[] values)
        {
#if DEBUG
            Debug.AssertIsNotNull(tableDefine);
            Debug.AssertIsNotNull(values);
            Debug.Assert(tableDefine.Count == values.Length);
#endif
            this.tableDefine = tableDefine;
            this.values = values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableDefine"></param>
        /// <param name="row"></param>
        internal SimpleTableRow(SimpleTableDefine tableDefine, SimpleTableRow row)
        {
#if DEBUG
            Debug.AssertIsNotNull(tableDefine);
            Debug.AssertIsNotNull(row);
            Debug.Assert(tableDefine.DataName == row.TableDefine.DataName);
            Debug.Assert(tableDefine.Count == row.values.Length);
#endif
            this.tableDefine = tableDefine;
            values = new object[tableDefine.Count];
            Array.Copy(row.values, 0, values, 0, values.Length);
            if (row.items != null)
            {
                items = new Dictionary<string, object>(row.items);
            }
        }

        /// <summary>
        /// 数据表定义
        /// </summary>
        public SimpleTableDefine TableDefine
        {
            get { return tableDefine; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public object this[int index]
        {
            get { return values[index]; }
            set { values[index] = FilterEnum(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public object this[string fieldName]
        {
            get
            {
                ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
                return values[TableDefine.IndexOf(fieldName)];
            }
            set
            {
                ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
                values[TableDefine.IndexOf(fieldName)] = FilterEnum(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static object FilterEnum(object value)
        {
            if (value != null && value.GetType().IsEnum)
            {
                return (int) value;
            }
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public T Get<T>(string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);
            try
            {
                return (T) values[TableDefine.IndexOf(fieldName)];
            }
            catch(InvalidCastException ex)
            {
                throw new SimpleTableException(Formatter.String(Resources.Ex_Ea_Data_SimpleTableRow_Get_InvalidCast, TableDefine.DataName, fieldName, typeof (T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, object> Items
        {
            get { return items ??= new Dictionary<string, object>(); }
        }

        #region Xml加载和写入

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="rootNode"></param>
        public void Load(Kernel kernel, XmlNode rootNode)
        {
            XmlNodeList nodeList = rootNode.SelectNodes("Item");
            if (nodeList == null)
            {
                return;
            }

            for (int i = 0; i < nodeList.Count; i++)
            {
                SimpleTableField field = TableDefine.GetField(i);
                object value = kernel.Plain.Deserialize(field.DataType, nodeList[i].Attributes["Value"].Value);
                this[field.Name] = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="writer"></param>
        public void WriteXml(Kernel kernel, XmlWriter writer)
        {
            writer.WriteStartElement("Row");
            for (int i = 0; i < values.Length; i++)
            {
                writer.WriteStartElement("Item");
                writer.WriteAttributeString("Value", kernel.Plain.Serialize(values[i]));
                writer.WriteEndElement();
            }
            writer.WriteEndElement();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleTableRow Clone()
        {
            return new SimpleTableRow(TableDefine.Clone(), this);
        }
    }
}