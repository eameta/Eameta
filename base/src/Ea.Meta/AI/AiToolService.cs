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
/// AI工具服务
/// </summary>
[ServiceAttribute(typeof(IAiToolService))]
sealed class AiToolService : AbstractPrimaryMetaModelService, IAiToolService
{
    private List<AiTool> metaModels;
    private Dictionary<Comb, AiTool> idMap;
    private Dictionary<string, AiTool> nameMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public AiTool Get(Comb id)
    {
        return idMap[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="tool"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out AiTool tool)
    {
        return idMap.TryGetValue(id, out tool);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public AiTool Get(string name)
    {
        ArgumentValidation.CheckEmpty(nameof(name), name);
        return nameMap[name];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public ICollection<AiTool> GetAllMetaModels()
    {
        return metaModels.AsReadOnly();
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
        metaModels = new List<AiTool>();
        idMap = new Dictionary<Comb, AiTool>();
        nameMap = new Dictionary<string, AiTool>();

        foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, AiTool.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
        {
            AiTool tool = metaItem.Deserialize<AiTool>(kernel);

            try
            {
                ((IPrimaryMetaModel)tool).Initialize(runningContext);
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(tool, $"Fail to initialize {nameof(AiTool)}.", ex);
                    continue;
                }
                throw;
            }

            idMap.Add(tool.Id, tool);
            nameMap.Add(tool.Name, tool);
            metaModels.Add(tool);
        }

        // 获取内嵌工具
        foreach(var tool in kernel.Extension.CreateInstances<AiInbuiltFuncTool>())
        {
            ((IPrimaryMetaModel)tool).Initialize(runningContext);
            idMap.Add(tool.Id, tool);
            nameMap.Add(tool.Name, tool);
        }

        return result;
    }
}
