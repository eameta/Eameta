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
using Ea.Meta;

namespace Ea.Globalization;

/// <summary>
/// 
/// </summary>
[Service(typeof(IMultilingualPhraseService), typeof(IModuleService))]
sealed class MultilingualPhraseService : AbstractPrimaryMetaModelService, IMultilingualPhraseService
{
    private Dictionary<Comb, MultilingualPhrase> dictionary;
    private Dictionary<Comb, List<MultilingualPhrase>> moduleMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public MultilingualPhrase Get(Comb id)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);
        try
        {
            return dictionary[id];
        }
        catch(KeyNotFoundException ex)
        {
            throw new EaException(string.Format("Not found MultilingualPhrase by id \"{0}\".", id), ex);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="phrase"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out MultilingualPhrase phrase)
    {
        return dictionary.TryGetValue(id, out phrase);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="moduleId"></param>
    /// <returns></returns>
    public ICollection<MultilingualPhrase> GetAll(Comb moduleId)
    {
        if (moduleMap.TryGetValue(moduleId, out List<MultilingualPhrase> list))
        {
            return list.AsReadOnly();
        }
        return Array.Empty<MultilingualPhrase>();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    protected override IEnumerable GetModels(IRunningContext runningContext)
    {
        return dictionary.Values;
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

        dictionary = new Dictionary<Comb, MultilingualPhrase>();
        moduleMap = new Dictionary<Comb, List<MultilingualPhrase>>();

        foreach (MultilingualPhrase phrase in MetaUtil.GetAllEvery<MultilingualPhrase>(runningContext, MultilingualPhrase.META_PATH_ROOT, MetaSearchDepth.Children, true))
        {
            dictionary.Add(phrase.Id, phrase);
            if (!moduleMap.TryGetValue(phrase.ModuleId, out List<MultilingualPhrase> list))
            {
                list = new List<MultilingualPhrase>();
                moduleMap.Add(phrase.ModuleId, list);
            }
            list.Add(phrase);
        }

        return result;
    }
}
