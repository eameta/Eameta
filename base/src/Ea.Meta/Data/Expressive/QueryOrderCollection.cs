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

using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(QueryOrder), false)]
    public class QueryOrderCollection: IEnumerable<QueryOrder>, IXmlEnumerable
    {
        private readonly Dictionary<int, QueryOrder> ordinalDictionary = new Dictionary<int, QueryOrder>();
        private readonly List<QueryOrder> sortedList = new List<QueryOrder>();

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public QueryOrders QueryOrders
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => ordinalDictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((QueryOrder)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        public void Add(QueryOrder order)
        {
            ArgumentValidation.CheckNull(nameof(order), order);
            ordinalDictionary.Add(order.Ordinal, order);
            sortedList.Add(order);
            Sort();
            order.FixOrdinal();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        public void Append(Order order)
        {
            ArgumentValidation.CheckNull(nameof(order), order);
            Add(new QueryOrder() { Order = order, Ordinal = GetNextOrdinal() });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="old"></param>
        /// <param name="_new"></param>
        public void Exchange(QueryOrder old, QueryOrder _new)
        {
            if (!ordinalDictionary.ContainsKey(old.Ordinal))
            {
                return;
            }

            Remove(old.Ordinal);
            Add(_new);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetNextOrdinal()
        {
            if (Count > 0)
            {
                return sortedList.Last().Ordinal + 1;
            }
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            ordinalDictionary.Clear();
            sortedList.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ordinal"></param>
        /// <returns></returns>
        public bool Remove(int ordinal)
        {
            if (ordinalDictionary.TryGetValue(ordinal, out QueryOrder order))
            {
                ordinalDictionary.Remove(ordinal);
                sortedList.Remove(order);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 刷新排序
        /// </summary>
        public void Refresh()
        {
            Sort();
        }

        /// <summary>
        /// 
        /// </summary>
        private void Sort()
        {
            sortedList.Sort((order1, order2) =>
            {
                return Comparer<int>.Default.Compare(order1.Ordinal, order2.Ordinal);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<QueryOrder> IEnumerable<QueryOrder>.GetEnumerator()
        {
            return sortedList.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return sortedList.GetEnumerator();
        }
    }
}
