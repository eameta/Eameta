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

using Ea.Authorization.Data;
using Ea.Emit;
using Ea.Meta;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Usual;

/// <summary>
/// 
/// </summary>
[Service(typeof(IUsualQueryService), typeof(IBentityService))]
internal sealed class UsualQueryService : AbstractPrimaryMetaModelService, IUsualQueryService
{
    private Dictionary<Comb, UsualQuery> idMap;
    private Dictionary<string, List<UsualQuery>> entityListMap;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public UsualQuery Get(Comb id)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);
        return idMap[id];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="entityName"></param>
    /// <returns></returns>
    public ICollection<UsualQuery> GetAll(string entityName)
    {
        if (entityListMap.TryGetValue(entityName, out List<UsualQuery> queries))
        {
            return queries.AsReadOnly();
        }
        else
        {
            return Array.Empty<UsualQuery>();
        }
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
        Kernel kernel = runningContext.Kernel;
        idMap = new Dictionary<Comb, UsualQuery>();
        entityListMap = new Dictionary<string, List<UsualQuery>>();

        string errMsg = null;
        foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, UsualQuery.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
        {
            UsualQuery usualQuery = metaItem.Deserialize<UsualQuery>(kernel);
            try
            {
                ((IPrimaryMetaModel)usualQuery).Initialize(runningContext);
            }
            catch (Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    errMsg = ex.Message;
                    Logger.Error(usualQuery, $"初始化{runningContext.GetString(typeof(UsualQuery))}（Id={usualQuery.Id}）时发生异常。", ex);
                    continue;
                }
                throw;
            }

            idMap.Add(usualQuery.Id, usualQuery);
            CUtil.EnsureList(entityListMap, usualQuery.EntityName).Add(usualQuery);
        }

        return errMsg;
    }
}
