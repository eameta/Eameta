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
using Ea.Data.Triggering;
using Ea.Expressive;

namespace Ea.Data.Computing.SingleValue;

/// <summary>
/// 
/// </summary>
internal sealed class SingleValueComputingAfterTrigger : AbstractDataTrigger
{
    private readonly SingleValueComputing computing;
    private readonly JoinEntityFieldBits listenFieldBits;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dataStatus"></param>
    /// <param name="computing"></param>
    /// <param name="listenFieldBits"></param>
    public SingleValueComputingAfterTrigger(Comb id, DataStatus dataStatus, SingleValueComputing computing, JoinEntityFieldBits listenFieldBits)
        : base(id, (listenFieldBits == null ? computing.SourceEntityName: listenFieldBits.Entity.Name), dataStatus, listenFieldBits?.Bits, DataTriggerStage.After)
    {
        this.computing = computing;
        this.listenFieldBits = listenFieldBits;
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

        if (listenFieldBits != null)
        {
            comments.Add(string.Format("侦听字段：{0}", CUtil.Join(listenFieldBits.Bits.GetFieldNames(), Formatter.COMMA_SPACE)));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="listened"></param>
    protected override void Trigger(IRunningContext runningContext, Edata listened)
    {
        switch (listened.Status)
        {
            case DataStatus.New:
                OnNew(runningContext, computing, listened);
                break;

            case DataStatus.Existing:
                OnModify(runningContext, computing, listened);
                break;

            case DataStatus.Deleting:
                OnDelete(runningContext, computing, listened);
                break;

            default:
                throw new NotSupportedException();
        }
    }

    /// <summary>
    /// 处理新增
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="source"></param>
    private void OnNew(IRunningContext runningContext, SingleValueComputing computing, Edata source)
    {
        // 特殊情况，新增一条标记删除的数据
        if (!computing.IgnoreDeleteFlagBfield && computing.SourceBentity.DeleteFlagBfield != null && source.GetBoolean(computing.SourceBentity.DeleteFlagBfield.EntityFieldName))
        {
            // 新增一条标记删除的数据，不影响单值计算，跳过
            return;
        }

        // 查找同组数据，确保同组数据中有且仅有一条单值数据
        // 新增数据不符合单值条件时，若同组无单值数据，则将新增数据设置为单值
        NormalOthers(runningContext, computing, source);
    }

    /// <summary>
    /// 处理新增
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="source"></param>
    private void OnModify(IRunningContext runningContext, SingleValueComputing computing, Edata source)
    {
        ExpressionContext expressionContext = ExpressionContext.Create(runningContext, computing.ExpressionResource);
        expressionContext.VariableSources.Set(computing.SourceSourcePrefix, source);

        if (!computing.IsSingle(runningContext, source, expressionContext))
        {
            // 修改普通值数据
            // 判断之前是否为单值数据
            Edata original = source.GetOriginal();
            expressionContext.VariableSources.Set(computing.SourceSourcePrefix, original);
            if (computing.IsSingle(runningContext, original, expressionContext))
            {
                // 修改前为单值数据，修改后不为单值数据，需要查找同组数据，并设置为单值数据
                SingleOthers(runningContext, computing, source);
            }
            return;
        }

        // 修改一条标记删除的数据
        if (!computing.IgnoreDeleteFlagBfield && computing.SourceBentity.DeleteFlagBfield != null && source.GetBoolean(computing.SourceBentity.DeleteFlagBfield.EntityFieldName))
        {
            // 修改一条标记删除的数据，不影响单值计算，跳过
            return;
        }

        // 查找同组单值数据，并设置为普通值
        NormalOthers(runningContext, computing, source);
    }

    /// <summary>
    /// 处理删除
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="source"></param>
    private void OnDelete(IRunningContext runningContext, SingleValueComputing computing, Edata source)
    {
        ExpressionContext expressionContext = ExpressionContext.Create(runningContext, computing.ExpressionResource);
        expressionContext.VariableSources.Set(computing.SourceSourcePrefix, source);

        if (!computing.IsSingle(runningContext, source, expressionContext))
        {
            // 删除普通值数据，跳过
            return;
        }

        // 特殊情况，删除一条标记删除的数据
        if (!computing.IgnoreDeleteFlagBfield && computing.SourceBentity.DeleteFlagBfield != null && source.GetBoolean(computing.SourceBentity.DeleteFlagBfield.EntityFieldName))
        {
            // 删除一条标记删除的数据，不影响单值计算，跳过
            return;
        }

        // 删除单值数据时，需要查找同组数据，并设置单值
        SingleOthers(runningContext, computing, source);
    }

    /// <summary>
    /// 查找同组数据，并设置单值
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="source"></param>
    private void SingleOthers(IRunningContext runningContext, SingleValueComputing computing, Edata source)
    {
        // 查找同组数据（排除当前数据）
        List<Edata> group = QueryGroup(runningContext, computing, source);
        group.RemoveAll(data => data.DataKey == source.DataKey);
        if (group.Count == 0)
        {
            // 同组无其它数据，无法设置单值数据，跳过
            return;
        }

        // 确保同组数据中有且仅有一条单值数据
        EnsureSingle(runningContext, computing, group);
    }

    /// <summary>
    /// 查找同组数据，并设置普通值
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="source"></param>
    private void NormalOthers(IRunningContext runningContext, SingleValueComputing computing, Edata source)
    {
        // 查找同组数据（排除当前数据）
        List<Edata> group = QueryGroup(runningContext, computing, source);
        group.RemoveAll(data => data.DataKey == source.DataKey);
        // 当前数据放在最前，确保当前数据为单值
        group.Insert(0, source);

        // 确保同组数据中有且仅有一条单值数据
        EnsureSingle(runningContext, computing, group);
    }

    /// <summary>
    /// 查询同组数据（包含当前数据）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="source"></param>
    /// <returns></returns>
    private List<Edata> QueryGroup(IRunningContext runningContext, SingleValueComputing computing, Edata source)
    {
        Expression condition = null;
        if (computing.GroupingInbuiltBfield != null)
        {
            // 内置分组字段（子表的所属主表字段），按主表数据键查询同组数据
            AbstractSiciteBfield groupingBfield = computing.GroupingInbuiltBfield;
            Comb parentDataId = source.GetDataKey(groupingBfield.EntitySicite).Id;
            condition = groupingBfield.CreateEqCondition(computing.SourceSourcePrefix, null, parentDataId);
        }
        
        if (computing.GroupingBfield != null)
        {
            // 自定义分组字段
            foreach(EntityField entityField in computing.GroupingBfield.EntityFields)
            {
                condition = Expression.And(condition, entityField.BuildEq(source));
            }
        }

        // 复制表达式资源并指定查询源（来源数据）
        ExpressionResource expressionResource = new(computing.ExpressionResource);
        expressionResource.Queriables.Set(computing.SourceSourcePrefix);
        ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionResource, false);
        criteria.Add(condition, true);
        return criteria.List();
    }

    /// <summary>
    /// 确保同组数据中有且仅有一条单值数据
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="computing"></param>
    /// <param name="group"></param>
    private void EnsureSingle(IRunningContext runningContext, SingleValueComputing computing, List<Edata> group)
    {
        bool hasSingle = false;

        ExpressionContext expressionContext = ExpressionContext.Create(runningContext, computing.ExpressionResource);
        foreach (Edata data in group)
        {
            expressionContext.VariableSources.Set(computing.SourceSourcePrefix, data);
            if (!computing.IsSingle(runningContext, data, expressionContext))
            {
                continue;
            }

            if (hasSingle)
            {
                // 处理掉多余的单值数据，无论是否标记删除都设置为普通值
                computing.SingleBfield.SetValue(data, computing.NormalValueEvaluated);
            }
            else if (!computing.IgnoreDeleteFlagBfield && computing.SourceBentity.DeleteFlagBfield != null && data.GetBoolean(computing.SourceBentity.DeleteFlagBfield.EntityFieldName))
            {
                // 标记删除的数据不算单值，应该设置为普通值
                computing.SingleBfield.SetValue(data, computing.NormalValueEvaluated);
            }
            else
            {
                // 首个单值数据
                hasSingle = true;
            }

            if (data.IsUpdated())
            {
                SaveUpdated(runningContext, data);
            }
        }

        // 已有唯一单值，返回
        if (hasSingle)
        {
            return;
        }

        // 确保有唯一单值
        Edata first = group[0];
        computing.SingleBfield.SetValue(first, computing.SingleValueEvaluated);
        if (first.IsUpdated())
        {
            SaveUpdated(runningContext, first);
        }
    }

    /// <summary>
    /// 保存修改后的数据（新增且已保存的数据按修改处理，避免再次新增）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    private void SaveUpdated(IRunningContext runningContext, Edata data)
    {
        if (data.Status == DataStatus.New)
        {
            // 新增的数据已经保存到数据库，按修改命令处理
            EdataModifyCommand.Execute(runningContext, data);
        }
        else
        {
            EdataCommand.Execute(runningContext, data);
        }
    }
}
