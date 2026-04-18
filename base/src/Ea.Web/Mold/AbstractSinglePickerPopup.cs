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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data.Operational;
using Ea.Data.Expressive.Normal;
using Ea.Data.Interactive;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(SinglePickerOptions.PARAM_PICKER, typeof(string), true)]
    [QueryString(SinglePickerOptions.PARAM_ARG, typeof(string), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_DATA_ID, typeof(Comb), false)]
    [QueryString(SinglePickerOptions.PARAM_QUERY_ITEM, typeof(Comb), false)]
    public abstract class AbstractSinglePickerPopup<T> : AbstractDesignablePageControl<T> where T: ResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract Bentity GetQueryBentity();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryExpressionResource"></param>
        /// <param name="condition"></param>
        protected abstract bool TryGetExpressionResourceAndCondition(out ExpressionResource queryExpressionResource, out Expression condition);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hostBfield"></param>
        /// <param name="intercomputation"></param>
        /// <param name="queryExpressionResource"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        protected bool TryGetExpressionResourceAndCondition(AbstractSiciteBfield hostBfield, out SiciteBfieldIntercomputation intercomputation, out ExpressionResource queryExpressionResource, out Expression condition)
        {
            condition = null;
            if (SiciteBfieldIntercomputation.TryGet(RunningContext, hostBfield, out intercomputation))
            {
                foreach (BfieldIntercomputationItem intercomputationItem in intercomputation.Items)
                {
                    condition = Expression.And(condition, intercomputationItem.FilterCondition);
                }
                queryExpressionResource = intercomputation.SourceExpressionResource;
            }
            else
            {
                queryExpressionResource = new ExpressionResource(hostBfield.TargetBentity.GetDynamicExpressionResource(RunningContext));
                queryExpressionResource.Queriables.Set(hostBfield.TargetBentity.SourcePrefix);
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        protected virtual void OnCriteriaCreated(ICriteria criteria)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            EnsureChildControls();

            Bentity queryBentity = GetQueryBentity();
            bool isTree = queryBentity.Entity.Tree != null;

            // 查询条件
            QueryConditions queryConditions = new QueryConditions(queryBentity.EntityName);
            current.Set(queryConditions);

            // 分页参数
            current.Set(new PagingInfo(20).ToWritable());
            ProdromalCollect(current);

            ExpressionResource queryExpressionResource;
            Expression condition;
            if (!TryGetExpressionResourceAndCondition(out queryExpressionResource, out condition))
            {
                condition = null;
                queryExpressionResource = new ExpressionResource(queryBentity.ExpressionResource);
                queryExpressionResource.Queriables.Set(queryBentity.SourcePrefix);
            }

            current.Set(queryExpressionResource);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(queryExpressionResource, false)
                .Add(condition, true);
            if (isTree)
            {
                criteria.AddOrder(Order.Asc(queryBentity.Entity.Tree.TreecodeFieldName));
            }

            queryConditions = current.Get<QueryConditions>();
            criteria.Add(queryConditions.BuildCondition(), true);

            // 处理查询项上的目标表筛选条件
            if (QueryString.TryGet<Comb>(SinglePickerOptions.PARAM_QUERY_ITEM, out Comb queryItemId) && !queryItemId.IsEmpty)
            {
                QueryItem queryItem = Service<IBentityQueryService>().GetItem(queryItemId);
                if (queryItem is QueryItemBfield queryItemBfield)
                {
                    criteria.Add(queryItemBfield.TargetFilterCondition, true);
                }
            }

            // 处理直接的传递的目标表筛选条件
            if (QueryString.TryGet<ExpressionCompressed>(SinglePickerOptions.PARAM_TARGET_CONDITION, out ExpressionCompressed targetCondition))
            {
                criteria.Add(targetCondition.Value, true);
            }

            OnCriteriaCreated(criteria);

            PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;
            current.SetMulti(Inquiry.List(criteria, ref pagingInfo));
            current.Set(pagingInfo.ToWritable());

            SinglePickerOptions singleSelectOptions = new SinglePickerOptions(QueryString.Get<string>(SinglePickerOptions.PARAM_PICKER), QueryString.Get<string>(SinglePickerOptions.PARAM_ARG, null), this);
            current.Set(singleSelectOptions);
            //current.Set(new RadioListOptions(singleSelectOptions.RadioName, WebUtil.SELECT_NONSELECT_OPTION_VALUE));
            current.Set(new BatchChoice(singleSelectOptions.RadioName, null, null, false));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            bool isTree = GetQueryBentity().Entity.Tree != null;
            object[] specs = GetQueryBentity().ToSpecs();
            current.Add<SinglePickerOptions>()
                //.Add<RadioListOptions>()
                .Add<BentityRuntimeAccess>()
                .Add<BatchChoice>()
                .Add<QueryConditions>(specs)
                .Add<WritablePagingInfo>()
                .AddMulti<Edata>(specs)
                .Add<ExpressionResource>();
            if (!isTree)
            {
                current.Add<QueryOrders>(specs);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Bentity bentity = DataResource.MultiItems.Get<Edata>(String.Empty).GetSpec<Bentity>();
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.SingleSelect0, bentity.DisplayName.Get(RunningContext));

            SinglePickerOptions singleSelectOptions = DataContext.Get<SinglePickerOptions>();

            JsonArray valuesJson = new JsonArray();
            JsonArray tokensJson = new JsonArray();
            int dataCount = DataContext.CountMulti();
            for(int i = 0; i < dataCount; i++)
            {
                Edata data = DataContext.Get<Edata>(i);
                valuesJson.Add(data.Id);
                tokensJson.Add(data.GetToken(Kernel));
            }
            // 空值用于清空
            valuesJson.Add(Comb.Empty);
            tokensJson.Add(string.Empty);

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window.").Append(singleSelectOptions.ClientSelector).Append(" = new Ea.Data.SiciteSelector(")
                .String(singleSelectOptions.Picker)
                .CommaString(singleSelectOptions.Arg)
                .CommaString(singleSelectOptions.RadioName)
                .Comma(valuesJson)
                .Comma(tokensJson)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }
    }
}
