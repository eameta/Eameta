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

using Ea.Acting;
using Ea.Data.Source;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// 智能体步骤
/// </summary>
public abstract class AiAgentActivity: SecondaryMetaModelWithCombIdentified
{
    AiAgentActivityDataSources dataSources;
    ExpressionResource expressionResource;
    private ActionSet beforeApi;

    /// <summary>
    /// 温度（取值范围0.0-2.0）低值确定性高，生成的文本更稳定；高值随机性增加，生成的文本更丰富多样，但可能不太连贯。
    /// </summary>
    public decimal Temperature
    {
        get; set;
    }

    /// <summary>
    /// 核采样（0.0-1.0），低值 (如 0.1): 只保留少数几个最高概率的词，输出非常保守和确定；高值 (如 0.9-1.0): 保留更多候选词，包括一些概率较低的词，从而增加了输出的多样性和创造性。
    /// </summary>
    public decimal TopP
    {
        get; set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public AiAgent Parent
    {
        get;
        internal set;
    }

    /// <summary>
    /// 先决条件
    /// </summary>
    public Expression Precondition
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public AiAgentActivityDataSources DataSources
    {
        get { return dataSources ??= new AiAgentActivityDataSources() { Activity = this }; }
        set
        {
            if (value != null)
            {
                value.Activity = this;
            }
            dataSources = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public virtual bool DataSourcesEnableMultiple
    {
        get => true;
    }

    /// <summary>
    /// 
    /// </summary>
    public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

    /// <summary>
    /// API调用前动作集
    /// </summary>
    public ActionSet BeforeApi
    {
        get { return beforeApi ?? SetBeforeApi(new ActionSet()); }
        set
        {
            SetBeforeApi(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private ActionSet SetBeforeApi(ActionSet value)
    {
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(BeforeApi);
        }
        return beforeApi = value;
    }

    /// <summary>
    /// 
    /// </summary>
    public ExpressionResource ExpressionResourceWithDataSources
    {
        get;
        private set;
    }

    #region 执行

    /// <summary>
    /// 执行本步骤
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    internal async Task ExecuteInternal(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        await Execute(runningContext, expressionContext);
    }

    /// <summary>
    /// 执行本步骤
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    protected virtual async Task Execute(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        // 准备本步处理
        BeforeApi?.Execute(runningContext, expressionContext);

        // 执行API调用
        await InvokeApi(runningContext, expressionContext);

        // 存入API结果
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    private async Task InvokeApi(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        await Task.CompletedTask;
    }

    #endregion

    #region 初始化

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="runningContext"></param>
    internal void InternalInitialize(IRunningContext runningContext)
    {
        DataSources.Initialize(runningContext);
        InitializeSelf(runningContext);
        InitializeBeforeApi(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected virtual void InitializeSelf(IRunningContext runningContext)
    {
        if (Parent != null)
        {
            ExpressionResourceWithDataSources = Parent.ExpressionResource;
        }
        else
        {
            ExpressionResourceWithDataSources = ParentModel.ExpressionResource;
        }
        if (!DataSources.IsEmpty)
        {
            ExpressionResourceWithDataSources = DataSources.Prepare(runningContext, ExpressionResourceWithDataSources);
        }

        expressionResource = new ExpressionResource(ExpressionResourceWithDataSources);
        if (this is IMetaModelEasyExpressionResource)
        {
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));
        }
        expressionResource.Initialize(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected virtual void InitializeBeforeApi(IRunningContext runningContext)
    {
        if (BeforeApi != null)
        {
            BeforeApi.Initialize(runningContext);
        }
    }

    #endregion

    #region 模型相关方法

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override SecondaryMetaModelPathSegment CreatePathSegment()
    {
        return new SecondaryMetaModelPathSegment(nameof(AiAgent.Activities), Plain.Serialize(Id));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
    {
        return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
    }

    #endregion
}
