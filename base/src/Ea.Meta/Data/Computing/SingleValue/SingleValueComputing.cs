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

using Ea.Data.Island;
using Ea.Data.Triggering;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.SingleValue;

/// <summary>
/// 单值联动，仅用于子表数据，约定相同主表的子表数据中有且仅有一条符合条件的数据
/// </summary>
[XmlSerializable]
[GuidAttribute("bc70a203-844e-4cdc-8517-6ae53b7e6852")] //03a270bc4e84dc4c85176ae53b7e6852
public sealed class SingleValueComputing : BentityComputing
{
    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override string TargetEntityName { get => SourceEntityName; set { } }

    /// <summary>
    /// 启用内置分组字段（子表的所属主表就是默认分组字段）
    /// </summary>
    [XmlIgnoreValue(true)]
    public bool GroupingInbuiltBfieldEnable
    {
        get;
        set;
    } = true;

    /// <summary>
    /// 内置分组字段（子表时为所属主表字段）
    /// </summary>
    [XmlIgnore]
    public AbstractSiciteBfield GroupingInbuiltBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 分组字段
    /// </summary>
    public string GroupingBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 分组字段
    /// </summary>
    [XmlIgnore]
    public AbstractNativeBfield GroupingBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 内置分组表（子表时为主表，非子表时为空）
    /// </summary>
    [XmlIgnore]
    public Bentity GroupingInbuiltBentity
    {
        get;
        private set;
    }

    /// <summary>
    /// 单值字段
    /// </summary>
    public string SingleBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 单值字段
    /// </summary>
    [XmlIgnore]
    public AbstractNativeBfield SingleBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 单值，可不依赖来源数据时进行估值
    /// </summary>
    public Expression SingleValue
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public object SingleValueEvaluated
    {
        get;
        private set;
    }

    /// <summary>
    /// 单值条件，符合条件的来源数据即为单值数据（单值数据有且仅有一条，布尔型单值字段忽略本条件）
    /// </summary>
    public Expression SingleValueCondition
    {
        get;
        set;
    }

    /// <summary>
    /// 普通值，当多个单值冲突时，将淘汰者设置为普通值
    /// </summary>
    public Expression NormalValue
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public object NormalValueEvaluated
    {
        get;
        private set;
    }

    /// <summary>
    /// 忽略标志删除字段（默认不忽略）
    /// </summary>
    public bool IgnoreDeleteFlagBfield
    {
        get;
        set;
    }

    #region 判断当前数据是否是单值（没有考虑忽略标志删除字段）

    /// <summary>
    /// 判断当前数据是否是单值（没有考虑忽略标志删除字段）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="data"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    internal bool IsSingle(IRunningContext runningContext, Edata data, ExpressionContext expressionContext)
    {
        if (SingleBfield is AbstractBooleanBfield booleanBfield)
        {
            // 布尔字段采用简化判断
            return object.Equals(data[booleanBfield.EntityFieldName], SingleValueEvaluated);
        }

        return SingleValueCondition.Evaluate<bool>(runningContext, expressionContext);
    }

    #endregion

    #region 确保单值数据正确（确保有且仅有一条单值）

    /// <summary>
    /// 确保单值数据正确（确保有且仅有一条单值）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="batcher"></param>
    /// <param name="enumerable"></param>
    internal void EnsureSingle(IRunningContext runningContext, DataIslandBatcher batcher, IEnumerable<Edata> enumerable)
    {
        bool hasSingle = false;

        ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
        foreach (var data in enumerable)
        {
            expressionContext.VariableSources.Set(SourceSourcePrefix, data);
            if (!IsSingle(runningContext, data, expressionContext))
            {
                continue;
            }

            if (hasSingle)
            {
                // 处理掉多余的单值数据，无论是否标记删除都设置为普通值
                SingleBfield.SetValue(data, NormalValueEvaluated);
            }
            else
            {
                // 首个单值数据

                // 考虑标志删除字段的因素
                if (IgnoreDeleteFlagBfield)
                {
                    // 忽略时
                    hasSingle = true;
                }
                else
                {
                    // 不忽略时，判断当前数据是否标记删除
                    // 标记删除的数据不算单值，应该设置为普通值
                    // 没有标记删除的数据计算为单值
                    if (SourceBentity.DeleteFlagBfield != null && data.GetBoolean(SourceBentity.DeleteFlagBfield.EntityFieldName))
                    {
                        // 标记删除的数据不算单值，应该设置为普通值
                        SingleBfield.SetValue(data, NormalValueEvaluated);
                    }
                    else
                    {
                        // 没有标记删除的数据计算为单值
                        hasSingle = true;
                    }
                }
            }

            if (data.IsUpdated())
            {
                batcher.Modify(data.DataKey, data.Diff());
            }
        }

        // 已有唯一单值，返回
        if (hasSingle)
        {
            return;
        }

        // 确保有唯一单值
        Edata first = enumerable.First();
        SingleBfield.SetValue(first, SingleValueEvaluated);
        if (first.IsUpdated())
        {
            batcher.Modify(first.DataKey, first.Diff());
        }
    }

    #endregion

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        if (SourceBentity.IsChild)
        {
            GroupingInbuiltBfield = SourceBentity.ParentBfield;
            GroupingInbuiltBentity = GroupingInbuiltBfield.TargetBentity;
        }

        if (!string.IsNullOrEmpty(GroupingBfieldName))
        {
            GroupingBfield = SourceBentity.Fields.Get<AbstractNativeBfield>(GroupingBfieldName);
        }

        SingleBfield = SourceBentity.Fields.Get<AbstractNativeBfield>(SingleBfieldName);
        foreach(EntityField entityField in SingleBfield.EntityFields)
        {
            SourceListenFields.Add(runningContext, entityField.Name);
        }

        ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext));
        if (SingleBfield is AbstractBooleanBfield)
        {
            // 布尔类型可以简化处理
            SingleValueEvaluated = SingleValue.Evaluate<bool>(runningContext, expressionContext);
            NormalValueEvaluated = !(bool)SingleValueEvaluated;
        }
        else
        {
            SingleValueEvaluated = SingleValue.Evaluate<object>(runningContext, expressionContext);
            NormalValueEvaluated = NormalValue.Evaluate<object>(runningContext, expressionContext);

            if (!Expression.IsNullOrEmpty(SingleValueCondition))
            {
                VariableExpression.ForEach(SingleValueCondition, delegate (VariableExpression ve)
                {
                    if (ve.VariableName.SourcePrefix == SourceSourcePrefix)
                    {
                        SourceListenFields.Add(runningContext, ve.VariableName.GetJoinFieldName());
                    }
                    return true;
                });
            }
        }
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="triggers"></param>
    protected override void AddTriggers(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
    {
        Comb templateId = Id;

        // 新增
        triggers.Add(new SingleValueComputingAfterTrigger(templateId.Xor(DataStatus.New), DataStatus.New, this, null));
        // 删除
        triggers.Add(new SingleValueComputingAfterTrigger(templateId.Xor(DataStatus.Deleting), DataStatus.Deleting, this, null));
        // 修改
        triggers.Add(new SingleValueComputingAfterTrigger(templateId.Xor(DataStatus.Existing), DataStatus.Existing, this, SourceListenFields.EnsureRoot()));

        // 子表的主表
        if (SourceBentity.IsChild)
        {
            Comb templateId2 = Id.Xor(SourceBentity.ParentBfield.TargetBentity.Id);
            triggers.Add(new SingleValueComputingGroupingBeforeTrigger(templateId2.Xor(DataStatus.New), DataStatus.New, null, this));
        }
    }
}
