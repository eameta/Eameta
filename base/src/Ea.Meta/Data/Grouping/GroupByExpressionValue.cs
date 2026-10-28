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

using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("44387f03-e571-4ac1-b0cc-27a59de80e5a")] //037f384471e5c14ab0cc27a59de80e5a
    public sealed class GroupByExpressionValue: GroupByValue
    {
        private GroupByItem[] items;
        private bool hasAggregation;
        private IList<Expression> aggregationAllExpressions;

        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ICollection<GroupByItem> Items => items;

        /// <summary>
        /// 
        /// </summary>
        public override bool HasAggregation => hasAggregation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return Expression?.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        public override ICollection<Expression> AggregationAllExpressions => aggregationAllExpressions;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            items = new GroupByItem[] { new GroupByItem() { Expression = Expression } };
            hasAggregation = DataExpression.CheckAggregation(Expression);

            aggregationAllExpressions = new List<Expression>();
            foreach(Expression child in Expression)
            {
                if (child is CountAllExpression)
                {
                    aggregationAllExpressions.Add(new CountExpression());
                }
                else if (child is SumAllExpression sumAll)
                {
                    aggregationAllExpressions.Add(new SumExpression(sumAll.Argument));
                }
            }
            aggregationAllExpressions = CUtil.Unique(aggregationAllExpressions).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public override string GetFormattedValue(Edata data)
        {
            object v = data.Items[Expression.ToString()];
            if (string.IsNullOrEmpty(FormatString))
            {
                return v.ToString();
            }
            else
            {
                return string.Format(FormatString, v);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, Edata data)
        {
            return data.Items[Expression.ToString()];
        }
    }
}
