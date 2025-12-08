using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Responsive;
using Ea.Web.Nav;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Json;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable(IgnoreProperties = new string[]{nameof(IsShowClientId)})]
    [GuidAttribute("558b8303-f735-44f3-9069-8de2b7979c41")] //03838b5535f7f34490698de2b7979c41
    [ControlTag(ControlTag.Scaffolding)]
    public sealed class MdiRegions: AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiRegions()
            : base(HtmlTag.Div)
        {
            IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MdiControllerOptions options = DataContext.Get<MdiControllerOptions>();

            Script.RegisterBeforeJs(new JavascriptBuilder("new Ea.Mdi.Regions(")
                .Append(options.Center)
                .CommaString(ClientId)
                .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl || !DataContext.ContainsMulti<MenuRegionInstance>())
            {
                base.RenderChildren(writer);
                return;
            }

            writer.AddStyleAttribute(HtmlStyle.Height, HtmlStyleValue.HUNDRED_PERCENT);
            writer.AddStyleAttribute(HtmlStyle.Width, $"{DataContext.CountMulti() * 100}%");
            writer.AddStyleAttribute(HtmlStyle.Display, "flex");
            writer.RenderBeginTag(HtmlTag.Div);
            try
            {
                base.RenderChildren(writer);
            }
            finally
            {
                writer.RenderEndTag();
            }
        }
    }
}
