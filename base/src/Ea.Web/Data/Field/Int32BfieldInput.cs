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
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractInt32Bfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Numeric))]
    [XmlSerializable]
    [GuidAttribute("f8d67403-12cc-446e-960d-57c43a4533b9")] //0374d6f8cc126e44960d57c43a4533b9
    public sealed class Int32BfieldInput : AbstractBfieldInput<int, AbstractInt32Bfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public Int32BfieldInput(): base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".Int32BfieldInput();"));
        }
    }
}
