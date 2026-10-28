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

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceItemCollection: IEnumerable<MetaResourceItem>
    {
        private readonly Dictionary<string, MetaResourceItem> dictionary = new Dictionary<string, MetaResourceItem>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(MetaResourceItem item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary.Add(item.Name, item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Set(MetaResourceItem item)
        {
            ArgumentValidation.CheckNull("item", item);
            dictionary[item.Name] = item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public MetaResourceItem Delete(string name)
        {
            ArgumentValidation.CheckNull("name", name);
            MetaResourceItem item;
            if (dictionary.TryGetValue(name, out item))
            {
                dictionary.Remove(name);
                return item;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGet(string name, out MetaResourceItem item)
        {
            ArgumentValidation.CheckNull("name", name);
            return dictionary.TryGetValue(name, out item);
        }

        IEnumerator<MetaResourceItem> IEnumerable<MetaResourceItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
