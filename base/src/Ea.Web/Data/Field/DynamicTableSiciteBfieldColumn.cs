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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Json;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f6d67403-3d68-4306-991b-2f787b997a27")] //0374d6f6683d0643991b2f787b997a27
    [SpecialParent(typeof (DynamicTable), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [DataControlDescription(DataControlTargets.Edit | DataControlTargets.View, typeof (AbstractSiciteBfield))]
    public class DynamicTableSiciteBfieldColumn : DynamicTableBfieldColumn<AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableSiciteBfieldColumn";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnOptions"></param>
        /// <param name="bentityRuntimeAccess"></param>
        protected override void BuildColumnOptions(JsonDictionary columnOptions, BentityRuntimeAccess bentityRuntimeAccess)
        {
            base.BuildColumnOptions(columnOptions, bentityRuntimeAccess);

            columnOptions.Add("targetEntitySn", Bfield.EntitySicite.TargetEntity.Sn)
                .Add("hostEntitySn", Bfield.Parent.Entity.Sn)
                .Add("hostBfield", Bfield.Name);

            string popupUrl = String.Empty;
            Responder popupResponder;
            if (SinglePickerOptions.TryGetResponder(RunningContext, Bfield, out popupResponder))
            {
                popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
            }
            columnOptions.Add("popupUrl", popupUrl);
        }
    }
}