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
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.AI;

/// <summary>
/// 智能体服务
/// </summary>
[ServiceAttribute(typeof(IAiAgentService))]
sealed class AiAgentService : AbstractPrimaryMetaModelService, IAiAgentService
{
    private Dictionary<Comb, AiAgent> idMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public AiAgent Get(Comb id)
    {
        return idMap[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="agent"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out AiAgent agent)
    {
        return idMap.TryGetValue(id, out agent);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override IEnumerable GetModels(IRunningContext runningContext)
    {
        return idMap.Values;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override string OnStartWithResult(IRunningContext runningContext)
    {
        string result = null;
        Kernel kernel = runningContext.Kernel;
        idMap = new Dictionary<Comb, AiAgent>();

        foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, AiAgent.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
        {
            AiAgent aiAgent = metaItem.Deserialize<AiAgent>(kernel);

            try
            {
                ((IPrimaryMetaModel)aiAgent).Initialize(runningContext);
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(aiAgent, $"Fail to initialize {nameof(AiAgent)}.", ex);
                    continue;
                }
                throw;
            }

            idMap.Add(aiAgent.Id, aiAgent);
        }

        return result;
    }
}
