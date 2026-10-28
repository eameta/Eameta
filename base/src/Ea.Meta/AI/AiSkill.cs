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
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// AI技能（也是一种预定义动作集）
/// </summary>
[XmlSerializable]
[GuidAttribute("185aa003-10b3-4aee-ae08-68a71962f9f4")] //03a05a18b310ee4aae0868a71962f9f4
public sealed class AiSkill: PredefinedBehavior
{
    private AiActivityCollection activities;
    private ExpressionResource expressionResource;

    /// <summary>
    /// 异步（智能体必然是异步的动作集）
    /// </summary>
    [XmlIgnore]
    public override bool IsAsync
    {
        get => true;
        set { }
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb AccountGroupId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public AiAccountGroup AccountGroup
    {
        get;
        private set;
    }

    /// <summary>
    /// 步骤集合
    /// </summary>
    public AiActivityCollection Activities
    {
        get { return activities ??= new AiActivityCollection(this); }
    }

    /// <summary>
    /// AI输出文本
    /// </summary>
    public DataItemResource AiOutput
    {
        get;
        private set;
    }

    /// <summary>
    /// AI第一个输出项Json
    /// </summary>
    public DataItemResource AiFirstChoice
    {
        get;
        private set;
    }

    /// <summary>
    /// AI全部输出项
    /// </summary>
    public DataItemResource AiChoices
    {
        get;
        private set;
    }

    /// <summary>
    /// 历史对话内容（不含开始的system）
    /// </summary>
    public DataItemResource HistoryMessages
    {
        get;
        private set;
    }

    /// <summary>
    /// AI输出工具调用
    /// </summary>
    public DataItemResource AiOutputToolCalls
    {
        get;
        private set;
    }

    /// <summary>
    /// 用量信息（JSON格式）
    /// </summary>
    public DataItemResource Usage
    {
        get;
        private set;
    }

    /// <summary>
    /// 总消耗Token（多轮累加）
    /// </summary>
    public DataItemResource TotalTokens
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public override ExpressionResource ExpressionResource => expressionResource;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected override async Task ExecuteAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        expressionContext.Parameters.Set(TotalTokens.GlobalName, 0L);
        foreach (var activity in Activities)
        {
            await activity.ExecuteInternal(runningContext, expressionContext);
        }
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        AiOutput = DataItemResource.Create<string>(false, Id, nameof(AiOutput)).AddDisplayName("AI输出");
        AiFirstChoice = DataItemResource.Create<JsonObject>(false, Id, nameof(AiFirstChoice)).AddDisplayName("AI输出首备选");
        AiChoices = DataItemResource.Create<JsonArray>(false, Id, nameof(AiChoices)).AddDisplayName("AI输出备选集");
        HistoryMessages = DataItemResource.Create<JsonArray>(false, Id, nameof(HistoryMessages)).AddDisplayName("历史对话");
        AiOutputToolCalls = DataItemResource.Create<string>(false, Id, nameof(AiOutputToolCalls)).AddDisplayName("AI输出工具调用");
        Usage = DataItemResource.Create<JsonObject>(false, Id, nameof(Usage)).AddDisplayName("用量信息JSON");
        TotalTokens = DataItemResource.Create<long>(false, Id, nameof(TotalTokens)).AddDisplayName("总消耗Token数");

        base.Initialize(runningContext);

        expressionResource = new ExpressionResource(base.ExpressionResource);
        expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, new string[] {
            nameof(AiOutput), nameof(AiFirstChoice), nameof(AiChoices), nameof(HistoryMessages), nameof(AiOutputToolCalls), nameof(Usage), nameof(TotalTokens)
        }));

        Activities.InternalInitialize(runningContext);

        if (runningContext.Service<IAiAccountGroupService>().TryGet(AccountGroupId, out AiAccountGroup group))
        {
            AccountGroup = group;
        }
        else
        {
            AccountGroup = AiAccountGroup.Default;
        }
    }

    #endregion
}
