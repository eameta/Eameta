using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.UI;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Advanced))]
    [GuidAttribute("26ba9103-5861-42db-b9dc-cb3499831b8f")] //0391ba266158db42b9dccb3499831b8f
    public class BooleanBadge : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public BooleanBadge(): base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool Value
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(BooleanMeaning.None)]
        public virtual BooleanMeaning Meaning
        {
            get;
            set;
        } = BooleanMeaning.YesNo;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(ColorType.Success)]
        public virtual ColorType TrueColor
        {
            get;
            set;
        } = ColorType.Success;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(ColorType.Secondary)]
        public virtual ColorType FalseColor
        {
            get;
            set;
        } = ColorType.Secondary;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
            AddCss(BgCssNameUtil.GetTextCssName(Value ? TrueColor : FalseColor));
            SetContent(BooleanUtil.GetDisplayName(Kernel, Meaning, Value));
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
            AddCss(BgCssNameUtil.GetCssName(FalseColor));
            SetContent(GetString(BooleanUtil.GetDisplayName(Kernel, Meaning, false)));
        }
    }
}