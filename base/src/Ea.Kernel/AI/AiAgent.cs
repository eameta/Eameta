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

using Ea.Data;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.AI;

/// <summary>
/// 智能体
/// </summary>
[XmlSerializable]
[GuidAttribute("185aa003-10b3-4aee-ae08-68a71962f9f4")] //03a05a18b310ee4aae0868a71962f9f4
public sealed class AiAgent: PrimaryMetaModelWithDisplayNameCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = @"AiAgent";

    /// <summary>
    /// 用户文本消息
    /// </summary>
    public const string USER_MSG = "UserMsg";
    /// <summary>
    /// 用户输入文本
    /// </summary>
    public const string USER_INPUT = "UserInput";

    /// <summary>
    /// AI输出文本
    /// </summary>
    public const string AI_OUTPUT = "AiOutput";

    private DataResourceDeclaration sourceDeclaration;
    private AiActivityCollection activities;
    private ExpressionResource expressionResource;

    /// <summary>
    /// 数据资源声明，这里有要确保装填目标加入到声明中
    /// </summary>
    public DataResourceDeclaration SourceDeclaration
    {
        get { return sourceDeclaration ??= InitializeSourceDeclaration(new DataResourceDeclaration()); }
        set { sourceDeclaration = InitializeSourceDeclaration(value); }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="drd"></param>
    /// <returns></returns>
    private DataResourceDeclaration InitializeSourceDeclaration(DataResourceDeclaration drd)
    {
        if (drd == null)
        {
            return drd;
        }

        drd.PropertyName = nameof(SourceDeclaration);
        if (drd.OwnerId.IsEmpty)
        {
            drd.OwnerId = Id;
        }
        drd.SetParentMetaModel(this);
        drd.MultiEnable = false;
        return drd;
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
    /// 
    /// </summary>
    public DataItemResource UserMsg
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public DataItemResource UserInput
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public DataItemResource AiOutput
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public override ExpressionResource ExpressionResource => expressionResource;

    /// <summary>
    /// 执行智能体
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <param name="userMsg"></param>
    /// <returns></returns>
    public async Task Execute(IRunningContext runningContext, ExpressionContext expressionContext, string userMsg)
    {
        expressionContext = new ExpressionContext(expressionContext, ExpressionResource);
        expressionContext.Parameters.Set(UserMsg.GlobalName, userMsg);

        foreach (var activity in Activities)
        {
            await activity.ExecuteInternal(runningContext, expressionContext);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        if (runningContext.Service<IAiAccountGroupService>().TryGet(AccountGroupId, out AiAccountGroup group))
        {
            AccountGroup = group;
        }
        else
        {
            AccountGroup = AiAccountGroup.Default;
        }

        UserMsg = DataItemResource.Create<string>(false, Id, USER_MSG);
        UserInput = DataItemResource.Create<string>(false, Id, USER_INPUT);
        AiOutput = DataItemResource.Create<string>(false, Id, AI_OUTPUT);

        expressionResource = new ExpressionResource(base.ExpressionResource);
        expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext, null, new string[] { nameof(UserMsg), nameof(UserInput), nameof(AiOutput) }));

        SourceDeclaration.Initialize(runningContext);
        SourceDeclaration.AddToResource(runningContext, expressionResource);
        expressionResource.ToReadOnly();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
    }
}
