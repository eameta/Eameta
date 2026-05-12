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

    private AiAgentActivityCollection activities;

    /// <summary>
    /// 步骤集合
    /// </summary>
    public AiAgentActivityCollection Activities
    {
        get { return activities ??= new AiAgentActivityCollection(this); }
    }

    /// <summary>
    /// 执行智能体
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    public async Task Execute(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        foreach(var activity in Activities)
        {
            await activity.ExecuteInternal(runningContext, expressionContext);
        }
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
