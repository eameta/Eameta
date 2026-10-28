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

using Ea.Batch;
using Ea.Data.Island;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Batch;

/// <summary>
/// 
/// </summary>
[DesignIgnore]
[GuidAttribute("6d1a7403-0e78-4f79-aee4-595372866948")] //03741a6d780e794faee4595372866948
[QueryString(PARAM_BATCH_PROCESSING, typeof(Comb), true)]
sealed class BatchProcessingMoveNext : AbstractApiHandler<BatchProcessingReturn, BatchProcessingRunInfo>
{
    /// <summary>
    /// 
    /// </summary>
    public const string PARAM_BATCH_PROCESSING = "bp";

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override BatchProcessingRunInfo Process()
    {
        using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, false))
        {
            Comb processingId = QueryString.Get<Comb>(PARAM_BATCH_PROCESSING);
            BatchProcessing processing = BatchProcessingInquiry.Get(RunningContext, processingId);
            processing.MoveNext(RunningContext);
            return processing.RunInfo;
        }
    }
}
