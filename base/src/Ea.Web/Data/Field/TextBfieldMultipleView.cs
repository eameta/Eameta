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
using Ea.Net;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractTextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("921e8303-a3b4-4ec8-940d-7ce1192d7855")] //03831e92b4a3c84e940d7ce1192d7855
    public sealed class TextBfieldMultipleView : AbstractBfieldControl<AbstractTextBfield>, IBfieldControl, IEdataControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            Edata data = DataContext.Get<Edata>(DataName);

            writer.AddAttribute(HtmlAttribute.Class, "pre-textbfield");
            writer.RenderBeginTag(HtmlTag.Pre);

            string text = data.GetString(Bfield.EntityFieldName);
            if (!string.IsNullOrEmpty(text))
            {
                HttpUtil.HtmlEncode(text, writer);
            }

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode("Display ", writer);
            writer.RenderBeginTag(HtmlTag.Strong);
            HttpUtil.HtmlEncode("Text", writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            //
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlFilter : IDataControlFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="creationOptions"></param>
            /// <returns></returns>
            public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
            {
                if (creationOptions.Bfield is LongTextBfield longBfield)
                {
                    return longBfield.IsMultiple && longBfield.Formatting == Text.TextFormatting.Plain;
                }
                else if (creationOptions.Bfield is AbstractTextBfield bfield)
                {
                    return bfield.IsMultiple;
                }
                return false;
            }
        }
    }
}
