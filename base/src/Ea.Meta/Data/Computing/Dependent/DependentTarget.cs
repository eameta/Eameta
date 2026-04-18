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
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("data", source);

            // 清空重算涉及到的所有字段
            DependentComputing computing = GetComputing(computingId);
            DependentComputingTrigger.EnsureExistingOrDeleting(runningContext, computing, source);
        }
    }
}
