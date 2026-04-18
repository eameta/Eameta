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
using Ea.Data.AutoNumerical;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AutoNumberBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field)]
    [XmlSerializable]
    [GuidAttribute("e3d06f03-cf8c-4732-911f-dd635be389e4")] //036fd0e38ccf3247911fdd635be389e4
    public sealed class AutoNumberBfieldInput : AbstractBfieldInput<string, AutoNumberBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public AutoNumberBfieldInput() : base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PlaceHolder = Service<IAutoNumberService>().Get(EntityName, BfieldName).GetDesigningPrompt(RunningContext);
            DataToggleType = UI.DataToggle.Tooltip;
            AddAttribute(HtmlAttribute.Title, "保存时自动分配");
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".TextBfieldInput();"));
        }
    }
}
