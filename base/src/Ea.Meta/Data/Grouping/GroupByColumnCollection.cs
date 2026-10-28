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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(GroupByColumn), true)]
    public sealed class GroupByColumnCollection: AbstractGroupBySectionCollection<GroupByColumn>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal GroupByColumnCollection(GroupBy parent): base(parent)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <returns></returns>
        public int Compare(Edata data1, Edata data2)
        {
            int count = 0;
            foreach(GroupByColumn column in this)
            {
                if (column.Compare(data1, data2))
                {
                    count++;
                }
                else
                {
                    return count;
                }
            }
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <param name="columnCount"></param>
        /// <returns></returns>
        public bool IsEquals(Edata data1, Edata data2, int columnCount)
        {
            int count = 0;
            foreach (GroupByColumn column in this)
            {
                if (column.Index >= columnCount)
                {
                    break;
                }

                if (column.Compare(data1, data2))
                {
                    count++;
                }
                else
                {
                    return false;
                }
            }
            return count == columnCount;
        }
    }
}
