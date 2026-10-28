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

using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Data.Filling;

/// <summary>
/// 表数据克隆（来源表和目标表相同）
/// </summary>
[XmlSerializable]
[GuidAttribute("8e589f03-9594-42cc-b313-25735f2523dc")] //039f588e9495cc42b31325735f2523dc
public sealed class EdataCloneFillingItem : AbstractEdataToAnyFillingItem
{
    private HashSet<string> includesHashSet;
    private HashSet<string> excludesHashSet;

    /// <summary>
    /// 是否包含所有字段
    /// </summary>
    [XmlIgnoreValue(true)]
    public bool IsIncludeAll
    {
        get;
        set;
    } = true;

    /// <summary>
    /// 包含字段名集合
    /// </summary>
    public string[] Includes
    {
        get;
        set;
    }

    /// <summary>
    /// 包含字段名集合（延迟构建）
    /// </summary>
    private HashSet<string> IncludesHashSet => includesHashSet ??= new(Includes ?? Array.Empty<string>());

    /// <summary>
    /// 排除字段名集合
    /// </summary>
    public string[] Excludes
    {
        get;
        set;
    }

    /// <summary>
    /// 排除字段名集合（延迟构建）
    /// </summary>
    private HashSet<string> ExcludesHashSet => excludesHashSet ??= new(Excludes ?? Array.Empty<string>());

    /// <summary>
    /// 判断目标字段是否允许被克隆（运行时与设计器共用同一口径）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="bfield"></param>
    /// <returns></returns>
    public static bool IsClonableField(IRunningContext runningContext, Bfield bfield)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(bfield), bfield);

        // 标识字段参与克隆会改写目标数据的标识
        if (bfield is IdBfield || bfield is IntIdBfield)
        {
            return false;
        }

        // 自动字段和不可输入字段由平台或公式维护，不参与克隆
        return !bfield.IsAuto && bfield.GetIsInputable(runningContext);
    }

    /// <summary>
    /// 获取允许被克隆的目标字段（运行时与设计器共用同一口径）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="targetBentity"></param>
    /// <returns></returns>
    public static IEnumerable<Bfield> GetClonableFields(IRunningContext runningContext, Bentity targetBentity)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(targetBentity), targetBentity);

        foreach (Bfield bfield in targetBentity.Fields)
        {
            if (IsClonableField(runningContext, bfield))
            {
                yield return bfield;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="targetName"></param>
    /// <param name="settings"></param>
    protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings settings)
    {
        Edata sourceData;
        if (!TryGetSingleSource(runningContext, expressionContext, out sourceData))
        {
            return;
        }

        Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
        CopyFields(runningContext, sourceData, target);
    }

    /// <summary>
    /// 按可克隆字段把来源数据的值复制到目标数据
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="sourceData"></param>
    /// <param name="target"></param>
    internal void CopyFields(IRunningContext runningContext, Edata sourceData, Edata target)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(sourceData), sourceData);
        ArgumentValidation.CheckNull(nameof(target), target);

        foreach (Bfield bfield in GetClonableFields(runningContext, Parent.TargetBentity))
        {
            if (IsExclusive(bfield))
            {
                continue;
            }

            foreach (EntityField entityField in bfield.EntityFields)
            {
                target[entityField.Index] = sourceData[entityField.Index];
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="targetName"></param>
    protected override void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
    {
        Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
        EmptyFields(runningContext, target);
    }

    /// <summary>
    /// 按可克隆字段清空目标数据
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="target"></param>
    internal void EmptyFields(IRunningContext runningContext, Edata target)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        ArgumentValidation.CheckNull(nameof(target), target);

        foreach (Bfield bfield in GetClonableFields(runningContext, Parent.TargetBentity))
        {
            if (IsExclusive(bfield))
            {
                continue;
            }
            bfield.Empty(target);
        }
    }

    /// <summary>
    /// 判断目标字段是否被排除在克隆之外
    /// </summary>
    /// <param name="bfield"></param>
    /// <returns></returns>
    private bool IsExclusive(Bfield bfield)
    {
        if (IsIncludeAll)
        {
            return ExcludesHashSet.Contains(bfield.Name);
        }
        else
        {
            return !IncludesHashSet.Contains(bfield.Name);
        }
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
            return $"{GetSourceDesigningDisplayName(runningContext)} → {Parent.TargetBentity.DisplayName.Get(runningContext)}";
        }
        else
        {
            return $"{ModelComment} | {GetSourceDesigningDisplayName(runningContext)} → {Parent.TargetBentity.DisplayName.Get(runningContext)}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        return $"{GetSourceDesigningPrompt(runningContext)} → {Parent.TargetBentity.GetDesigningDisplayName(runningContext)}";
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

        // 包含/排除字段清单中列出的字段被删除后，仅需调整清单即可解除依赖，属可断开依赖
        if (targetModel is Bfield bfield && bfield.Parent != null && Parent?.TargetBentity != null
            && bfield.Parent.EntityName == Parent.TargetBentity.EntityName
            && (IncludesHashSet.Contains(bfield.Name) || ExcludesHashSet.Contains(bfield.Name)))
        {
            return (MetaModelDependentLevel.Breakable, this);
        }

        return (level, model);
    }

    #endregion
}