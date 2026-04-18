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

using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Data.Interactive;
using Ea.Web.Responsive;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder(ProcessorType = typeof(MultiSiciteBfieldMultiplePickerPopupResponderProcessor))]
    [XmlSerializable]
    [ResponderExtension(typeof(MultiSiciteBfieldMultiplePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("cef59303-f504-48bb-b50e-998d47f3dc0c")] //0393f5ce04f5bb48b50e998d47f3dc0c
    public sealed class MultiSiciteBfieldMultiplePickerPopup : AbstractMultiplePickerPopup<MultiSiciteBfieldMultiplePickerPopupResponderExtension>
    {
        internal const string LOCATIONS_CACHE_KEY = "Locations";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private Bentity GetQueryBentity()
        {
            return ((MultiSiciteBfieldMultiplePickerPopupResponderExtension)ResponderExtension).Bfield.SiciteBfield.TargetBentity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryExpressionResource"></param>
        /// <param name="condition"></param>
        //protected bool TryGetExpressionResourceAndCondition(out ExpressionResource queryExpressionResource, out Expression condition);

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
        private void OnCriteriaCreated(ICriteria criteria)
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

            if (!isTree)
            {
                // 查询条件
                QueryConditions queryConditions = new QueryConditions(queryBentity.EntityName);
                current.Set(queryConditions);

                current.Set(new PagingInfo(20).ToWritable());
                ProdromalCollect(current);
            }

            ExpressionResource queryExpressionResource;
            Expression condition;
            //if (!TryGetExpressionResourceAndCondition(out queryExpressionResource, out condition))
            //{
                condition = null;
                queryExpressionResource = new ExpressionResource(queryBentity.ExpressionResource);
                queryExpressionResource.Queriables.Set(queryBentity.SourcePrefix);
            //}

            current.Set(queryExpressionResource);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(queryExpressionResource, false)
                .Add(condition, true);
            if (isTree)
            {
                criteria.AddOrder(Order.Asc(queryBentity.Entity.Tree.TreecodeFieldName));
            }
            else
            {
                QueryConditions queryConditions = current.Get<QueryConditions>();
                criteria.Add(queryConditions.BuildCondition(), true);
            }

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

            current.Set(BentityRuntimeAccess.CreateAll(RunningContext, queryBentity));

            if (isTree)
            {
                current.SetMulti(Inquiry.List(criteria, null));
            }
            else
            {
                PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;
                current.SetMulti(Inquiry.List(criteria, ref pagingInfo));
                current.Set(pagingInfo.ToWritable());
            }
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
            current.Add<BentityRuntimeAccess>()
                .AddMulti<Edata>(specs)
                .Add<ExpressionResource>();
            if (!isTree)
            {
                current.Add<QueryConditions>(specs)
                    .Add<QueryOrders>(specs)
                    .Add<WritablePagingInfo>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MultiplePickerOptions pickerOptions = DataContext.Get<MultiplePickerOptions>();
            MultiSiciteBfieldMultiplePickerPopupResponderExtension msbmppre = (MultiSiciteBfieldMultiplePickerPopupResponderExtension)ResponderExtension;

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window.").Append(pickerOptions.ClientSelector).Append(" = new Ea.Data.MultiSiciteBfieldSelector(")
                .String(pickerOptions.Picker)
                .CommaString(pickerOptions.Arg)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, MultiSiciteBfield bfield)
        {
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(MultiSiciteBfieldMultiplePickerPopup));
            IDictionary<string, IDictionary<string, List<Responder>>> locations = mold.GetItems<IDictionary<string, IDictionary<string, List<Responder>>>>(runningContext, LOCATIONS_CACHE_KEY);
            List<Responder> list;
            if (CUtil.TryGet<string, string, List<Responder>>(locations, bfield.Parent.EntityName, bfield.Name, out list))
            {
                return list.Count > 0;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, MultiSiciteBfield bfield, out Responder responder)
        {
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(MultiSiciteBfieldMultiplePickerPopup));
            IDictionary<string, IDictionary<string, List<Responder>>> locations = mold.GetItems<IDictionary<string, IDictionary<string, List<Responder>>>>(runningContext, LOCATIONS_CACHE_KEY);
            List<Responder> list;
            if (CUtil.TryGet<string, string, List<Responder>>(locations, bfield.Parent.EntityName, bfield.Name, out list))
            {
                responder = CUtil.First(list, false);
                return responder != null;
            }

            responder = null;
            return false;
        }
    }
}
