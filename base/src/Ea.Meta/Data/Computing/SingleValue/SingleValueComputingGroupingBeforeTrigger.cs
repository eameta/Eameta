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
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Expressive;

namespace Ea.Data.Computing.SingleValue;

/// <summary>
/// 子表的主表触发器（当子表与主表一起新增时，处理子表的单值，并重新计算主表的聚合）
/// </summary>
internal sealed class SingleValueComputingGroupingBeforeTrigger : AbstractDataTrigger
{
    private readonly SingleValueComputing computing;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dataStatus"></param>
    /// <param name="fieldBits"></param>
    /// <param name="computing"></param>
    public SingleValueComputingGroupingBeforeTrigger(Comb id, DataStatus dataStatus, EntityFieldBits fieldBits, SingleValueComputing computing)
        : base(id, computing.GroupingInbuiltBentity.EntityName, dataStatus, fieldBits, DataTriggerStage.Before)
    {
        this.computing = computing;
        SourceMetaModel = computing;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public override string GetDesigningDisplayName(IRunningContext runningContext)
    {
        return computing.GetDesigningDisplayName(runningContext) ?? base.GetDesigningDisplayName(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="comments"></param>
    protected override void AddDesigningComment(IRunningContext runningContext, List<string> comments)
    {
        base.AddDesigningComment(runningContext, comments);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="listened"></param>
    protected override void Trigger(IRunningContext runningContext, Edata listened)
    {
        IDataIsland dataIsland = runningContext.NullSafeGetDataIsland();
        if (dataIsland == null)
        {
            // 无数据岛则没有子表一起编辑，跳过
            return;
        }

        DataIslandInquiry inquiry = new DataIslandInquiry(dataIsland);
        JoinSequence childJoinSequence = computing.SourceBentity.ParentBfield.EntitySicite.CreateNegativeJoinSegment().ToSequence();
        ICollection<Edata> children = inquiry.GetJoinings(runningContext, listened.DataKey, childJoinSequence);
        if (children.Count == 0)
        {
            // 无子表数据，跳过
            return;
        }

        switch (listened.Status)
        {
            case DataStatus.New:
                ProcessNew(runningContext, listened, children);
                break;

            case DataStatus.Existing:
                ProcessModify(runningContext, listened, children);
                break;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="listened"></param>
    /// <param name="children"></param>
    private void ProcessNew(IRunningContext runningContext, Edata listened, ICollection<Edata> children)
    {
        if (DataIslandBatcher.Has(runningContext))
        {
            DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(runningContext);
            // 确保子表数据中有且仅有一条单值数据
            computing.EnsureSingle(runningContext, dataIslandBatcher, children);
        }
        else
        {
            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(runningContext, false))
            {
                // 确保子表数据中有且仅有一条单值数据
                computing.EnsureSingle(runningContext, dataIslandBatcher, children);
                // 重算聚合
                dataIslandBatcher.Commit();
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="listened"></param>
    /// <param name="children"></param>
    private void ProcessModify(IRunningContext runningContext, Edata listened, ICollection<Edata> children)
    {
        // 不处理
    }
}
