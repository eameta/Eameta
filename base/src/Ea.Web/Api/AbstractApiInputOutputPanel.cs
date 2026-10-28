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

using Ea.Data;
using Ea.Json;
using Ea.Web.Responsive;
using Ea.Web.Script;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    [Script(AfterImports = new string[] { "Ea.Web.Resources.jquery.jsonview.js" })]
    abstract class AbstractApiInputOutputPanel : Control, INamingContainer
    {
        private readonly HtmlDiv div;
        private readonly HtmlInputRadio isIncludeCommentRadio;

        /// <summary>
        /// 
        /// </summary>
        public AbstractApiInputOutputPanel()
        {
            //Controls.Add((isIncludeCommentRadio = new HtmlInputRadio()).WrapLable()
            Controls.Add(div = new HtmlDiv());
            div.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract JsonObject GetJson();

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            try
            {
                JsonObject json = GetJson();

                if (json == null)
                {
                    Visible = false;
                }
                else
                {
                    Script.RegisterAfterJs(new JavascriptBuilder().JQuery(div).Append(".JSONView(").Append(json).Append(");"), isModule: true);
                }
            }
            catch(Exception ex)
            {
                div.SetHtmlContent("<pre>" + EaException.MessageAndStack(ex) + "</pre>");
                div.AddCss(AlertCssName.Alert, AlertCssName.AlertDanger);
            }
        }
    }
}
