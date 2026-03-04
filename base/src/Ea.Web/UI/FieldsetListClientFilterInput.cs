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
                PlaceHolder = "±¾Ò³É¸Ñ¡";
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
