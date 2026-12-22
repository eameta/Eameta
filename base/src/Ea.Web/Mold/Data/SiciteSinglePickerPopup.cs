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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using Ea.Data.Interactive;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 单数据通用弹出单选（不可自定义）
    /// </summary>
    [Presence]
    [ResponderExtension(typeof(SiciteSinglePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [XmlSerializable]
    [QueryString(SinglePickerOptions.PARAM_TARGET_ENTITY, typeof(int), true)]
    [QueryString(SinglePickerOptions.PARAM_HOST_ENTITY, typeof(int), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_BFIELD, typeof(string), false)]
    [GuidAttribute("7a737703-838c-4d47-b891-3201ce26864d")] //0377737a8c83474db8913201ce26864d
    public sealed class SiciteSinglePickerPopup : AbstractSinglePickerPopup<SiciteSinglePickerPopupResponderExtension>
    {
        AbstractSiciteBfield hostBfield;
        SiciteBfieldIntercomputation intercomputation;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Bentity GetQueryBentity()
        {
            if (IsDesigningControl)
            {
                // 设计时没有QueryString，故而用登录账号表作为设计替代用
                return BentitySpec.Get<LoginableBentitySpec>(RunningContext).Bentity;
            }
            return GetBentity(QueryString.Get<int>(SinglePickerOptions.PARAM_TARGET_ENTITY));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            QueryOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(RunningContext, GetQueryBentity().EntityName);
            if (operation != null)
            {
                current.Set(operation.GetRuntimeReadAccess(RunningContext));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryExpressionResource"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        protected override bool TryGetExpressionResourceAndCondition(out ExpressionResource queryExpressionResource, out Expression condition)
        {
            condition = null;

            int entitySn;
            string bfieldName;

            if (!QueryString.TryGet(SinglePickerOptions.PARAM_HOST_ENTITY, out entitySn)
                || !QueryString.TryGet(SinglePickerOptions.PARAM_HOST_BFIELD, out bfieldName))
            {
                queryExpressionResource = null;
                return false;
            }

            hostBfield = GetBentity(entitySn).Fields.Get<AbstractSiciteBfield>(bfieldName);
            return TryGetExpressionResourceAndCondition(hostBfield, out intercomputation, out queryExpressionResource, out condition);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        protected override void OnCriteriaCreated(ICriteria criteria)
        {
            base.OnCriteriaCreated(criteria);

            Comb hostId;
            if (intercomputation != null && QueryString.TryGet<Comb>(SinglePickerOptions.PARAM_HOST_DATA_ID, out hostId))
            {
                Edata hostData = new DataIslandInquiry(RunningContext).Get(RunningContext, new DataKey(hostBfield.Parent.Entity.Sn, hostId));
                criteria.ExpressionContext.VariableSources.Set(intercomputation.HostSourcePrefix, hostData);
            }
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
            QueryOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, targetEntityName);
            if (operation != null && operation.Bentity.Entity.HasIdField)
            {
                responder = Responder.Get<SiciteSinglePickerPopup>(runningContext);
                return true;
            }

            responder = null;
            return false;
        }
    }
}
