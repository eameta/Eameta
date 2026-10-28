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
/// 智能步骤
/// </summary>
public abstract class AiActivity: SecondaryMetaModelWithCombIdentified
{
    AiActivityDataSources dataSources;
    ExpressionResource expressionResource;
    private ActionSet beforeApi;
    private ActionSet afterApi;

    /// <summary>
    /// 
    /// </summary>
    public override IMetaModel ParentModel => Parent;

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public AiSkill Parent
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
    public AiActivityDataSources DataSources
    {
        get { return dataSources ??= new AiActivityDataSources() { Activity = this }; }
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
            value.IsAsync = true;
        }
        return beforeApi = value;
    }

    /// <summary>
    /// API调用后动作集
    /// </summary>
    public ActionSet AfterApi
    {
        get { return afterApi ?? SetAfterApi(new ActionSet()); }
        set
        {
            SetAfterApi(value);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private ActionSet SetAfterApi(ActionSet value)
    {
        if (value != null)
        {
            value.SetParentMetaModel(this);
            value.PropertyName = nameof(AfterApi);
            value.IsAsync = true;
        }
        return afterApi = value;
    }

    /// <summary>
    /// 
    /// </summary>
    public ExpressionResource ExpressionResourceWithDataSources
    {
        get;
        private set;
    }
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override sealed string InnerGetDesigningPrompt(IRunningContext runningContext)
    {
        List<string> segments = new List<string>();
        AddDesigningPromptSegments(runningContext, segments);
        return CUtil.Join(segments, Formatter.COMMA_SPACE);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="segments"></param>
    protected virtual void AddDesigningPromptSegments(IRunningContext runningContext, List<string> segments)
    {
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
        // API前
        await BeforeApi?.ExecuteAsync(runningContext, expressionContext);

        if (DataSources.IsMultiple)
        {
            // 多数据源
            foreach(ExpressionContext ec in DataSources.CreateMultiple(runningContext, expressionContext))
            {
                // 执行API调用
                await InvokeApiAsync(runningContext, ec);

                // API后
                await AfterApi?.ExecuteAsync(runningContext, ec);
            }
        }
        else
        {
            // 单数据源
            ExpressionContext ec = DataSources.Prepare(runningContext, expressionContext);

            // 执行API调用
            await InvokeApiAsync(runningContext, ec);

            // API后
            await AfterApi?.ExecuteAsync(runningContext, ec);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected async virtual Task InvokeApiAsync(IRunningContext runningContext, ExpressionContext expressionContext)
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
        InitializeAfterApi(runningContext);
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected virtual void InitializeAfterApi(IRunningContext runningContext)
    {
        if (AfterApi != null)
        {
            AfterApi.Initialize(runningContext);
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
        return SecondaryMetaModelPathSegment.Create(nameof(AiSkill.Activities), Plain.Serialize(Id));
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
