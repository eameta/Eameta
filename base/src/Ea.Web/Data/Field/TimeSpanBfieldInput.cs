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
    [DataControlDescription(DataControlTargets.Edit, typeof(TimeSpanBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.DateTime))]
    [XmlSerializable]
    [GuidAttribute("82f79403-b72c-4bf7-8653-de9362fdfb4a")] //0394f7822cb7f74b8653de9362fdfb4a
    public sealed class TimeSpanBfieldInput : AbstractBfieldInput<int, TimeSpanBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public TimeSpanBfieldInput(): base(HtmlInputType.Number)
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(int value)
        {
            return Kernel.Plain.Serialize(value);
        }
    }
}
