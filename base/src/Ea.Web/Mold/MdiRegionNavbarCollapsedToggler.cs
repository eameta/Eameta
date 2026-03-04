using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Xml;
using Ea.Web.Nav;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 在Mdi区展开或收缩导航菜单（一般位于左边）
    /// </summary>
    [Children]
    [HtmlTag(HtmlTag.A)]
    [ControlTag(ControlTag.Scaffolding)]
    [XmlSerializable]
    [GuidAttribute("95369503-01bc-400f-ae03-37c8f0d6df98")] //03953695bc010f40ae0337c8f0d6df98
    public sealed class MdiRegionNavbarCollapsedToggler : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public MdiRegionNavbarCollapsedToggler()
            : base(HtmlTag.A)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);

            MdiControllerOptions mdiControllerOptions = DataContext.Get<MdiControllerOptions>();
            MenuRegionInstance mri = DataContext.Get<MenuRegionInstance>();

            Attributes.Add(HtmlAttribute.Onclick, new JavascriptBuilder()
                .Append(mdiControllerOptions.Center).Append(".getRegion(")
                .String(mri.Item.Id.ToString())
                .Append(").toggleNavbarCollapsed();")
                .ToString());
        }
    }
}
