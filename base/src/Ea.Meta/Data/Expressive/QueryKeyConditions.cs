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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 由提供者提供的条件集合
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("627a7e03-bfc3-4cd5-a436-da5f61b12672")] //037e7a62c3bfd54ca436da5f61b12672
    public sealed class QueryKeyConditions: IEnumerable<Expression>
    {
        private readonly List<Expression> conditions = new List<Expression>();

        /// <summary>
        /// 
        /// </summary>
        public QueryKeyConditions()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        internal QueryKeyConditions(string key)
        {
            Key = key;
        }

        /// <summary>
        /// 提供者标识
        /// </summary>
        public string Key
        {
            get;
            set;
        }

        /// <summary>
        /// 加入条件，自动排除重复的条件
        /// </summary>
        /// <param name="condition"></param>
        internal void Add(Expression condition)
        {
            if (!conditions.Contains(condition))
            {
                conditions.Add(condition);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => conditions.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public List<Expression> Conditions
        {
            get => conditions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Expression> IEnumerable<Expression>.GetEnumerator()
        {
            return conditions.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return conditions.GetEnumerator();
        }
    }
}
