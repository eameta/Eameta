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
using System.Linq;
using System.Text;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(IslandCalcMapItem))]
    public sealed class IslandCalcMap : IEnumerable<IslandCalcMapItem>, IXmlEnumerable, IXmlIgnoreDynamic
    {
        private readonly Dictionary<string, IslandCalcMapItem> sourcePrefixDict = new ();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool TryGetBySourcePrefix(string sourcePrefix, out IslandCalcMapItem item)
        {
            return sourcePrefixDict.TryGetValue(sourcePrefix, out item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((IslandCalcMapItem) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="calcMapItem"></param>
        public void Add(IslandCalcMapItem calcMapItem)
        {
            ArgumentValidation.CheckNull(nameof(calcMapItem), calcMapItem);
            sourcePrefixDict[calcMapItem.SourcePrefix] = calcMapItem;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => sourcePrefixDict.Values.Count;
        }

        /// <summary>
        /// 简单映射可忽略
        /// </summary>
        public bool IsXmlIgnore => Count == 0;

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>1</filterpriority>
        public IEnumerator<IslandCalcMapItem> GetEnumerator()
        {
            return sourcePrefixDict.Values.GetEnumerator();
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator"/> object that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return sourcePrefixDict.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        void IXmlEnumerable.Add(object item)
        {
            Add((IslandCalcMapItem) item);
        }
    }
}
