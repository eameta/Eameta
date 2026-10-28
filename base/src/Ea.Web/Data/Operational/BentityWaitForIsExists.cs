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

using Ea.Api;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Operational;
using Ea.Web.Operational;
using Ea.Web.Script;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Operational;

/// <summary>
/// 业务表操作条件查询重试控件
/// </summary>
[ControlTag(ControlTag.Entity, nameof(EntityControlTag.View))]
[XmlSerializable]
[Script(AfterImports = new string[] { "Ea.Web.Data.Operational.BentityWaitForIsExists.js" })]
[GuidAttribute("a7d3a103-f709-448a-b702-3e0cd1ec72ab")] //03a1d3a709f78a44b7023e0cd1ec72ab
public sealed class BentityWaitForIsExists : Control, IBentityOperationControl
{
    private BentityOperation operation;

    /// <summary>
    /// 
    /// </summary>
    public BentityWaitForIsExists()
        : base(DataResourceCreatingType.Inherit)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb OperationId
    {
        get;
        set;
    }

    /// <summary>
    /// 立即执行
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool Immediate
    {
        get;
        set;
    }

    /// <summary>
    /// 筛选条件
    /// </summary>
    [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(QueryExpressionResourceCreator))]
    public Expression FilterCondition
    {
        get;
        set;
    }

    /// <summary>
    /// 查询目标表资源项
    /// </summary>
    public DataItemResource Target
    {
        get;
        private set;
    }

    /// <summary>
    /// 查询目标表达式资源
    /// </summary>
    public ExpressionResource TargetExpressionResource
    {
        get;
        private set;
    }

    /// <summary>
    /// 频率间隔
    /// </summary>
    [XmlIgnoreValue(10)]
    public int Interval
    {
        get;
        set;
    } = 10;

    /// <summary>
    /// 动作类型
    /// </summary>
    [PropertyDesigner(InstantSaving = true)]
    public BentityWaitForActionType ActionType
    {
        get;
        set;
    }

    /// <summary>
    /// 局部刷新控件
    /// </summary>
    [PropertyDesigner(DataType2 = typeof(IDesignIdControl), IgnoreDynamicPredict = typeof(IgnoreDynamicPredictRefrshTarget))]
    public Comb RefrshTargetId
    {
        get;
        set;
    }

    /// <summary>
    /// 点击控件
    /// </summary>
    [PropertyDesigner(DataType2 = typeof(IDesignIdControl), IgnoreDynamicPredict = typeof(IgnoreDynamicPredictClickTarget))]
    public Comb ClickTargetId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        Comb targetControlDesignId = ActionType == BentityWaitForActionType.Refresh ? RefrshTargetId : ClickTargetId;
        if (OperationId.IsEmpty || targetControlDesignId.IsEmpty)
        {
            SetVisible(false);
            return;
        }

        JsonObject postBody = new JsonObject();

        // 查询条件
        if (!Expression.IsNullOrEmpty(FilterCondition))
        {
            Expression replaced = FilterCondition;
            if (TargetExpressionResource == null)
            {
                Initialize(RunningContext);
            }
            if (!Expression.IsPlain(RunningContext, TargetExpressionResource, FilterCondition))
            {
                ExpressionContext expressionContext = new ExpressionContext(CreateExpressionContext(), TargetExpressionResource);
                replaced = FilterCondition.ToPlain(RunningContext, expressionContext);
            }

            // 处理条件，非查询量的变量和局部参数提前估值
            postBody.AddValue(nameof(FilterCondition), new ExpressionCompressed(replaced).ToString())
                .AddValue(nameof(TargetExpressionResource), Kernel.Plain.Serialize(TargetExpressionResource));
        }

        UrlBuilder queryUrl = UrlBuilder.Create<Query>(Kernel)
            .Add(Query.PARAM_OPERATION, OperationId);

        JsonObject options = new JsonObject()
            .AddValue("interval", Math.Max(Interval, 3))
            .AddValue("immediate", Immediate)
            .AddValue("url", queryUrl.ToAbsoluteUrl(RunningContext, Request))
            .Add("postBody", postBody)
            .AddValue("actionType", ActionType.ToString());

        DesigningInformation designingInformation = GetDesigningInformation();
        if (designingInformation != null)
        {
            DesigningControlInformation designingControlInformation = designingInformation.Get(targetControlDesignId);
            if (designingControlInformation != null)
            {
                designingControlInformation.Control.IsShowClientId = true;
                options.AddValue("targetControl", designingControlInformation.Control.ClientId);
            }
        }

        Script.RegisterAfterJs(new JavascriptBuilder("new BentityWaitForIsExists(").Append(options).Append(").start();"), isModule: true);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        if (OperationId.IsEmpty)
        {
            return;
        }

        operation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);

        Target = DataItemResource.Create<Edata>(false, DesignId, nameof(Target), string.Empty)
            .AddSpecs(operation.Bentity.ToSpecs())
            .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(typeof(BentityWaitForIsExists), nameof(Target)));

        TargetExpressionResource = new ExpressionResource(ExpressionResource);
        TargetExpressionResource.Providers.Add(new VariableExpressionResourceProvider(Target, "查询目标"));
        TargetExpressionResource.Queriables.Set(Target.GlobalName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);
    }

    #region 点击目标预测

    /// <summary>
    /// 
    /// </summary>
    private sealed class IgnoreDynamicPredictClickTarget : IControlPropertyIgnoreDynamicPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controlAnatomy"></param>
        /// <param name="propertyAnatomy"></param>
        /// <param name="instance"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
        {
            BentityWaitForIsExists control = (BentityWaitForIsExists)instance;
            return control.ActionType != BentityWaitForActionType.InvokeClick;
        }
    }

    #endregion

    #region 刷新目标预测

    /// <summary>
    /// 
    /// </summary>
    private sealed class IgnoreDynamicPredictRefrshTarget : IControlPropertyIgnoreDynamicPredict
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controlAnatomy"></param>
        /// <param name="propertyAnatomy"></param>
        /// <param name="instance"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        bool IControlPropertyIgnoreDynamicPredict.Predict(IRunningContext runningContext, ControlAnatomy controlAnatomy, ControlValuePropertyAnatomy propertyAnatomy, Control instance, object propertyValue)
        {
            BentityWaitForIsExists control = (BentityWaitForIsExists)instance;
            return control.ActionType != BentityWaitForActionType.Refresh;
        }
    }

    #endregion

    #region 查询表达式上下文资源创建器

    /// <summary>
    /// 
    /// </summary>
    private sealed class QueryExpressionResourceCreator : AbstractControlExpressionResourceCreator<BentityWaitForIsExists>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        protected override ExpressionResource Create(IRunningContext runningContext, BentityWaitForIsExists control)
        {
            if (control.TargetExpressionResource == null)
            {
                control.Initialize(runningContext);
            }
            return control.TargetExpressionResource;
        }
    }

    #endregion

    #region 查询

    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_OPERATION, typeof(Comb), true)]
    [GuidAttribute("a5d3a103-7d12-47bb-b930-f3477252e8ca")] //03a1d3a5127dbb47b930f3477252e8ca
    internal sealed class Query: AbstractApiHandler<ApiBooleanReturn, bool>
    {
        /// <summary>
        /// 操作
        /// </summary>
        public const string PARAM_OPERATION = "operation";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override bool Process()
        {
            Comb operationId = QueryString.Get<Comb>(PARAM_OPERATION);
            BentityOperation operation = Service<IOperationService>().Get<BentityOperation>(operationId);

            JsonObject inputJson = ReadPostJsonInput<JsonObject>();
            ExpressionResource expressionResource = Kernel.Plain.Deserialize<ExpressionResource>(inputJson.GetValue<string>(nameof(TargetExpressionResource)));
            expressionResource.Initialize(RunningContext);
            Expression filterCondition = null;
            if (inputJson.TryGetValue(nameof(FilterCondition), out string filterConditionString))
            {
                filterCondition = Kernel.Plain.Deserialize<ExpressionCompressed>(filterConditionString).Value;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(RunningContext, expressionResource);

            ICriteria criteria = RunningContext.Actuator<IDao>()
                .CreateCriteria(expressionContext, false)
                .Add(filterCondition, true);

            operation.ProcessCriteria(RunningContext, Principal.Current, criteria, true);

            return criteria.Exists();
        }
    }

    #endregion
}