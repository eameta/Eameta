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
using System.Text;
using Ea.Properties;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 依存目标模型
    /// </summary>
    public sealed class DependentTarget : BentityComputingTarget<DependentComputing>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        public DependentTarget(string targetEntityName)
            : base(targetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computingId"></param>
        /// <param name="source"></param>
        public void Recompute(IRunningContext runningContext, Comb computingId, Edata source)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(source), source);
            if (!runningContext.IsInTransaction)
            {
                throw new EaException(Resources.Ex_Ea_Data_Computing_Dependent_DependentTarget_TransactionRequired);
            }

            DependentComputing computing;
            try
            {
                computing = GetComputing(computingId);
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentTarget_ComputingNotFound, computingId), ex);
            }

            Edata lockedSource = DependentComputingTrigger.LockSourceRow(runningContext, computing, source);
            if (lockedSource == null)
            {
                if (source.Entity != null && source.Entity.HasIdField && !source.DataKey.IsEmpty)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Data_Computing_Dependent_DependentTarget_SourceNotFound, source.DataKey));
                }
            }
            else
            {
                source = lockedSource;
            }

            // 按锁定并刷新后的当前来源重新确保依存目标存在并按线索表达式同步线索字段
            DependentComputingTrigger.EnsureExistingOrDeletingLocked(runningContext, computing, source, null);
        }
    }
}
