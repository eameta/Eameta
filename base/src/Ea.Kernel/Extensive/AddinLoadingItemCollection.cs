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
using System.Text;
using Ea;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public sealed class AddinLoadingItemCollection : IEnumerable<AddinLoadingItem>
    {
        private readonly Dictionary<Comb, AddinLoadingItem> dictionary = new Dictionary<Comb, AddinLoadingItem>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add( AddinLoadingItem item )
        {
            ArgumentValidation.CheckNull( "item", item );
            dictionary.Add( item.Id, item );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinId"></param>
        public void Remove( Comb addinId )
        {
            dictionary.Remove( addinId );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addinId"></param>
        /// <returns></returns>
        public bool Contains( Comb addinId )
        {
            return dictionary.ContainsKey( addinId );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<AddinLoadingItem> IEnumerable<AddinLoadingItem>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
