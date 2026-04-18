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
    /// 
    /// </summary>
    private HashSet<string> IncludesHashSet
    {
        get;
        set;
    }

    /// <summary>
    /// 排除字段名集合
    /// </summary>
    public string[] Excludes
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    private HashSet<string> ExcludesHashSet
    {
        get;
        set;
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

        foreach (Bfield bfield in Parent.TargetBentity.Fields)
        {
            if (IsExclusive(bfield.Name))
            {
                continue;
            }

            foreach(EntityField entityField in bfield.EntityFields)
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
        foreach (Bfield bfield in Parent.TargetBentity.Fields)
        {
            if (IsExclusive(bfield.Name))
            {
                continue;
            }
            bfield.Empty(target);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bfieldName"></param>
    /// <returns></returns>
    private bool IsExclusive(string bfieldName)
    {
        if (IsIncludeAll)
        {
            return ExcludesHashSet.Contains(bfieldName);
        }
        else
        {
            return !IncludesHashSet.Contains(bfieldName);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        ExcludesHashSet = Excludes == null ? new() : new(Excludes);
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
}