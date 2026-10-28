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

using Ea.Data.Command;
using Ea.Data.Island;
using Ea.Data.Triggering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner;

/// <summary>
/// 子表规约侦听
/// </summary>
internal sealed class BfieldChildAggregationTrigger : AbstractDataTrigger
{
    readonly Bentity bentity;
    readonly AbstractChildBfield childBfield;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="templateId"></param>
    /// <param name="bentity"></param>
    /// <param name="childBfield"></param>
    /// <param name="dataStatus"></param>
    /// <param name="listenFields"></param>
    /// <param name="stage"></param>
    public BfieldChildAggregationTrigger(Comb templateId, Bentity bentity, AbstractChildBfield childBfield, DataStatus dataStatus, EntityFieldBits listenFields, DataTriggerStage stage)
        : base(templateId.Xor(childBfield.Id).Xor(Comb.NewComb(bentity.Id, dataStatus)), bentity.EntityName, dataStatus, listenFields, stage)
    {
        this.bentity = bentity;
        this.childBfield = childBfield;
        SourceMetaModel = childBfield.PrimaryModel;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public override string GetDesigningDisplayName(IRunningContext runningContext)
    {
        return $"{bentity.GetDesigningDisplayName(runningContext)} 规约到 {childBfield.Parent.GetDesigningDisplayName(runningContext)}";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="comments"></param>
    protected override void AddDesigningComment(IRunningContext runningContext, List<string> comments)
    {
        base.AddDesigningComment(runningContext, comments);

        if (FieldBits != null)
        {
            comments.Add($"侦听字段：{CUtil.Join(FieldBits.GetFieldNames(), Formatter.COMMA_SPACE)}");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    protected override void Trigger(IRunningContext runningContext, Edata data)
    {
        switch (data.Status)
        {
            case DataStatus.New:
                ProcessNew(runningContext, data);
                break;

            case DataStatus.Existing:
                ProcessModify(runningContext, data);
                break;

            case DataStatus.Deleting:
                ProcessDelete(runningContext, data);
                break;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    private void ProcessNew(IRunningContext runningContext, Edata data)
    {
        DataKey parentKey = data.GetDataKey(bentity.ParentBfield.EntitySicite);
        if (parentKey.IsEmpty)
        {
            return;
        }

        // 主数据正在增删改，跳过子数据的触发重算
        AbstractEdataCommand hostCommand = runningContext.FindExecuting<AbstractEdataCommand>(command => command.DataKey == parentKey);
        if (hostCommand != null)
        {
            return;
        }

        Recalcuate(runningContext, childBfield, parentKey);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    private void ProcessModify(IRunningContext runningContext, Edata data)
    {
        ProcessOriginal(runningContext, data);

        DataKey parentKey = data.GetDataKey(bentity.ParentBfield.EntitySicite);
        if (parentKey.IsEmpty)
        {
            return;
        }

        // 主数据正在增删改，跳过子数据的触发重算
        AbstractEdataCommand hostCommand = runningContext.FindExecuting<AbstractEdataCommand>(command => command.DataKey == parentKey);
        if (hostCommand != null)
        {
            //return;
        }

        Recalcuate(runningContext, childBfield, parentKey);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    private void ProcessDelete(IRunningContext runningContext, Edata data)
    {
        ProcessOriginal(runningContext, data);

        DataKey parentKey = data.GetDataKey(bentity.ParentBfield.EntitySicite);
        if (parentKey.IsEmpty)
        {
            return;
        }

        // 主数据正在增删改，跳过子数据的触发重算
        AbstractEdataCommand hostCommand = runningContext.FindExecuting<AbstractEdataCommand>(command => command.DataKey == parentKey);
        if (hostCommand != null)
        {
            return;
        }

        Recalcuate(runningContext, childBfield, parentKey);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    private void ProcessOriginal(IRunningContext runningContext, Edata data)
    {
        if (!data.IsUpdated(bentity.ParentBfield.EntitySicite.LocalIdFieldName))
        {
            return;
        }

        Edata original = data.GetOriginal();
        DataKey parentKey = original.GetDataKey(bentity.ParentBfield.EntitySicite);
        if (parentKey.IsEmpty)
        {
            return;
        }

        // 主数据正在增删改，跳过子数据的触发重算
        AbstractEdataCommand hostCommand = runningContext.FindExecuting<AbstractEdataCommand>(command => command.DataKey == parentKey);
        if (hostCommand != null)
        {
            return;
        }

        Recalcuate(runningContext, childBfield, parentKey);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="childBfield"></param>
    /// <param name="dataKey"></param>
    private void Recalcuate(IRunningContext runningContext, AbstractChildBfield childBfield, DataKey dataKey)
    {
        ICommand currentExecutingCommand = runningContext.GetCurrentExecuting();
        string identity = $"{Id}.{dataKey.Id}";
        if (currentExecutingCommand != null)
        {
            if (!currentExecutingCommand.ContainsSubsequence(identity))
            {
                currentExecutingCommand.AddSubsequence(new RecalculationCommand(identity, childBfield, dataKey));
            }
            return;
        }

        runningContext.Execute(new RecalculationCommand(identity, childBfield, dataKey));
    }

    /// <summary>
    /// 
    /// </summary>
    private sealed class RecalculationCommand: AbstractCommand
    {
        private readonly DataKey dataKey;
        private readonly AbstractChildBfield childBfield;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        /// <param name="dataKey"></param>
        public RecalculationCommand(string identity, AbstractChildBfield childBfield, DataKey dataKey)
        {
            Identity = identity;
            this.childBfield = childBfield;
            this.dataKey = dataKey;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            if (DataIslandBatcher.Has(RunningContext))
            {
                DataIslandBatcher dataIslandBatcher = DataIslandBatcher.Get(RunningContext);
                Edata data = dataIslandBatcher.GetInquiry().Get(RunningContext, dataKey);
                Recalculate(data);
                dataIslandBatcher.Modify(dataKey, data.ToKeyValuePairs());
                Execute(new EdataModifyCommand(dataKey));
            }
            else
            {
                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenConvert(RunningContext, false))
                {
                    Edata data = dataIslandBatcher.GetInquiry().Get(RunningContext, dataKey);
                    Recalculate(data);
                    dataIslandBatcher.Modify(dataKey, data.ToKeyValuePairs());
                    Execute(new EdataModifyCommand(dataKey));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        private void Recalculate(Edata data)
        {
            foreach(AbstractNativeBfield nativeBfield in childBfield.Parent.Fields.GetEnumerable<AbstractNativeBfield>())
            {
                if (nativeBfield.ChildAggregation != null && !nativeBfield.ChildAggregation.IsEmpty)
                {
                    nativeBfield.ChildAggregation.Execute(RunningContext, data, null);
                }
            }
        }
    }
}
