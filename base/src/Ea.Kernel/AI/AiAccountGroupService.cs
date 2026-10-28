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
/// AI账号组服务
/// </summary>
[ServiceAttribute(typeof(IAiAccountGroupService))]
sealed class AiAccountGroupService : AbstractPrimaryMetaModelService, IAiAccountGroupService
{
    private Dictionary<Comb, AiAccountGroup> idMap;
    private IList<AiAccountGroup> sortedList;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public AiAccountGroup Get(Comb id)
    {
        if (id.IsEmpty)
        {
            return AiAccountGroup.Default;
        }
        return idMap[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="group"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out AiAccountGroup group)
    {
        if (id.IsEmpty)
        {
            group = AiAccountGroup.Default;
            return true;
        }
        return idMap.TryGetValue(id, out group);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public ICollection<AiAccountGroup> GetAll()
    {
        return sortedList;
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

        idMap = new Dictionary<Comb, AiAccountGroup>();
        var list = new List<AiAccountGroup>();

        foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, AiAccountGroup.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
        {
            AiAccountGroup group = metaItem.Deserialize<AiAccountGroup>(kernel);

            try
            {
                ((IPrimaryMetaModel)group).Initialize(runningContext);
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(group, $"Fail to initialize {nameof(AiAccountGroup)}.", ex);
                    continue;
                }
                throw;
            }

            idMap.Add(group.Id, group);
            list.Add(group);
        }

        list.Sort((x, y) => string.Compare(x.DisplayName.Get(runningContext), y.DisplayName.Get(runningContext)));
        list.Insert(0, AiAccountGroup.Default);
        sortedList = list.AsReadOnly();

        return result;
    }
}
