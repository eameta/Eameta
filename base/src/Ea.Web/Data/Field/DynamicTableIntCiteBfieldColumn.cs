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
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Json;
using Ea.Web.Configuration;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using Microsoft.Extensions.Options;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1f428603-c0fe-4a1d-a3dc-25417601a1c8")] //0386421ffec01d4aa3dc25417601a1c8
    [SpecialParent(typeof (DynamicTable), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [DataControlDescription(DataControlTargets.Edit | DataControlTargets.View, typeof (IntCiteBfield))]
    public class DynamicTableIntCiteBfieldColumn : DynamicTableBfieldColumn<IntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableIntCiteBfieldColumn";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnOptions"></param>
        /// <param name="bentityRuntimeAccess"></param>
        protected override void BuildColumnOptions(JsonObject columnOptions, BentityRuntimeAccess bentityRuntimeAccess)
        {
            base.BuildColumnOptions(columnOptions, bentityRuntimeAccess);

            columnOptions.AddValue("targetEntitySn", Bfield.EntityIntCite.TargetEntity.Sn)
                .AddValue("hostEntitySn", Bfield.Parent.Entity.Sn)
                .AddValue("hostBfield", Bfield.Name);

            if (IntCiteBfieldIntercomputation.TryGet(RunningContext, Bfield, out IntCiteBfieldIntercomputation intercomputation))
            {
                IList<string> dependentFieldNames = intercomputation.DependentFields.EnsureRoot().Bits.GetFieldNames();
                // 除本字段之外，还有依赖字段时，需要动态获取选项
                if (dependentFieldNames.Count > 1)
                {
                    columnOptions.AddValue("getSources", UrlBuilder.Create<IntCiteBfieldSelect.GetIntIdTokens>(Kernel)
                        .Add(IntCiteBfieldSelect.GetIntIdTokens.PARAM_BFILED, Bfield.Name)
                        .Add(WebConfiguration.GetCurrent(Kernel).DataIslandParamName, RunningContext.GetDataIsland().Id)
                        .ToAbsoluteUrl(RunningContext, Request));

                    JsonArray depentdentFields = new JsonArray().AddRange<string>(CUtil.Without(dependentFieldNames, Bfield.EntityIntCite.LocalIdFieldName));
                    if (depentdentFields.Count > 0)
                    {
                        columnOptions.Add("sourceDependentFields", depentdentFields);
                    }
                }
            }

            Bentity targetBentity = GetBentity(Bfield.EntityIntCite.TargetEntityName);
            JsonArray initials = new JsonArray();
            if (bentityRuntimeAccess.EnsureGet(BfieldName).IsWritableOrDynamic())
            {
                if (intercomputation == null || intercomputation.DependentFields.EnsureRoot().Bits.GetFieldIndexs().Count <= 1)
                {
                    // 无交互计算或无约束条件
                    foreach (Edata target in Bfield.GetAll(RunningContext))
                    {
                        int value = target.GetInt32(Entity.DEFAULT_FIELD_INT_ID);
                        string token = targetBentity.Entity.HasTokenField ? target.GetString(targetBentity.Entity.TokenFieldName) : Plain.Serialize(value);
                        initials.Add(new JsonObject().AddValue("text", token).AddValue("value", value));
                    }
                }
            }

            columnOptions.Add("initials", initials);
        }
    }
}