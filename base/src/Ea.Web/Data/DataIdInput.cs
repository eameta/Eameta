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
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataIdInput : AbstractHtmlInputValue<string>
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Comb InitialDataId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Entity entity = GetEntity(EntityName);
            DataKey dataKey = new DataKey(entity.Sn, InitialDataId);

            string popupUrl = String.Empty;
            Responder popupResponder;
            if (SinglePickerOptions.TryGetResponder(RunningContext, EntityName, out popupResponder))
            {
                popupUrl = UrlBuilder.Create(RunningContext, popupResponder.Key).ToAbsoluteUrl(RunningContext, Request);
            }

            Attributes.Add(HtmlAttribute.DataValue, Plain.Serialize(dataKey.Id));
            Attributes.Add(HtmlAttribute.DataPopup, popupUrl);
            if (popupResponder.Mold.QueryStrings.Contains(SinglePickerOptions.PARAM_TARGET_ENTITY))
            {
                Attributes.Add(HtmlAttribute.DataTargetEntity, Plain.Serialize(entity.Sn));
            }

            string token;
            if (Inquiry.TryGetToken(RunningContext, dataKey, out token))
            {
                InitialValue = token;
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".DataIdInput();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, InputGroupCssName.InputGroup));
            writer.RenderBeginTag(HtmlTag.Div);
            base.Render(writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Comb GetPostBackDataId()
        {
            return Form.Get<Comb>(JoinUniqueId(UniqueId, "a"));
        }
    }
}