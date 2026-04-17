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
    /// 简单数据表
    /// </summary>
    [ProtoContract]
    public sealed class SimpleTable
    {
        [ProtoMember(1)]
        private readonly List<SimpleTableRow> rows;

        /// <summary>
        /// 
        /// </summary>
        private SimpleTable()
        {
        }

        /// <summary>
        /// 简单数据表
        /// </summary>
        /// <param name="define"></param>
        public SimpleTable(SimpleTableDefine define)
        {
            ArgumentValidation.CheckNull(nameof(define), define);
            Define = define;
            rows = new List<SimpleTableRow>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        private SimpleTable(SimpleTable source)
        {
            Define = source.Define.Clone();
            rows = new List<SimpleTableRow>(source.Rows.Count);
            foreach(SimpleTableRow row in source.Rows)
            {
                rows.Add(new SimpleTableRow(Define, row));
            }
            if (source.PagingInfo != null)
            {
                PagingInfo = source.PagingInfo;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(2)]
        public SimpleTableDefine Define
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<SimpleTableRow> Rows
        {
            get { return rows.AsReadOnly(); }
        }

        /// <summary>
        /// 去掉最后一个（用于优化查询）
        /// </summary>
        public void RemoveLast()
        {
            if (rows.Count > 0)
            {
                rows.RemoveAt(rows.Count - 1);
            }
        }

        /// <summary>
        /// 获取唯一行，没有时返回空，有多行时抛出异常
        /// </summary>
        public SimpleTableRow UniqueRow()
        {
            if (rows.Count == 0)
            {
                return null;
            }
            if (rows.Count > 1)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Data_SimpleTable_TooMuchRowsWhenUnique, rows.Count));
            }
            return rows[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleTableRow FirstRow()
        {
            return rows.Count == 0 ? null : rows[0];
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        public PagingInfo PagingInfo
        {
            get;
            set;
        }

        /// <summary>
        /// 创建行（并自动加入行集合）
        /// </summary>
        /// <returns></returns>
        public SimpleTableRow CreateRow()
        {
            SimpleTableRow row = new SimpleTableRow(Define);
            rows.Add(row);
            return row;
        }

        /// <summary>
        /// 加入行
        /// </summary>
        /// <param name="row"></param>
        public void AddRow(SimpleTableRow row)
        {
            rows.Add(row);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="rootNode"></param>
        /// <returns></returns>
        public static SimpleTable Parse(Kernel kernel, XmlNode rootNode)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            ArgumentValidation.CheckNull("rootNode", rootNode);

            SimpleTableDefine define = SimpleTableDefine.Parse(rootNode.SelectSingleNode("SimpleTableDefine"));
            SimpleTable table = new SimpleTable(define);
            foreach (XmlNode childNode in rootNode.SelectNodes("Rows/Row"))
            {
                SimpleTableRow row = table.CreateRow();
                row.Load(kernel, childNode);
            }
            return table;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string ToXml(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);

            EncodingStringWriter esw = new EncodingStringWriter();
            XmlWriter writer = XmlUtil.CreateWriter(esw, 3);
            WriteXml(kernel, writer);
            writer.Flush();
            return esw.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="writer"></param>
        public void WriteXml(Kernel kernel, XmlWriter writer)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            ArgumentValidation.CheckNull("writer", writer);

            writer.WriteStartElement("SimpleTable");

            Define.WriteXml(writer);

            writer.WriteStartElement("Rows");
            foreach (SimpleTableRow row in Rows)
            {
                row.WriteXml(kernel, writer);
            }
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleTable Clone()
        {
            return new SimpleTable(this);
        }
    }
}