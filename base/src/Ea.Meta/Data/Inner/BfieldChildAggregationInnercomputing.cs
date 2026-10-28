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
using System.Reflection;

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
            ChildAggregation.Execute(runningContext, data, updatedFields);
        }
    }
}
