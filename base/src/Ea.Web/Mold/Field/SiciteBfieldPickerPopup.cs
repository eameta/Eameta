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
using Ea.Data.Operational;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using Ea.Data.Interactive;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder(ProcessorType = typeof(SiciteBfieldPickerPopupResponderProcessor))]
    [XmlSerializable]
    [ResponderExtension(typeof(SiciteBfieldPickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("a0d77403-7531-41ca-9a70-2a7774c1a8f1")] //0374d7a03175ca419a702a7774c1a8f1
    public sealed class SiciteBfieldPickerPopup : AbstractSinglePickerPopup<SiciteBfieldPickerPopupResponderExtension>
    {
        internal const string LOCATIONS_CACHE_KEY = "Locations";

        /// <summary>
        /// 新增页触发自动选中的查询参数名
        /// </summary>
        public const string PARAM_AUTO_SELECT = "asel";

        /// <summary>
        /// 新增数据保存后回传选中的全局函数名
        /// </summary>
        internal const string AUTO_SELECT_CALLBACK = "eaPickerAutoSelect";

        SiciteBfieldIntercomputation intercomputation;

        /// <summary>
        /// 注册新增数据保存后的自动选中回调
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SinglePickerOptions pickerOptions = DataContext.Get<SinglePickerOptions>();
            string arg = string.IsNullOrEmpty(pickerOptions.Arg) ? string.Empty : pickerOptions.Arg;
            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window[").String(AUTO_SELECT_CALLBACK).Append("] = function (value, token) {")
                .Append("var opener = Ea.getOpener();")
                .Append("var picker = opener && opener[").String(pickerOptions.Picker).Append("];")
                .Append("if (picker) { picker.set(value, token, ").String(arg).Append("); }")
                .Append("Ea.closeModal();")
                .Append("};");
            Script.RegisterAfterJs(jsBuilder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Bentity GetQueryBentity()
        {
            return GetResponderExtension().Bfield.TargetBentity;
        }

        /// <summary>
        /// 填充目标表的字段权限（表格中的引用字段控件等依赖 BentityRuntimeAccess）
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

            // 新增数据保存后自动选中的回传函数
            current.Get<SinglePickerOptions>().AutoSelectCallback = AUTO_SELECT_CALLBACK;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryExpressionResource"></param>
        /// <param name="condition"></param>
        /// <returns></returns>
        protected override bool TryGetExpressionResourceAndCondition(out ExpressionResource queryExpressionResource, out Expression condition)
        {
            SiciteBfieldPickerPopupResponderExtension responderExtension = GetResponderExtension();
            return TryGetExpressionResourceAndCondition(responderExtension.Bfield, out intercomputation, out queryExpressionResource, out condition);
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
                Edata hostData = new DataIslandInquiry(RunningContext).Get(RunningContext, new DataKey(GetResponderExtension().Bfield.Parent.Entity.Sn, hostId));
                criteria.ExpressionContext.VariableSources.Set(intercomputation.HostSourcePrefix, hostData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, AbstractSiciteBfield bfield)
        {
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(SiciteBfieldPickerPopup));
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
        public static bool TryGetResponder(IRunningContext runningContext, AbstractSiciteBfield bfield, out Responder responder)
        {
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(SiciteBfieldPickerPopup));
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
