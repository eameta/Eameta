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
using Ea.Authentication;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Data.Interactive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 多选引用单表数据通用弹出多选（不可自定义）
    /// </summary>
    [Presence]
    [ResponderExtension(typeof(SiciteMultiplePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [XmlSerializable]
    [QueryString(MultiplePickerOptions.PARAM_TARGET_ENTITY, typeof(int), false)]
    [QueryString(MultiplePickerOptions.PARAM_HOST_ENTITY, typeof(int), false)]
    [QueryString(MultiplePickerOptions.PARAM_HOST_BFIELD, typeof(string), false)]
    [GuidAttribute("2701f007-06e6-47f8-8a63-20f7ac089402")] //07f00127e606f8478a6320f7ac089402
    public sealed class SiciteMultiplePickerPopup : AbstractMultiplePickerPopup<SiciteMultiplePickerPopupResponderExtension>
    {
        /// <summary>
        /// 获取查询目标表（优先由宿主字段推导，其次取直接指定的目标表）
        /// </summary>
        /// <returns></returns>
        internal Bentity GetQueryBentity()
        {
            if (IsDesigningControl)
            {
                // 设计时没有QueryString，故而用登录账号表作为设计替代用
                return BentitySpec.Get<LoginableBentitySpec>(RunningContext).Bentity;
            }

            // 由宿主字段推导目标表（字段控件只传 host_entity/host_bfield）
            if (QueryString.TryGet(MultiplePickerOptions.PARAM_HOST_ENTITY, out int hostEntitySn)
                && QueryString.TryGet(MultiplePickerOptions.PARAM_HOST_BFIELD, out string hostBfieldName)
                && Service<IBentityService>().Get(hostEntitySn).Fields.Get(hostBfieldName) is MultiSiciteBfield hostBfield
                && hostBfield.SiciteBfield != null)
            {
                return hostBfield.SiciteBfield.TargetBentity;
            }

            // 直接指定的目标表
            return Service<IBentityService>().Get(QueryString.Get<int>(MultiplePickerOptions.PARAM_TARGET_ENTITY));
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

            // 查询条件（查询面板按此生成查询项，树表同样需要）
            QueryConditions queryConditions = new QueryConditions(queryBentity.EntityName);
            current.Set(queryConditions);

            if (!isTree)
            {
                current.Set(new PagingInfo(20).ToWritable());
                ProdromalCollect(current);
            }

            ExpressionResource queryExpressionResource = new ExpressionResource(queryBentity.ExpressionResource);
            queryExpressionResource.Queriables.Set(queryBentity.SourcePrefix);
            current.Set(queryExpressionResource);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(queryExpressionResource, false);
            if (isTree)
            {
                criteria.AddOrder(Order.Asc(queryBentity.Entity.Tree.TreecodeFieldName));
            }
            else
            {
                criteria.Add(queryConditions.BuildCondition(), true);
            }

            // 处理查询项上的目标表筛选条件
            if (QueryString.TryGet<Comb>(MultiplePickerOptions.PARAM_QUERY_ITEM, out Comb queryItemId) && !queryItemId.IsEmpty)
            {
                QueryItem queryItem = Service<IBentityQueryService>().GetItem(queryItemId);
                if (queryItem is QueryItemBfield queryItemBfield)
                {
                    criteria.Add(queryItemBfield.TargetFilterCondition, true);
                }
            }

            // 处理直接的传递的目标表筛选条件
            if (QueryString.TryGet<ExpressionCompressed>(MultiplePickerOptions.PARAM_TARGET_CONDITION, out ExpressionCompressed targetCondition))
            {
                criteria.Add(targetCondition.Value, true);
            }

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
            Bentity queryBentity = GetQueryBentity();
            bool isTree = queryBentity.Entity.Tree != null;
            object[] specs = queryBentity.ToSpecs();
            current.Add<BentityRuntimeAccess>()
                .AddMulti<Edata>(specs)
                .Add<ExpressionResource>()
                .Add<QueryConditions>(specs);
            if (!isTree)
            {
                current.Add<QueryOrders>(specs)
                    .Add<WritablePagingInfo>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Bentity queryBentity = DataResource.MultiItems.Get<Edata>(String.Empty).GetSpec<Bentity>();
            PageTitle = Formatter.String(Kernel, UsualTextTemplate.MultipleSelect0, queryBentity.DisplayName.Get(RunningContext));

            MultiplePickerOptions pickerOptions = DataContext.Get<MultiplePickerOptions>();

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
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, string targetEntityName)
        {
            QueryOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, targetEntityName);
            return operation != null && operation.Bentity.Entity.HasIdField;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetEntityName"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, string targetEntityName, out Responder responder)
        {
            if (HasResponder(runningContext, targetEntityName))
            {
                responder = Responder.Get<SiciteMultiplePickerPopup>(runningContext);
                return true;
            }

            responder = null;
            return false;
        }
    }
}
