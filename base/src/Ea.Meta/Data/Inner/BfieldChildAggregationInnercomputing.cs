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
using System.Reflection;
using Ea.Data.Aggregative;
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Expressive;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 字段子表聚合交互运算
    /// </summary>
    public sealed class BfieldChildAggregationInnercomputing : AbstractInnercomputing
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly BfieldChildAggregation childAggregation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="childAggregation"></param>
        /// <param name="dependentFields"></param>
        internal BfieldChildAggregationInnercomputing(BfieldChildAggregation childAggregation, JoinEntityFieldBits dependentFields)
            : base(MetaUtil.BuildPath(childAggregation.Parent) + "|" + nameof(BfieldChildAggregation), dependentFields, childAggregation.Parent.EntityFields)
        {
#if DEBUG
            Debug.AssertIsNotNull(childAggregation);
#endif
            this.childAggregation = childAggregation;
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldChildAggregation ChildAggregation
        {
            get { return childAggregation; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return ChildAggregation.Parent.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            AbstractFieldBfield bfield = ChildAggregation.Parent;
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bfield.ExpressionResource);
            expressionContext.VariableSources.Set(bfield.Parent.SourcePrefix, data);

            if (!Expression.IsNullOrEmpty(ChildAggregation.Precondition)
                && !ChildAggregation.Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                return;
            }

            // TODO: 这里可以判断是否要强制加载

            if (ChildAggregation.Method == AggregateMethod.Customized)
            {
                // 暂时不支持自定义表达式
                throw new NotSupportedException();
            }

            ICollection<Edata> childDataList = new DataIslandInquiry(runningContext).GetJoinings(runningContext, data.DataKey, ChildAggregation.ChildBfield.EntityChild.NegativeJoinSequence);
            data[bfield.EntityFieldName] = EdataAggregate.Calculate(childDataList, ChildAggregation.Method, true, ChildAggregation.ChildEntityFields);
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }
    }
}
