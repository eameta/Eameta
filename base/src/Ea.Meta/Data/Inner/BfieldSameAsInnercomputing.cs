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
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Expressive;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 主子表同步字段计算（子表主动同步），新增时
    /// </summary>
    public sealed class BfieldSameAsInnercomputing : AbstractInnercomputing
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly AbstractNativeBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal BfieldSameAsInnercomputing(IRunningContext runningContext, AbstractNativeBfield bfield)
            : base(MetaUtil.BuildPath(bfield) + "|" + nameof(AbstractNativeBfield.SameAsParentBfieldName), bfield.GetSameAsSelfDependentFields(runningContext), bfield.EntityFields)
        {
#if DEBUG
            Debug.AssertIsNotNull(bfield);
#endif
            this.bfield = bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return $"{bfield.Parent.DisplayName.Get(runningContext)}.{bfield.DisplayName.Get(runningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningPrompt(IRunningContext runningContext)
        {
            return bfield.GetFullName();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            // 删除装填时，不用计算与主表同步
            if (data.Status == DataStatus.Deleting)
            {
                return;
            }

            DataKey parentKey = data.GetDataKey(Bfield.Parent.ParentBfield.EntitySicite);
            if (parentKey.IsEmpty)
            {
                return;
            }

            Edata parentData;
            if (!new DataIslandInquiry(runningContext).TryGet(runningContext, parentKey, true, out parentData))
            {
                return;
            }

            // 先决条件
            if (!Expression.IsNullOrEmpty(Bfield.SameAsParentPrecondition))
            {
                ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bfield.ExpressionResource);
                expressionContext.VariableSources.Set(bfield.Parent.SourcePrefix, data);
                if (!Bfield.SameAsParentPrecondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    // 不符合先决条件
                    return;
                }
            }

            IList<EntityField> sourceFields = Bfield.GetSameAsParentBfield(runningContext).EntityFields;
            IList<EntityField> targetFields = Bfield.EntityFields;

            data.ClearHistory();
            for (int i = 0; i < sourceFields.Count; i++)
            {
                data[targetFields[i].Name] = parentData[sourceFields[i].Name];
            }
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }
    }
}
