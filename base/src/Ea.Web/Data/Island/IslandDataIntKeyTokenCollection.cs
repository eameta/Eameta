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
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(IslandDataIntKeyToken))]
    public sealed class IslandDataIntKeyTokenCollection: IEnumerable<IslandDataIntKeyToken>, IXmlEnumerable
    {
        private readonly Dictionary<DataIntKey, IslandDataIntKeyToken> dictionary = new Dictionary<DataIntKey, IslandDataIntKeyToken>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        public void Add(IslandDataIntKeyToken token)
        {
            ArgumentValidation.CheckNull(nameof(token), token);
            dictionary.Add(token.DataIntKey, token);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((IslandDataIntKeyToken) item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataIntKey"></param>
        /// <returns></returns>
        public bool Contains(DataIntKey dataIntKey)
        {
            return dictionary.ContainsKey(dataIntKey);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>1</filterpriority>
        public IEnumerator<IslandDataIntKeyToken> GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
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
            return GetEnumerator();
        }
    }
}
