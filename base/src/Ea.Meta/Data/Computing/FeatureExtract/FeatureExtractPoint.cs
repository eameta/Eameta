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

using Ea.Data.Expressive;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.FeatureExtract;

/// <summary>
/// 特征提取点
/// </summary>
[XmlSerializable]
[GuidAttribute("2de09503-3488-482f-bc8f-97c0baa07227")] //0395e02d88342f48bc8f97c0baa07227
public sealed class FeatureExtractPoint : SecondaryMetaModelWithCombIdentified
{
    private FeatureExtractComputingTargetFilling filling;
    private ExpressionResource expressionResource;
    private string sourceSourcePrefix;

    /// <summary>
    /// 先决条件
    /// </summary>
    public Expression Precondition
    {
        get;
        set;
    }

    /// <summary>
    /// 来源关联关系（目前只考虑一层负向）
    /// </summary>
    [XmlIgnoreValue("")]
    public string SourceJoinPrefix
    {
        get;
        set;
    }

    /// <summary>
    /// 来源关联关系（目前只考虑一层负向）
    /// </summary>
    [XmlIgnore]
    public JoinSequence SourceJoinSequence
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public string SourceSourcePrefix
    {
        get => sourceSourcePrefix ?? Parent.SourceSourcePrefix;
    }

    /// <summary>
    /// 关联后先决条件
    /// </summary>
    public Expression JoinPrecondition
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public FeatureExtractComputingTargetFilling Filling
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
    /// 
    /// </summary>
    [XmlIgnore]
    public FeatureExtractComputing Parent
    {
        get => (FeatureExtractComputing) ParentModel;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
    {
        return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
    }

    /// <summary>
    /// 根据来源数据提取特征数据
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="source">来源数据</param>
    /// <param name="results">结果集合</param>
    internal void Extract(IRunningContext runningContext, ExpressionContext expressionContext, Edata source, List<Edata> results)
    {
        // 关联关系前的先决条件
        if (!Expression.IsNullOrEmpty(Precondition))
        {
            if (!Precondition.Evaluate<bool>(runningContext, expressionContext))
            {
                // 不符合先决条件
                return;
            }
        }

        foreach(Edata fillingSource in SourceJoinSequence.Inquiry(runningContext, source, null))
        {
            ExpressionContext fillingExpressionContext = new ExpressionContext(expressionContext, ExpressionResource);
            expressionContext.VariableSources.Set(SourceSourcePrefix, fillingSource);

            if (!Expression.IsNullOrEmpty(JoinPrecondition))
            {
                if (!JoinPrecondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    // 不符合关联后先决条件，跳过
                    continue;
                }
            }

            Edata result = Parent.TargetBentity.CreateNew(runningContext);
            result.SetDataKey(Parent.TargetIdCiteBfield.EntityIdCite, source.DataKey);

            expressionContext.VariableSources.Set(Parent.TargetSourcePrefix, result);
            Filling.Fill(runningContext, fillingExpressionContext, new FillingSettings(false));

            // 确保目标线索字段被正确装填
            result.SetDataKey(Parent.TargetIdCiteBfield.EntityIdCite, source.DataKey);
            results.Add(result);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    internal void Initialize(IRunningContext runningContext)
    {
        SourceJoinSequence = JoinSequence.Parse(runningContext, Parent.SourceEntityName, SourceJoinPrefix);

        // 创建新的来源数据资源项（即使关系为空时就是根来源表）
        Bentity sourceBentity = runningContext.Service<IBentityService>().Get(SourceJoinSequence.EndEntity.Name);
        VariableExpressionResourceProvider verp = new VariableExpressionResourceProvider(Id, string.Empty, sourceBentity);
        sourceSourcePrefix = verp.VariableSourceGlobalName;
        expressionResource = new ExpressionResource(Parent.ExpressionResource);
        expressionResource.Providers.Add(verp);

        Filling.EnsureInitialized(runningContext);

        JoinEntityFieldBits jefb = Parent.SourceListenFields.EnsureJoinEntity(SourceJoinSequence);
        jefb.AddRange(Filling.GetSourceFieldBits(runningContext, SourceSourcePrefix).EnsureRoot().Bits.GetFields());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return SecondaryMetaModelPathSegment.Create(nameof(FeatureExtractComputing.Points), Id);
    }
}
