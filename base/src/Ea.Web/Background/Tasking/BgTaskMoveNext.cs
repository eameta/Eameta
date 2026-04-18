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

using Ea.Background.Tasking;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("6d1a7403-0e78-4f79-aee4-595372866948")] //03741a6d780e794faee4595372866948
    [QueryString(PARAM_TASK, typeof(Comb), true)]
    sealed class BgTaskMoveNext : AbstractApiHandler<BgTaskReturn, BgTaskRunInfo>
    {
        public const string PARAM_TASK = "task";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override BgTaskRunInfo Process()
        {
            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, false))
            {
                Comb taskId = QueryString.Get<Comb>(PARAM_TASK);
                BgTask task = BgTaskInquiry.Get(RunningContext, taskId);
                task.MoveNext(RunningContext);
                return task.RunInfo;
            }
        }
    }
}
