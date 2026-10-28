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
using Ea.Data.Interactive;
using Ea.Expressive;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 引用字段的通用弹出选取（基于特定的查询目标表单）
    /// </summary>
    [Presence]
    [MultipleResponder(ProcessorType = typeof(BentitySinglePickerPopupResponderProcessor))]
    [XmlSerializable]
    [QueryString(SinglePickerOptions.PARAM_HOST_ENTITY, typeof(int), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_BFIELD, typeof(string), false)]
    [ResponderExtension(typeof(BentitySinglePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("ddd67103-fb4c-4b76-b2be-122d931105b0")] //0371d6dd4cfb764bb2be122d931105b0
    public sealed class BentitySinglePickerPopup : AbstractSinglePickerPopup<BentitySinglePickerPopupResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string LOCATIONS_CACHE_KEY = "Locations";

        AbstractSiciteBfield hostBfield;
        SiciteBfieldIntercomputation intercomputation;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Bentity GetQueryBentity()
        {
            return GetResponderExtension().Bentity;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryExpressionResource"></param>
        /// <param name="condition"></param>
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
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(GetResponderExtension().BentityOperation.GetRuntimeReadAccess(RunningContext));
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
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(BentitySinglePickerPopup));
            IDictionary<string, List<Responder>> locations = mold.GetItems<IDictionary<string, List<Responder>>>(runningContext, LOCATIONS_CACHE_KEY);
            List<Responder> list;
            if (locations.TryGetValue(targetEntityName, out list))
            {
                return list.Count > 0;
            }
            return false;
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
            // 根据表单获取
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(BentitySinglePickerPopup));
            IDictionary<string, List<Responder>> locations = mold.GetItems<IDictionary<string, List<Responder>>>(runningContext, LOCATIONS_CACHE_KEY);
            List<Responder> list;
            if (locations.TryGetValue(targetEntityName, out list))
            {
                responder = CUtil.First(list, false);
                return responder != null;
            }

            responder = null;
            return false;
        }
    }
}
