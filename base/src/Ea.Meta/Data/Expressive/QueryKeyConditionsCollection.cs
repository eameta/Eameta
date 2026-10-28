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
    [XmlEnumerable(typeof(QueryKeyConditions), false)]
    public class QueryKeyConditionsCollection: IEnumerable<QueryKeyConditions>, IXmlEnumerable
    {
        private Dictionary<string, QueryKeyConditions> keyDictionary = new Dictionary<string, QueryKeyConditions>();

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public QueryConditions QueryConditions
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => keyDictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((QueryKeyConditions)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyConditions"></param>
        public void Add(QueryKeyConditions keyConditions)
        {
            ArgumentValidation.CheckNull(nameof(keyConditions), keyConditions);
            keyDictionary.Add(keyConditions.Key, keyConditions);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="condition"></param>
        public void Add(string key, Expression condition)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            ArgumentValidation.CheckNull(nameof(condition), condition);

            QueryKeyConditions keyConditions;
            if (!keyDictionary.TryGetValue(key, out keyConditions))
            {
                keyDictionary.Add(key, keyConditions = new QueryKeyConditions() { Key = key });
            }
            keyConditions.Conditions.Add(condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="displayName"></param>
        public void SetDisplayName(string key, string displayName)
        {
            ArgumentValidation.CheckEmpty(nameof(key), key);
            QueryKeyConditions keyConditions;
            if (keyDictionary.TryGetValue(key, out keyConditions))
            {
                keyConditions.DisplayName = displayName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            keyDictionary.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Contains(string key)
        {
            ArgumentValidation.CheckNull(nameof(key), key);
            return keyDictionary.ContainsKey(key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<QueryKeyConditions> IEnumerable<QueryKeyConditions>.GetEnumerator()
        {
            return keyDictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return keyDictionary.Values.GetEnumerator();
        }
    }
}
