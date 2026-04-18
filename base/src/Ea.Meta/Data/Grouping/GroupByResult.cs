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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class GroupByResult
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupBy"></param>
        public GroupByResult(GroupBy groupBy)
        {
            GroupBy = groupBy;
            Raw = new List<Edata>();
            Main = new List<Edata>();
            AggregationAlls = new Dictionary<string, object>();
        }

        /// <summary>
        /// 
        /// </summary>
        public GroupBy GroupBy
        {
            get;
        }

        /// <summary>
        /// 纯粹的分组数据
        /// </summary>
        public List<Edata> Raw
        {
            get;
            set;
        }

        /// <summary>
        /// 主数据
        /// </summary>
        public List<Edata> Main
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Add(Edata data)
        {
            Main.Add(data);
            Raw.Add(data);
        }

        /// <summary>
        /// 
        /// </summary>
        public Edata Total
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void AddTotal(Edata data)
        {
            Total = data;
        }

        /// <summary>
        /// 全局聚合项表达式值字典
        /// </summary>
        public Dictionary<string, object> AggregationAlls
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnCount"></param>
        /// <param name="subtotals"></param>
        public void AddSubtotals(int columnCount, List<Edata> subtotals)
        {
            if (Main.Count == 0 || subtotals.Count == 0)
            {
                return;
            }

            int mainIndex = 0, subtotalIndex = 0;

            bool hasMatched = false;
            Edata subtotal;
            Stack<(int, Edata)> insertIndexs = new Stack<(int, Edata)>();
            do
            {
                Edata main = Main[mainIndex];
                subtotal = subtotals[subtotalIndex];

                if (GroupBy.Columns.IsEquals(main, subtotal, columnCount))
                {
                    hasMatched = true;
                    mainIndex++;
                }
                else
                {
                    if (hasMatched)
                    {
                        // 插入
                        insertIndexs.Push((mainIndex, subtotal));
                        subtotalIndex++;
                    }
                    else
                    {
                        mainIndex++;
                    }
                }
            } while (mainIndex < Main.Count && subtotalIndex < subtotals.Count);

            while (insertIndexs.Count > 0)
            {
                (int, Edata) insertIndex = insertIndexs.Pop();
                Main.Insert(insertIndex.Item1, insertIndex.Item2);
            }

            if (hasMatched && subtotal != null)
            {
                Main.Add(subtotal);
            }
        }
    }
}
