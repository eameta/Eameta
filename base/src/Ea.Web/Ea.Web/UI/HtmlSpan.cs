using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Span)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Usual))]
    [GuidAttribute("b2d77403-b5fe-484d-bd62-76a419f33ba2")] //0374d7b2feb54d48bd6276a419f33ba2
    public sealed class HtmlSpan : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlSpan()
            : base( HtmlTag.Span )
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <param name="meaning"></param>
        /// <param name="trueCss"></param>
        /// <param name="falseCss"></param>
        /// <returns></returns>
        public static HtmlSpan BadgeBoolean<T>(string evalStatement, BooleanMeaning meaning)
        {
            return BadgeBoolean<T>(evalStatement, meaning, BgCssName.BgSuccess, BgCssName.BgSecondary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="evalStatement"></param>
        /// <param name="meaning"></param>
        /// <param name="trueCss"></param>
        /// <param name="falseCss"></param>
        /// <returns></returns>
        public static HtmlSpan BadgeBoolean<T>(string evalStatement, BooleanMeaning meaning, BgCssName trueCss, BgCssName falseCss)
        {
            HtmlSpan span = new();
            span.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);
            span.AddDataBinding<T>(delegate (Control control, T value)
            {
                object result = string.IsNullOrEmpty(evalStatement) ? value : Eval.Do(control.Kernel, value, evalStatement);
                HtmlSpan _span = control.As<HtmlSpan>();
                if ((bool)result)
                {
                    _span.SetContent(BooleanUtil.GetDisplayName(control.Kernel, meaning, true));
                    _span.AddCss(trueCss);
                }
                else
                {
                    _span.SetContent(BooleanUtil.GetDisplayName(control.Kernel, meaning, false));
                    _span.AddCss(falseCss);
                }
                control.As<HtmlSpan>().AddCss((bool)result ? trueCss : falseCss);
            });
            return span;
        }
    }
}
