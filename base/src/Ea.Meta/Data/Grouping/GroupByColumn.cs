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

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class GroupByColumn: AbstractGroupBySection
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string ContainerName => nameof(GroupBy.Columns);

        /// <summary>
        /// 启用分组小计
        /// </summary>
        public bool EnableSubtotal
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool IsSubtotal
        {
            // 启用分组，且不是最后一个分组项
            get => EnableSubtotal && !IsLast;
            // 用于简化配置
            set => EnableSubtotal = value;
        }

        /// <summary>
        /// 是否是最后一个分组项
        /// </summary>
        /// <returns></returns>
        public bool IsLast
        {
            get => Index == Parent.Columns.Count - 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <returns></returns>
        public bool Compare(Edata data1, Edata data2)
        {
            foreach(GroupByItem item in Items)
            {
                if (!Equals(item.GetValue(data1), item.GetValue(data2)))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public virtual Expression CreateCondition(Edata data)
        {
            if (Items.Count == 1)
            {
                GroupByItem first = Items.First();
                return new EqExpression(first.Expression, ValueExpression.Create(first.GetValue(data)));
            }

            Expression result = null;
            foreach (GroupByItem groupByItem in Items)
            {
                result = Expression.And(result, new EqExpression(groupByItem.Expression, ValueExpression.Create(groupByItem.GetValue(data))));
            }
            return result;
        }
    }
}
