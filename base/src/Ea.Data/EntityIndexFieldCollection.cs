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

using Ea.Collections;
using Ea.Security;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(EntityIndexField))]
    public sealed class EntityIndexFieldCollection: IEnumerable<EntityIndexField>, IXmlEnumerable, IClearBatchAdd
    {
        private readonly List<EntityIndexField> list = new List<EntityIndexField>();
        private readonly Dictionary<string, EntityIndexField> dict = new Dictionary<string, EntityIndexField>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="indexField"></param>
        public void Add(EntityIndexField indexField)
        {
            ArgumentValidation.CheckNull(nameof(indexField), indexField);
            dict.Add(indexField.FieldName, indexField);
            list.Add(indexField);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((EntityIndexField)item);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            list.Clear();
            dict.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        void IClearBatchAdd.BatchAdd(IEnumerable enumerable)
        {
            foreach(object item in enumerable)
            {
                Add((EntityIndexField)item);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        internal void AddFields(StringBuilder builder)
        {
            foreach(EntityIndexField indexField in list)
            {
                builder.Append(indexField.FieldName).Append(indexField.IsDesc ? " DESC" : " ASC").AppendLine();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<EntityIndexField> IEnumerable<EntityIndexField>.GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
