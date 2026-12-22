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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(MetaTextEnumBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Other))]
    [XmlSerializable]
    [GuidAttribute("0232879b-c971-4865-a379-0a4426a88a24")] //9b87320271c96548a3790a4426a88a24
    public sealed class MetaTextEnumBfieldSelect : AbstractBfieldSelect<string, MetaTextEnumBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();
            SortEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".MetaTextEnumBfieldSelect();"));
            BindSelect();
        }

        /// <summary>
        /// 下拉选择控件数据绑定
        /// </summary>
        private void BindSelect()
        {
            Edata data = GetEdata(DataContext);
            HashSet<string> optionValues = new HashSet<string>();
            foreach (MetaTextEnumItem item in Bfield.GetItems(RunningContext))
            {
                // 只保留满足验证条件的枚举项
                if (!Bfield.IsValidatedValue(RunningContext, data, item.Key))
                {
                    continue;
                }
                AddOption(item.DisplayName.Get(RunningContext), item.Key);
                optionValues.Add(item.Key);
            }

            InitialValue = data.GetString(Bfield.EntityFieldName);

            if (Bfield.IsEmptiable)
            {
                // 字段允许空值时，如果当前选项中无空值，则增加空值选项
                if (!optionValues.Contains(String.Empty))
                {
                    AddOption(GetString(UsualText.EmptyBrackets), String.Empty);
                }
            }
            else if (!optionValues.Contains(InitialValue))
            {
                // 当前值不在项集中（含空值）时增加未选择选项，
                // 否则浏览器会默认选中第一项，并在回发时把该值静默写回字段
                NonselectOptionEnable = true;
                NonselectValueHandler = () => String.Empty;
                NonselectOptionText = GetString(UsualText.PleaseSelectAngleBrackets);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValue(Edata data, string value)
        {
            data[Bfield.EntityFieldName] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        protected override void SetNonselectValue(Edata data)
        {
            if (Bfield.IsEmptiable)
            {
                Bfield.Empty(data);
            }
        }
    }
}
