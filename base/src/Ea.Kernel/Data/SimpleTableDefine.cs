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
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 简单表定义
    /// </summary>
    [Serializable]
    public sealed class SimpleTableDefine : IEnumerable<SimpleTableField>, ICollection<SimpleTableField>
    {
        private readonly List<SimpleTableField> fields = new List<SimpleTableField>();
        private readonly Dictionary<string, int> fieldIndexes = new Dictionary<string, int>();

        /// <summary>
        /// 
        /// </summary>
        public SimpleTableDefine()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableDefine"></param>
        private SimpleTableDefine(SimpleTableDefine tableDefine)
        {
            DataName = tableDefine.DataName;
            fields.Capacity = tableDefine.fields.Count;
            foreach (SimpleTableField field in tableDefine.fields)
            {
                fields.Add(field.Clone());
            }
            fieldIndexes = new Dictionary<string, int>(tableDefine.fieldIndexes);
        }

        /// <summary>
        /// 数据名称
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 获取字段对应的索引
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int IndexOf(string fieldName)
        {
            try
            {
                return fieldIndexes[fieldName];
            }
            catch (KeyNotFoundException ex)
            {
                throw new InvalidDataException(String.Format("找不到名为“{0}”的字段", fieldName), ex);
            }
        }

        /// <summary>
        /// 字段数
        /// </summary>
        public int Count => fields.Count;

        /// <summary>
        /// 
        /// </summary>
        bool ICollection<SimpleTableField>.IsReadOnly => false;

        /// <summary>
        /// 加入字段
        /// </summary>
        /// <param name="field"></param>
        public void Add(SimpleTableField field)
        {
            fieldIndexes.Add(field.Name, fields.Count);
            fields.Add(field);
        }

        /// <summary>
        /// 获取指定索引处的字段
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public SimpleTableField GetField(int index)
        {
            return fields[index];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public SimpleTableField GetField(string fieldName)
        {
            return fields[fieldIndexes[fieldName]];
        }

        /// <summary>
        /// 解析
        /// </summary>
        /// <param name="rootNode"></param>
        public static SimpleTableDefine Parse(XmlNode rootNode)
        {
            SimpleTableDefine tableDefine = new SimpleTableDefine();
            tableDefine.DataName = rootNode.Attributes["DataName"].Value;
            foreach (XmlNode childNode in rootNode.SelectNodes("Field"))
            {
                tableDefine.Add(SimpleTableField.Parse(childNode));
            }
            return tableDefine;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        public void WriteXml(XmlWriter writer)
        {
            writer.WriteStartElement(nameof(SimpleTableDefine));
            writer.WriteAttributeString(nameof(DataName), DataName);
            foreach (SimpleTableField field in fields)
            {
                field.WriteXml(writer);
            }
            writer.WriteEndElement();
        }

        #region IEnumerable<SimpleTableField> 成员

        IEnumerator<SimpleTableField> IEnumerable<SimpleTableField>.GetEnumerator()
        {
            return fields.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return fields.GetEnumerator();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SimpleTableDefine Clone()
        {
            return new SimpleTableDefine(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        void ICollection<SimpleTableField>.Clear()
        {
            fields.Clear();
            fieldIndexes.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        bool ICollection<SimpleTableField>.Contains(SimpleTableField item)
        {
            return fields.Contains(item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        /// <param name="arrayIndex"></param>
        /// <exception cref="NotImplementedException"></exception>
        void ICollection<SimpleTableField>.CopyTo(SimpleTableField[] array, int arrayIndex)
        {
            fields.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        bool ICollection<SimpleTableField>.Remove(SimpleTableField item)
        {
            fieldIndexes.Remove(item.Name);
            return fields.Remove(item);
        }
    }
}