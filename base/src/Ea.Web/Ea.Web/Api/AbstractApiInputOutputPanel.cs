using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ea.Xml;
using Ea.Json;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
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
        protected abstract JsonDictionary GetJson();

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            try
            {
                JsonDictionary json = GetJson();

                if (json == null)
                {
                    Visible = false;
                }
                else
                {
                    Script.RegisterAfterJs(new JavascriptBuilder().JQuery(div).Append(".JSONView(").Append(json).Append(");"));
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
