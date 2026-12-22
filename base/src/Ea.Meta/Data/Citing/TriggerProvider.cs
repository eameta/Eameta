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
using Ea.Data.Triggering;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            foreach(BentityDependant dependant in runningContext.Service<IBentityService>().Configurator.CiteDependants.Dependants)
            {
                if (dependant.Requirements.BreakCount > 0)
                {
                    triggers.Add(new DependantBreakTrigger(dependant));
                }
                if (dependant.Requirements.CascadingCount > 0)
                {
                    // 无标识（无主键）表的引用也归入 Cascading（见 BentityRequirementCollection.GetDeletingMode），
                    // 由 DependantDeleteTrigger 在目标数据删除前按引用条件整行删除。
                    triggers.Add(new DependantDeleteTrigger(dependant));
                }
            }

            return triggers;
        }
    }
}
