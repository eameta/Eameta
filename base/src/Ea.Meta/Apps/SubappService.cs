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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Meta;

namespace Ea.Apps;

/// <summary>
/// 
/// </summary>
[ServiceAttribute(typeof(ISubappService))]
sealed class SubappService : AbstractPrimaryMetaModelService, ISubappService
{
    private Dictionary<Comb, Subapp> idMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Subapp Get(Comb id)
    {
        return idMap[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="subapp"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out Subapp subapp)
    {
        return idMap.TryGetValue(id, out subapp);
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
        idMap = new Dictionary<Comb, Subapp>();

        foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, Subapp.META_PATH_ROOT, MetaSearchDepth.Descendant, true, false))
        {
            Subapp subapp = metaItem.Deserialize<Subapp>(kernel);

            try
            {
                subapp.InternalInitialize(runningContext);
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(subapp, $"Fail to initialize {nameof(Subapp)}.", ex);
                    continue;
                }
                throw;
            }

            idMap.Add(subapp.Id, subapp);
        }

        return result;
    }
}
