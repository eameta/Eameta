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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Web.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Operational;

/// <summary>
/// 获取主键和标志数组
/// </summary>
[QueryString(PARAM_OPERATION, typeof(Comb), true)]
[QueryString(PARAM_BFIELD, typeof(string), false)]
[QueryString(PARAM_HOST, typeof(int), false)]
[QueryString(PARAM_HOST_ID, typeof(Comb), false)]
[QueryString(PARAM_KEYWORD, typeof(string), false)]
[GuidAttribute("945d9103-a350-4e77-855c-9759bcb62e08")] //03915d9450a3774e855c9759bcb62e08
public sealed class GetIdTokens : AbstractApiHandler<IdTokenArrayApiReturn, IdTokenArray>
{
    /// <summary>
    /// 操作
    /// </summary>
    public const string PARAM_OPERATION = "op";
    /// <summary>
    /// 宿主字段
    /// </summary>
    public const string PARAM_BFIELD = "bf";
    /// <summary>
    /// 宿主表
    /// </summary>
    public const string PARAM_HOST = "hos";
    /// <summary>
    /// 宿主表数据Id
    /// </summary>
    public const string PARAM_HOST_ID = "hosi";
    /// <summary>
    /// 关键词
    /// </summary>
    public const string PARAM_KEYWORD = "k";

    /// <summary>
    /// 最多查10条
    /// </summary>
    private const int MAX = 10;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override IdTokenArray Process()
    {
        Comb operationId = QueryString.Get<Comb>(PARAM_OPERATION);
        QueryOperation operation = Service<IOperationService>().Get<QueryOperation>(operationId);

        try
        {
            operation.Check(RunningContext, false);
        }
        catch(UnauthorizedException ex)
        {
            // 无权限
            return new IdTokenArray() { Comment = ex.Message };
        }

        ExpressionResource queryExpressionResource;
        Expression condition = null;
        (string, Edata)? variableSoruce = null;

        string bfieldName = QueryString.GetString(PARAM_BFIELD);
        if (!string.IsNullOrEmpty(bfieldName))
        {
            Bentity hostBentity = Service<IBentityService>().Get(QueryString.Get<int>(PARAM_HOST));
            AbstractSiciteBfield hostBfield = hostBentity.Fields.Get<AbstractSiciteBfield>(bfieldName);

            SiciteBfieldIntercomputation intercomputation;
            if (SiciteBfieldIntercomputation.TryGet(RunningContext, hostBfield, out intercomputation))
            {
                foreach (BfieldIntercomputationItem intercomputationItem in intercomputation.Items)
                {
                    condition = Expression.And(condition, intercomputationItem.FilterCondition);
                }
                queryExpressionResource = intercomputation.SourceExpressionResource;

                Edata hostData;
                if (QueryString.TryGet<Comb>(PARAM_HOST_ID, out Comb hostDataId))
                {
                    DataKey hostDataKey = new DataKey(hostBfield.Parent.Entity.Sn, hostDataId);
                    hostData = new DataIslandInquiry(RunningContext).Get(RunningContext, hostDataKey);
                }
                else
                {
                    // 没有主数据，可能是查询控件
                    hostData = new Edata(hostBfield.Parent.Entity);
                }

                variableSoruce = (intercomputation.HostSourcePrefix, hostData);
            }
            else
            {
                queryExpressionResource = new ExpressionResource(hostBfield.TargetBentity.GetDynamicExpressionResource(RunningContext));
                queryExpressionResource.Queriables.Set(hostBfield.TargetBentity.SourcePrefix);
            }
        }
        else
        {
            queryExpressionResource = new ExpressionResource(operation.Bentity.ExpressionResource);
            queryExpressionResource.Queriables.Set(operation.Bentity.SourcePrefix);
        }

        ICriteria criteria = CreateCriteria(queryExpressionResource, variableSoruce, condition);

        string keyword = QueryString.GetString(PARAM_KEYWORD);
        if (string.IsNullOrEmpty(keyword))
        {
            return GetIdTokenArray(operation.Bentity, criteria);
        }

        // 精确匹配
        ProcessEqKeywordCondition(criteria, operation.Bentity, keyword);
        IdTokenArray resultEqs = GetIdTokenArray(operation.Bentity, criteria);
        if (resultEqs.Count > 1)
        {
            return resultEqs;
        }

        // 头部匹配
        criteria = CreateCriteria(queryExpressionResource, variableSoruce, condition);
        ProcessStartWithKeywordCondition(criteria, operation.Bentity, keyword);
        IdTokenArray resultStartWiths = GetIdTokenArray(operation.Bentity, criteria);
        if (resultStartWiths.Count > 1)
        {
            if (resultEqs.Count == 1)
            {
                IdToken eqItem = resultEqs.Items[0];
                List<IdToken> idTokens = new(resultStartWiths.Items);
                idTokens.RemoveAll(item => item.Id == eqItem.Id);
                idTokens.Insert(0, eqItem);
                resultStartWiths.Items = idTokens.ToArray();
            }
            return resultStartWiths;
        }

        // 任意位置匹配（查询效率低，仅当前两个无记录时采用）
        criteria = CreateCriteria(queryExpressionResource, variableSoruce, condition);
        ProcessAnyKeywordCondition(criteria, operation.Bentity, keyword);
        return GetIdTokenArray(operation.Bentity, criteria);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="expressionResource"></param>
    /// <param name="variableSource"></param>
    /// <param name="condition"></param>
    /// <returns></returns>
    private ICriteria CreateCriteria(ExpressionResource expressionResource, (string, Edata)? variableSource, Expression condition)
    {
        ICriteria criteria = RunningContext.Actuator<IDao>()
            .CreateCriteria(expressionResource, false)
            .SetMaxResults(MAX);

        if (variableSource != null)
        {
            criteria.ExpressionContext.VariableSources.Set(variableSource.Value.Item1, variableSource.Value.Item2);
        }

        if (!Expression.IsNullOrEmpty(condition))
        {
            criteria.Add(condition);
        }

        return criteria;
    }

    /// <summary>
    /// 处理等于关键词条件
    /// </summary>
    /// <param name="criteria"></param>
    /// <param name="bentity"></param>
    /// <param name="keyword"></param>
    private void ProcessEqKeywordCondition(ICriteria criteria, Bentity bentity, string keyword)
    {
        if (!bentity.Entity.HasTokenField)
        {
            return;
        }
        criteria.Add(VariableExpression.Eq(bentity.Entity.TokenFieldName, keyword));
    }

    /// <summary>
    /// 处理以关键词开头条件
    /// </summary>
    /// <param name="criteria"></param>
    /// <param name="bentity"></param>
    /// <param name="keyword"></param>
    private void ProcessStartWithKeywordCondition(ICriteria criteria, Bentity bentity, string keyword)
    {
        if (!bentity.Entity.HasTokenField)
        {
            return;
        }
        criteria.Add(new LikeExpression(bentity.Entity.TokenFieldName, LikeMatchMode.Start, keyword));
    }

    /// <summary>
    /// 处理关键词包含条件
    /// </summary>
    /// <param name="criteria"></param>
    /// <param name="bentity"></param>
    /// <param name="keyword"></param>
    private void ProcessAnyKeywordCondition(ICriteria criteria, Bentity bentity, string keyword)
    {
        if (!bentity.Entity.HasTokenField)
        {
            return;
        }
        criteria.Add(new LikeExpression(bentity.Entity.TokenFieldName, LikeMatchMode.Any, keyword));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bentity"></param>
    /// <param name="criteria"></param>
    /// <returns></returns>
    public IdTokenArray GetIdTokenArray(Bentity bentity, ICriteria criteria)
    {
        List<IdToken> list;

        if (bentity.Entity.Tree != null)
        {
            list = IdToken.ToIdTokens(RunningContext, new EdataForest(bentity.Entity, criteria.List()));
        }
        else
        {
            list = new List<IdToken>();
            foreach (Edata data in criteria.List())
            {
                list.Add(new IdToken(data.Id, data.GetToken(Kernel)));
            }
        }

        IdTokenArray array = new IdTokenArray();
        array.Total = array.Count = list.Count;
        array.Items = list.ToArray();

        return array;
    }
}
