using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography)]
    [HtmlTag(HtmlTag.I)]
    [GuidAttribute("05606d03-2850-451a-b258-e283c03ca425")] //036d600550281a45b258e283c03ca425
    public sealed class HtmlIcon: AbstractHtmlElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlIcon() : base(HtmlTag.I)
        {
            AddCss(IconCssName.Icon);
        }

        /// <summary>
        /// 
        /// </summary>
        public IconKey IconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            Icon icon;
            if (IconKey != null && Service<IIconService>().TryGet(IconKey, out icon))
            {
                writer.Write(icon.GetHtml());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(IconCssName.Icon);
        }
    }
}
