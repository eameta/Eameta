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
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [HtmlTag(HtmlTag.Input)]
    [XmlSerializable]
    [ControlTag(ControlTag.Nav)]
    [GuidAttribute("77399803-45b8-4876-a941-c08a89998bb5")] //03983977b8457648a941c08a89998bb5
    public sealed class FieldsetListClientFilterInput : AbstractHtmlInputValue<string>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            
            if (PlaceHolder == null)
            {
                PlaceHolder = "本页筛选";
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".fieldsetListFilter();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static FieldsetListClientFilterInput CreateInline()
        {
            return new FieldsetListClientFilterInput()
                .AddCss(DisplayCssName.DInlineBlock, SizingCssName.WAuto)
                .As<FieldsetListClientFilterInput>();
        }
    }
}
