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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Triggering;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// 新增
/// </summary>
sealed class AiAccountAddTrigger : AbstractDataTrigger
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="entity"></param>
    internal AiAccountAddTrigger(Entity entity)
        : base(entity.Id.Xor(Plain.DeserializeComb("03a14cacc3e61b4c865c5743901e6f98")), entity.Name, DataStatus.New, null, DataTriggerStage.After)
    {
        SourceMetaModel = entity;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    protected override void Trigger(IRunningContext runningContext, Edata data)
    {
        runningContext.ReleaseService<IAiAccountService>();
    }
}
