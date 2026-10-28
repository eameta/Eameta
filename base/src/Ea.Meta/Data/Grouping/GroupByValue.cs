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
using Ea.UI;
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
    public abstract class GroupByValue: AbstractGroupBySection
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string ContainerName => nameof(GroupBy.Values);

        /// <summary>
        /// 启用总计
        /// </summary>
        public bool EnableTotal
        {
            get;
            set;
        }

        /// <summary>
        /// 启用小计
        /// </summary>
        public bool EnableSubtotal
        {
            get;
            set;
        }

        /// <summary>
        /// 启用钻取
        /// </summary>
        public bool EnableDrill
        {
            get;
            set;
        }

        /// <summary>
        /// 钻取补充条件
        /// </summary>
        public Expression DrillCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ExpressionResource CreateDrillExpressionResource(IRunningContext runningContext)
        {
            ExpressionResource expressionResource = ExpressionResource.Create(runningContext);
            expressionResource.Providers.Add(new VariableExpressionResourceProvider(Comb.Empty, null, Parent.Bentity, String.Empty));
            return expressionResource;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(TextAlign.Right)]
        public override TextAlign TextAlign
        {
            get;
            set;
        } = TextAlign.Right;

        /// <summary>
        /// 格式化
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 是否有聚合函数
        /// </summary>
        public abstract bool HasAggregation
        {
            get;
        }

        /// <summary>
        /// 全局聚合项表达式，包括总合计、总计数（已转换为普通聚合，方便直接使用）
        /// </summary>
        public abstract ICollection<Expression> AggregationAllExpressions
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public abstract string GetFormattedValue(Edata data);

        /// <summary>
        /// 获取钻取条件
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public virtual Expression CreateDrillCondition(Edata data)
        {
            GroupByTypeset typeset = GroupByTypeset.Ensure(Parent, data);
            Expression condition = null;
            if (typeset.IsTotal)
            {
                condition = null;
            }
            else if (typeset.IsSubtotal)
            {
                foreach (GroupByColumn column in Parent.Columns)
                {
                    if (column.Index <= typeset.SubtotalColumnIndex)
                    {
                        condition = Expression.And(condition, column.CreateCondition(data));
                    }
                }
            }
            else
            {
                foreach (GroupByColumn column in Parent.Columns)
                {
                    condition = Expression.And(condition, column.CreateCondition(data));
                }
            }

            //VariableExpressionResourceProvider verp = new VariableExpressionResourceProvider(Comb.Empty, null, Parent.Bentity);

            return Expression.And(condition, DrillCondition);
            //return Expression.And(condition, VariableExpression.ToAlias(DrillCondition, CreateDrillExpressionResource(runningContext)));
        }
    }
}
