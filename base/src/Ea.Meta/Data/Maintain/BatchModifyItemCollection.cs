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

using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BatchModifyItem), false)]
    public sealed class BatchModifyItemCollection: IEnumerable<BatchModifyItem>, IXmlEnumerable
    {
        private readonly BatchModification owner;
        private readonly Dictionary<string, BatchModifyItem> dictionary = new Dictionary<string, BatchModifyItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BatchModifyItemCollection(BatchModification owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(BatchModifyItem item)
        {
            dictionary.Add(item.FieldName, item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((BatchModifyItem)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        public void Remove(string fieldName)
        {
            dictionary.Remove(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<BatchModifyItem> IEnumerable<BatchModifyItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
