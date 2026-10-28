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
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(DecimalBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Numeric))]
    [XmlSerializable]
    [GuidAttribute("1cf46c03-2035-47f3-b9ed-fc809ae212b1")] //036cf41c3520f347b9edfc809ae212b1
    public sealed class DecimalBfieldInput : AbstractDecimalBfieldInput<DecimalBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".DecimalBfieldInput();"));
        }
    }
}
