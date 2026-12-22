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
using Ea.Text;
using Ea.Web.Properties;
using System;
using System.Collections.Generic;
using System.Reflection;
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
[QueryString(PARAM_OFFSET, typeof(int), false)]
[QueryString(PARAM_ITEM_TEMPLATE, typeof(string), false)]
[GuidAttribute("945d9103-a350-4e77-855c-9759bcb62e08")] //03915d9450a3774e855c9759bcb62e08
public sealed class GetIdTokens : AbstractApiHandler<IdTokenArrayApiReturn, IdTokenArray>
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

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
    /// 偏移量（已加载条数）
    /// </summary>
    public const string PARAM_OFFSET = "off";

    /// <summary>
    /// 选项模版（压缩后的文本）
    /// </summary>
    public const string PARAM_ITEM_TEMPLATE = "it";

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

        // 已加载条数（用于下拉翻页；缺省时按首页处理）
        int offset = 0;
        if (QueryString.TryGet<int>(PARAM_OFFSET, out int currentOffset) && currentOffset > 0)
        {
            offset = currentOffset;
        }

        // 选项模版：客户端以压缩文本传递，避免 URL 过长（可选参数必须用 TryGet，GetString 在缺省时会抛异常）
        string itemTemplate = null;
        if (QueryString.TryGet<string>(PARAM_ITEM_TEMPLATE, out string template) && !string.IsNullOrEmpty(template))
        {
            try
            {
                itemTemplate = Util.UnzipBase64Url(template, IdTokenPaging.ItemTemplateMaxSize);
            }
            catch (Exception ex)
            {
                // 模版无法还原时不影响查询，回退为纯标志显示
                Logger.Error("GetIdTokens item template unzip failed.", ex);
            }
        }

        ExpressionResource queryExpressionResource;
        Expression condition = null;
        (string, Edata)? variableSoruce = null;

        string bfieldName = QueryString.TryGet<string>(PARAM_BFIELD, out string bfieldValue) ? bfieldValue : null;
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

        ICriteria criteria = CreateCriteria(queryExpressionResource, variableSoruce, condition, offset, operation.Bentity);

        string keyword = QueryString.TryGet<string>(PARAM_KEYWORD, out string keywordValue) ? keywordValue : null;
        if (string.IsNullOrEmpty(keyword))
        {
            return GetIdTokenArray(operation.Bentity, criteria, offset, itemTemplate);
        }

        // 精确匹配
        ProcessEqKeywordCondition(criteria, operation.Bentity, keyword);
        IdTokenArray resultEqs = GetIdTokenArray(operation.Bentity, criteria, offset, itemTemplate);
        if (resultEqs.Count > 1)
        {
            return resultEqs;
        }

        // 头部匹配（结果按标志排序，精确匹配项自然居首，无需再手工插入）
        criteria = CreateCriteria(queryExpressionResource, variableSoruce, condition, offset, operation.Bentity);
        ProcessStartWithKeywordCondition(criteria, operation.Bentity, keyword);
        IdTokenArray resultStartWiths = GetIdTokenArray(operation.Bentity, criteria, offset, itemTemplate);
        if (resultStartWiths.Count > 1)
        {
            return resultStartWiths;
        }

        // 任意位置匹配（查询效率低，仅当前两个无记录时采用）
        criteria = CreateCriteria(queryExpressionResource, variableSoruce, condition, offset, operation.Bentity);
        ProcessAnyKeywordCondition(criteria, operation.Bentity, keyword);
        return GetIdTokenArray(operation.Bentity, criteria, offset, itemTemplate);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="expressionResource"></param>
    /// <param name="variableSource"></param>
    /// <param name="condition"></param>
    /// <param name="offset">偏移量（已加载条数）</param>
    /// <param name="bentity">目标表</param>
    /// <returns></returns>
    private ICriteria CreateCriteria(ExpressionResource expressionResource, (string, Edata)? variableSource, Expression condition, int offset, Bentity bentity)
    {
        // 翻页偏移与页大小：树形数据不按偏移切片（会拆散父子层级）
        bool isTree = bentity.Entity.Tree != null;
        // 互联计算的筛选条件可能带发散关系（负向的一对多关系路径），查询结果会出现重复主键：
        // 树形数据用 EdataForest 构建层级时会因重复键抛异常，普通下拉也会出现重复选项。
        // 因此存在发散关系时按 DISTINCT 查询；无发散关系时不影响原查询。
        ICriteria criteria = RunningContext.Actuator<IDao>()
            .CreateCriteria(expressionResource, false)
            .DistinctIfRadiant(true)
            .SetFirstResult(isTree ? 0 : offset)
            .SetMaxResults(isTree ? Edata.MAX_RECORD_COUNT : IdTokenPaging.PageProbe);

        // 保证翻页顺序稳定：先按标志、再按主键（精确匹配项在标志排序下自然居首）
        if (bentity.Entity.HasTokenField)
        {
            criteria.AddOrder(Order.Asc(bentity.Entity.TokenFieldName));
        }
        if (bentity.Entity.HasIdField)
        {
            criteria.AddOrder(Order.Asc(bentity.Entity.IdFieldName));
        }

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
        AddKeywordCondition(criteria, bentity, fieldName => VariableExpression.Eq(fieldName, keyword));
    }

    /// <summary>
    /// 处理以关键词开头条件
    /// </summary>
    /// <param name="criteria"></param>
    /// <param name="bentity"></param>
    /// <param name="keyword"></param>
    private void ProcessStartWithKeywordCondition(ICriteria criteria, Bentity bentity, string keyword)
    {
        AddKeywordCondition(criteria, bentity, fieldName => new LikeExpression(fieldName, LikeMatchMode.Start, keyword));
    }

    /// <summary>
    /// 处理关键词包含条件
    /// </summary>
    /// <param name="criteria"></param>
    /// <param name="bentity"></param>
    /// <param name="keyword"></param>
    private void ProcessAnyKeywordCondition(ICriteria criteria, Bentity bentity, string keyword)
    {
        AddKeywordCondition(criteria, bentity, fieldName => new LikeExpression(fieldName, LikeMatchMode.Any, keyword));
    }

    /// <summary>
    /// 按“标志字段 OR 补充标志字段”组合关键字条件，保证引用单表下拉/查询的关键字检索口径一致
    /// </summary>
    /// <param name="criteria"></param>
    /// <param name="bentity"></param>
    /// <param name="conditionCreator">按字段名创建单个字段的匹配条件</param>
    private void AddKeywordCondition(ICriteria criteria, Bentity bentity, Func<string, Expression> conditionCreator)
    {
        List<Expression> conditions = new List<Expression>(1 + (bentity.Entity.ExtraTokenFields == null ? 0 : bentity.Entity.ExtraTokenFields.Length));
        if (bentity.Entity.HasTokenField)
        {
            conditions.Add(conditionCreator(bentity.Entity.TokenFieldName));
        }
        if (bentity.Entity.HasExtraTokenFields)
        {
            foreach (EntityField field in bentity.Entity.ExtraTokenFields)
            {
                conditions.Add(conditionCreator(field.Name));
            }
        }

        Expression condition = Expression.Or(conditions);
        if (condition != null)
        {
            criteria.Add(condition);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="bentity"></param>
    /// <param name="criteria"></param>
    /// <param name="offset"></param>
    /// <param name="itemTemplate">选项模版（已解压）</param>
    /// <returns></returns>
    public IdTokenArray GetIdTokenArray(Bentity bentity, ICriteria criteria, int offset, string itemTemplate)
    {
        List<IdToken> list;
        bool hasNext;

        if (bentity.Entity.Tree != null)
        {
            // 树形数据不分页：忽略偏移，保证父子层级完整
            offset = 0;
            list = IdToken.ToIdTokens(RunningContext, new EdataForest(bentity.Entity, criteria.List()));
            hasNext = false;
        }
        else
        {
            List<Edata> datas = criteria.List();

            // 选项模版：按目标行数据估值，结果作为选项的 HTML 内容
            DynamicText itemTemplateText = null;
            ExpressionContext itemTemplateContext = null;
            if (!string.IsNullOrEmpty(itemTemplate) && datas.Count > 0)
            {
                try
                {
                    itemTemplateText = new DynamicText(itemTemplate);
                    itemTemplateContext = ExpressionContext.Create(RunningContext, bentity.GetDynamicExpressionResource(RunningContext));
                }
                catch (Exception ex)
                {
                    // 模版本身无法解析时不影响查询，回退为纯标志显示
                    Logger.Error("GetIdTokens item template is invalid.", ex);
                }
            }

            list = new List<IdToken>(datas.Count);
            foreach (Edata data in datas)
            {
                IdToken idToken = new IdToken(data.Id, data.GetToken(Kernel));
                if (itemTemplateText != null)
                {
                    idToken.TokenHtml = EvaluateItemTemplate(itemTemplateText, itemTemplateContext, bentity, data);
                }
                list.Add(idToken);
            }

            // 查询时多取了一条用于判断是否有下一页
            hasNext = list.Count > IdTokenPaging.PageSize;
        }

        // 返回前截断为页大小（树形结果由根节点展开，保持完整层级，不再二次截断）
        if (bentity.Entity.Tree == null && list.Count > IdTokenPaging.PageSize)
        {
            list.RemoveRange(IdTokenPaging.PageSize, list.Count - IdTokenPaging.PageSize);
        }

        IdTokenArray array = new IdTokenArray();
        array.Total = array.Count = list.Count;
        array.Items = list.ToArray();
        array.Offset = offset;
        array.PreviousOffset = Math.Max(0, offset - IdTokenPaging.PageSize);
        array.HasNext = hasNext;
        array.NextOffset = offset + list.Count;

        return array;
    }

    /// <summary>
    /// 按选项模版估值目标行数据，返回选项的HTML内容
    /// </summary>
    /// <param name="itemTemplate">选项模版</param>
    /// <param name="expressionContext">表达式上下文</param>
    /// <param name="bentity">目标表</param>
    /// <param name="data">目标行数据</param>
    /// <returns>估值结果，失败时返回空以回退为纯标志显示</returns>
    private string EvaluateItemTemplate(DynamicText itemTemplate, ExpressionContext expressionContext, Bentity bentity, Edata data)
    {
        try
        {
            expressionContext.VariableSources.Set(string.Empty, data);
            expressionContext.VariableSources.Set(bentity.SourcePrefix, data);
            return itemTemplate.Evaluate(RunningContext, expressionContext);
        }
        catch (Exception ex)
        {
            // 单行估值失败不影响其它选项，回退为纯标志显示
            Logger.Error($"GetIdTokens item template evaluate failed: {data.Id}.", ex);
            return null;
        }
    }
}
