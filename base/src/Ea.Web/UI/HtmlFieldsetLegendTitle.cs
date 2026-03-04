using Ea.Web.Css;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [SpecialParent(typeof(HtmlFieldset), false)]
    [HtmlTag(HtmlTag.Div)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [Children]
    [GuidAttribute("1d6b9003-c932-4a35-ac3b-4ce7f727a7a5")] //03906b1d32c9354aac3b4ce7f727a7a5
    public sealed class HtmlFieldsetLegendTitle : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlFieldsetLegendTitle() : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override CssName CssName
        {
            get => base.CssName;
            set => base.CssName = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string ExecuteCssName()
        {
            return "title";
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);

            HtmlFieldset fieldset = Closest<HtmlFieldset>();
            if (fieldset != null && fieldset.CollapseEnable)
            {
                writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
                writer.AddAttribute("data-bs-toggle", "collapse");
                writer.AddAttribute("data-bs-target", "#" + fieldset.GetBodyClientId());
                if (fieldset.GetCollapseInitial())
                {
                    writer.AddAttribute(HtmlAttribute.Class, "collapsed");
                }
                writer.RenderBeginTag(HtmlTag.Button);
                writer.RenderEndTag();
            }
        }
    }
}
