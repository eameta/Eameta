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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Acting;
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Data.Source;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling;

/// <summary>
/// 
/// </summary>
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("f3018703-7607-4466-9c7c-7d0c51b1bae3")] //038701f3077666449c7c7d0c51b1bae3
public sealed class ChildBfieldFillingItem : AbstractAnyToBfieldFillingItem, IChildBfieldFillingItem
{
    ChildBfieldFillingItemDataSources dataSources;
    ChildBfieldFillingItemFilling filling;

    /// <summary>
    /// 装填目标子表字段
    /// </summary>
    public AbstractChildBfield TargetChildBfield
    {
        get => (AbstractChildBfield)TargetBfield;
    }

    /// <summary>
    /// 来源数据源
    /// </summary>
    public ChildBfieldFillingItemDataSources DataSources
    {
        get { return dataSources ??= new ChildBfieldFillingItemDataSources() { Parent = this }; }
        set
        {
            if (value != null)
            {
                value.Parent = this;
            }
            dataSources = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public ChildBfieldFillingItemFilling Filling
    {
        get { return filling ??= new() { Parent = this }; }
        set
        {
            if (value != null)
            {
                value.Parent = this;
            }
            filling = value;
        }
    }

    /// <summary>
    /// 装填方式
    /// </summary>
    public ChildBfieldFillingMethod Method
    {
        get;
        set;
    }

    #region 仅修改方式下的相关属性

    /// <summary>
    /// 目标数量限制表达式
    /// </summary>
    public Expression TargetCountLimitExpression
    {
        get;
        set;
    }

    /// <summary>
    /// 目标筛选条件（仅修改方式下有效）
    /// </summary>
    public Expression TargetCondition
    {
        get;
        set;
    }

    #endregion

    #region 增改删方式下的相关属性

    #region 相同数据判定条件（其中有待加入的数据）

    /// <summary>
    /// 相同数据判定条件（没有则采用表上的唯一约束）
    /// </summary>
    public Expression IdentifyCondition
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public ExpressionResource IdentifyExpressionResource
    {
        get;
        private set;
    }

    /// <summary>
    /// 准备加入的数据
    /// </summary>
    public DataItemResource Adding
    {
        get;
        private set;
    }

    /// <summary>
    /// 现有数据
    /// </summary>
    public DataItemResource Existing
    {
        get;
        private set;
    }

    #endregion

    /// <summary>
    /// 重合数据处理方式
    /// </summary>
    public ChildBfieldFillingSameDealWith SameDealWith
    {
        get;
        set;
    }

    /// <summary>
    /// 目标行次字段名
    /// </summary>
    public string TargetLineNumberBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 目标行次字段
    /// </summary>
    [XmlIgnore]
    public AbstractInt32Bfield TargetLineNumberBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 是否保留差异数据
    /// </summary>
    public bool DifferentTargetIsReserved
    {
        get;
        set;
    }

    /// <summary>
    /// 保留差异数据条件
    /// </summary>
    public Expression DifferentTargetReservingCondition
    {
        get;
        set;
    }

    #endregion

    #region 数据项声明

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    internal DataItemResource Target
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    internal DataItemResource TargetPrevious
    {
        get;
        private set;
    }

    #endregion

    /// <summary>
    /// 子装填使用的表达式资源
    /// </summary>
    [XmlIgnore]
    public ExpressionResource FillingExpressionResource
    {
        get;
        private set;
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        FillingExpressionResource = new ExpressionResource(ExpressionResource);

        DataSources.Initialize(runningContext);
        // 数据源
        if (!DataSources.IsEmpty)
        {
            FillingExpressionResource = DataSources.Prepare(runningContext, FillingExpressionResource);
        }

        // 装填目标
        MultilingualText targetDisplayName = new HandlerMultilingualText(rc => rc.Kernel.Resource.GetPropertyString(typeof(ChildBfieldFillingItem), nameof(Target)));
        Target = DataItemResource.Create<Edata>(false, Id, BentityFilling.TARGET_ITEM_KEY, string.Empty)
            .AddSpecs(TargetChildBfield.ChildBentity.ToSpecs())
            .AddDisplayName(targetDisplayName);
        // 装填目标.上一条
        TargetPrevious = DataItemResource.Create<Edata>(false, Id, BentityFilling.TARGET_PREVIOUS_ITEM_KEY, string.Empty)
            .AddSpecs(TargetChildBfield.ChildBentity.ToSpecs())
            .AddDisplayName(new FormatMultilingualText(UsualTextTemplate.BracketPrevious0, targetDisplayName));
        FillingExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[] 
        {
            nameof(Target), nameof(TargetPrevious)
        }, null));

        Filling.EnsureInitialized(runningContext);

        // 相同数据判断条件表达式资源
        // 即将加入的数据
        MultilingualText addingDisplayName = new HandlerMultilingualText(rc => rc.Kernel.Resource.GetPropertyString(typeof(ChildBfieldFillingItem), nameof(Adding)));
        Adding = DataItemResource.Create<Edata>(false, Id, nameof(Adding), nameof(Adding))
            .AddSpecs(TargetChildBfield.ChildBentity.ToSpecs())
            .AddDisplayName(addingDisplayName);
        // 现有数据
        MultilingualText existingDisplayName = new HandlerMultilingualText(rc => rc.Kernel.Resource.GetPropertyString(typeof(ChildBfieldFillingItem), nameof(Existing)));
        Existing = DataItemResource.Create<Edata>(false, Id, nameof(Existing), nameof(Existing))
            .AddSpecs(TargetChildBfield.ChildBentity.ToSpecs())
            .AddDisplayName(existingDisplayName);
        // 表达式资源
        IdentifyExpressionResource = new ExpressionResource(FillingExpressionResource);
        IdentifyExpressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, new string[]
            {
                        nameof(Adding), nameof(Existing)
            }, null));
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="targetName"></param>
    /// <param name="settings"></param>
    protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
    {
        // 主来源数据
        List<ExpressionContext> expressionContexts;
        if (DataSources.IsMultiple)
        {
            expressionContexts = DataSources.CreateMultiple(runningContext, expressionContext);
        }
        else
        {
            expressionContexts = new List<ExpressionContext>();
            expressionContexts.Add(DataSources.Prepare(runningContext, expressionContext));
        }

        Edata primary = expressionContext.VariableSources.Get<Edata>(runningContext, Parent.TargetSourcePrefix);
        // 装填目标数据
        EdataTable targets = new EdataTable(TargetChildBfield.ChildBentity.Entity);
        foreach(Edata target in new DataIslandInquiry(runningContext).GetJoinings(runningContext, primary.DataKey, TargetChildBfield.EntityChild.NegativeJoinSequence))
        {
            targets.Add(target.ClearHistory());
        }

        // 采用仅修改装填，即对子表中的现有数据进行修改
        // 双循环的装填方式，用来源数据修改目标数据，如果有2条来源和3条目标，则最多可能装填2*3=6次
        if (Method == ChildBfieldFillingMethod.Modify)
        {
            foreach(ExpressionContext oneExpressionContext in expressionContexts)
            {
                FillModify(runningContext, oneExpressionContext, targets);
            }

            FillLineNumber(targets);
            SaveToDataIsland(runningContext, targets);
            return;
        }

        // 增改删装填

        List<IList<string>> uniqueFieldsList = GetAllUniqueFields();

        // 无标识表新增，没有修改，只有新增或删除
        if (!TargetChildBfield.ChildBentity.Entity.HasIdField)
        {
            foreach (ExpressionContext oneExpressionContext in expressionContexts)
            {
                FillAmdWithoutId(runningContext, oneExpressionContext, targets);
            }
            // 装填行次
            FillLineNumber(targets);
            SaveToDataIsland(runningContext, targets);
            return;
        }

        // 有标识表新增，处理增删改
        HashSet<Edata> allProcessed = new();
        foreach (ExpressionContext oneExpressionContext in expressionContexts)
        {
            FillAmdWithId(runningContext, oneExpressionContext, targets, uniqueFieldsList, allProcessed);
        }

        // 是否保留差异数据
        if (DifferentTargetIsReserved)
        {
            // 保留差异数据
            foreach (Edata target in targets)
            {
                if (allProcessed.Contains(target))
                {
                    // 跳过已处理过的数据（即新增、修改或删除过的数据）
                    continue;
                }

                // 条件为空，表示无条件保留
                if (Expression.IsNullOrEmpty(DifferentTargetReservingCondition))
                {
                    continue;
                }

                // 判断条件
                // 判断目标数据是否符合目标约束条件
                ExpressionContext targetExpressionContext = new ExpressionContext(expressionContext, FillingExpressionResource);
                targetExpressionContext.VariableSources.Set(Target.GlobalName, target);
                if (!DifferentTargetReservingCondition.Evaluate<bool>(runningContext, targetExpressionContext))
                {
                    // 不符合条件时，删除目标数据
                    target.Status = DataStatus.Deleting;
                    continue;
                }
            }
        }
        else
        {
            // 不保留差异数据
            // 删除所有不重合的数据
            foreach (Edata target in targets)
            {
                if (!allProcessed.Contains(target))
                {
                    target.Status = DataStatus.Deleting;
                }
            }
        }

        // 行次
        FillLineNumber(targets);

        SaveToDataIsland(runningContext, targets);
    }

    /// <summary>
    /// 将装填结果保存到数据岛
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="targets"></param>
    private void SaveToDataIsland(IRunningContext runningContext, EdataTable targets)
    {
        IDataIsland dataIsland = runningContext.GetDataIsland();
        DataIslandInquiry dataIslandInquiry = new DataIslandInquiry(runningContext);
        foreach (Edata target in targets)
        {
            if (target.Status == DataStatus.New)
            {
                if (dataIslandInquiry.Contains(target.DataKey))
                {
                    dataIsland.Set(target.DataKey, target.ToKeyValuePairs());
                }
                else
                {
                    dataIsland.Create(target.DataKey);
                    dataIsland.Set(target.DataKey, target.ToKeyValuePairs());
                }
            }
            else if (target.Status == DataStatus.Existing)
            {
                dataIsland.Set(target.DataKey, target.Diff());
            }
            else
            {
                dataIsland.Delete(target.DataKey);
            }
        }
    }

    #region 仅修改装填

    /// <summary>
    /// 仅修改装填
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="targets"></param>
    private void FillModify(IRunningContext runningContext, ExpressionContext expressionContext, EdataTable targets)
    {
        expressionContext = new ExpressionContext(expressionContext, FillingExpressionResource);

        int targetCountLimit = int.MaxValue;
        if (!Expression.IsNullOrEmpty(TargetCountLimitExpression))
        {
            targetCountLimit = TargetCountLimitExpression.Evaluate<int>(runningContext, expressionContext);
        }

        int counter = 0;
        Edata targetPrevious = null;
        foreach(Edata target in targets)
        {
            expressionContext.VariableSources.Set(Target.GlobalName, target);
            if (!Expression.IsNullOrEmpty(TargetCondition) && !TargetCondition.Evaluate<bool>(runningContext, expressionContext))
            {
                // 不符合条件，跳过本目标
                continue;
            }

            counter++;
            if (counter > targetCountLimit)
            {
                break;
            }

            if (targetPrevious != null)
            {
                expressionContext.VariableSources.Set(TargetPrevious.GlobalName, targetPrevious);
            }
            Filling.Fill(runningContext, expressionContext);
            targetPrevious = target;
        }
    }

    #endregion

    #region 新增无标识表装填

    /// <summary>
    /// 增改删无标识表装填
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="targets"></param>
    private void FillAmdWithoutId(IRunningContext runningContext, ExpressionContext expressionContext, EdataTable targets)
    {
        expressionContext = new ExpressionContext(expressionContext, FillingExpressionResource);

        Edata targetParent = expressionContext.VariableSources.Get<Edata>(runningContext, Parent.TargetSourcePrefix);
        Edata target = CreateTarget(runningContext, targetParent);
        expressionContext.VariableSources.Set(Target.GlobalName, target);
        Filling.Fill(runningContext, expressionContext);

        // 以后再完善，无标识表的子表装填
    }

    #endregion

    #region 增改删有标识表装填

    /// <summary>
    /// 增改删有标识表装填
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="targets"></param>
    /// <param name="uniqueFieldsList"></param>
    /// <param name="allProcessed"></param>
    private void FillAmdWithId(IRunningContext runningContext, ExpressionContext expressionContext, EdataTable targets, List<IList<string>> uniqueFieldsList, HashSet<Edata> allProcessed)
    {
        expressionContext = new ExpressionContext(expressionContext, FillingExpressionResource);

        Edata targetParent = expressionContext.VariableSources.Get<Edata>(runningContext, Parent.TargetSourcePrefix);
        Edata target = CreateTarget(runningContext, targetParent);
        expressionContext.VariableSources.Set(Target.GlobalName, target);
        // 这里不能装填到数据岛，因为这个数据仅用于与已有数据对比用，并不是正式装填
        Filling.Fill(runningContext, expressionContext, new FillingSettings(false));

        // 没有定义唯一项时，直接加入目标数据即可
        if (uniqueFieldsList.Count == 0)
        {
            targets.Add(target);
            allProcessed.Add(target);
            return;
        }

        // 根据唯一项判断新的目标数据唯一项是否已存在于现有数据中
        Edata existed;
        if (!TryGetTargetByUnique(runningContext, expressionContext, target, targets, uniqueFieldsList, out existed))
        {
            // 没有重合数据时，直接加入目标数据即可
            targets.Add(target);
            allProcessed.Add(target);
            return;
        }

        // 存在已有数据 existed，需要处理该已有数据
        if (SameDealWith == ChildBfieldFillingSameDealWith.Modify)
        {
            // 修改已有数据
            expressionContext.VariableSources.Set(Target.GlobalName, existed);
            // 重新对已有数据执行装填
            Filling.Fill(runningContext, expressionContext);
            allProcessed.Add(existed);
        }
        else if (SameDealWith == ChildBfieldFillingSameDealWith.DeleteAndAdd)
        {
            // 删除并新增
            existed.Status = DataStatus.Deleting;
            targets.Add(target);
            allProcessed.Add(existed);
            allProcessed.Add(target);
        }
        else
        {
            // 跳过，保留原数据
            allProcessed.Add(existed);
        }
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="parentData"></param>
    /// <returns></returns>
    private Edata CreateTarget(IRunningContext runningContext, Edata parentData)
    {
        Bentity childBentity = TargetChildBfield.ChildBentity;
        Edata target = childBentity.CreateNew(runningContext);
        target.Status = DataStatus.New;
        target.SetDataKey(childBentity.ParentBfield.EntitySicite, parentData.DataKey);
        return target;
    }

    /// <summary>
    /// 装填行次
    /// </summary>
    /// <param name="targets"></param>
    private void FillLineNumber(IEnumerable<Edata> targets)
    {
        if (TargetLineNumberBfield == null)
        {
            return;
        }

        int lineCounter = 0;
        foreach (Edata target in targets)
        {
            if (target.Status != DataStatus.Deleting)
            {
                target[TargetLineNumberBfield.EntityFieldName] = (++lineCounter);
            }
        }
    }

    /// <summary>
    /// 获取唯一项成员组集合
    /// </summary>
    /// <returns></returns>
    private List<IList<string>> GetAllUniqueFields()
    {
        List<IList<string>> uniqueFieldsList = new List<IList<string>>();
        foreach (EntityField field in TargetChildBfield.ChildBentity.Entity.Fields)
        {
            if (field.Unique)
            {
                uniqueFieldsList.Add(field.GetUniqueFieldNames());
            }
        }
        return uniqueFieldsList;
    }

    /// <summary>
    /// 尝试找到相同的目标数据
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="adding">准备加入的数据</param>
    /// <param name="table"></param>
    /// <param name="uniqueFieldsList"></param>
    /// <param name="result"></param>
    /// <returns></returns>
    private bool TryGetTargetByUnique(IRunningContext runningContext, ExpressionContext expressionContext, Edata adding, EdataTable table, List<IList<string>> uniqueFieldsList, out Edata result)
    {
        if (!Expression.IsNullOrEmpty(IdentifyCondition))
        {
            expressionContext = new ExpressionContext(expressionContext, IdentifyExpressionResource);
        }

        foreach (Edata data in table)
        {
            if (data.Status == DataStatus.Deleting)
            {
                // 不包含已删除的数据
                continue;
            }

            if (Expression.IsNullOrEmpty(IdentifyCondition))
            {
                // 无相同数据判定条件时，采用唯一约束
                foreach (IList<string> uniqueFields in uniqueFieldsList)
                {
                    if (IsEquals(uniqueFields, adding, data))
                    {
                        result = data;
                        return true;
                    }
                }
            }
            else
            {
                // 采用相同数据判定条件
                expressionContext.VariableSources.Set(Adding.GlobalName, adding);
                expressionContext.VariableSources.Set(Existing.GlobalName, data);
                if (IdentifyCondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    result = data;
                    return true;
                }
            }
        }

        result = null;
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="uniqueFields"></param>
    /// <param name="data1"></param>
    /// <param name="data2"></param>
    /// <returns></returns>
    private static bool IsEquals(IList<string> uniqueFields, Edata data1, Edata data2)
    {
        foreach(string uniqueField in uniqueFields)
        {
            if (!Equals(data1[uniqueField], data2[uniqueField]))
            {
                return false;
            }
        }
        return true;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
    {
        if (string.IsNullOrEmpty(ModelComment))
        {
            return $"{runningContext.Resource.GetString(typeof(DataSource))} → {TargetBfield.GetDesigningDisplayName(runningContext)}";
        }
        else
        {
            return $"{runningContext.Resource.GetString(typeof(DataSource))} → {TargetBfield.GetDesigningDisplayName(runningContext)} | {ModelComment}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        if (Method == ChildBfieldFillingMethod.Modify)
        {
            return $"{runningContext.Resource.GetString(Method)}";
        }
        else
        {
            return $"{runningContext.Resource.GetString(Method)}" +
                $" / {runningContext.Resource.GetString(SameDealWith)}" +
                $" / {BooleanUtil.GetDisplayName<ChildBfieldFillingItem>(runningContext.Kernel, nameof(DifferentTargetIsReserved), DifferentTargetIsReserved)}";
        }
    }

    #region 分析模型的依赖情况

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="targetModel"></param>
    /// <returns></returns>
    protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
    {
        (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
        if (level == MetaModelDependentLevel.Strong)
        {
            return (level, model);
        }

        // 装填目标子表字段属强依赖：字段被删除后装填项无法工作，只能删除装填项
        var (level2, model2) = GetHardBfieldDependant(targetModel, TargetBfield);

        // 行次字段（TargetLineNumberBfield 暂未在初始化中绑定，故按字段名比对），属可断开依赖
        AbstractChildBfield targetChildBfield = TargetBfield as AbstractChildBfield;
        if (targetChildBfield != null
            && !String.IsNullOrEmpty(TargetLineNumberBfieldName)
            && targetModel is Bfield lineNumberBfield
            && lineNumberBfield.Parent != null
            && lineNumberBfield.Parent.EntityName == targetChildBfield.ChildBentity.EntityName
            && lineNumberBfield.Name == TargetLineNumberBfieldName)
        {
            (level2, model2) = Max((level2, model2), (MetaModelDependentLevel.Breakable, (IMetaModel)this));
        }

        // 各类条件表达式中的字段引用属可断开依赖：调整表达式即可解除
        var (level3, model3) = Max(
            GetExpressionDependant(runningContext, targetModel, FillingExpressionResource, TargetCondition),
            GetExpressionDependant(runningContext, targetModel, FillingExpressionResource, TargetCountLimitExpression),
            GetExpressionDependant(runningContext, targetModel, FillingExpressionResource, DifferentTargetReservingCondition),
            GetExpressionDependant(runningContext, targetModel, IdentifyExpressionResource, IdentifyCondition));

        // 子装填项（仅在已配置时下钻，避免访问 Filling 属性时创建空实例）
        var (level4, model4) = (MetaModelDependentLevel.None, (IMetaModel)this);
        if (filling != null)
        {
            (level4, model4) = ((ISecondaryMetaModel)filling).ParseDependant(runningContext, targetModel);
        }

        return Max((level, model), (level2, model2), (level3, model3), (level4, model4));
    }

    #endregion
}
