using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractInt32Badge : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractInt32Badge() : base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public BgCssName GtCssName
        {
            get;
            set;
        } = BgCssName.BgInfo;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual int GetValue()
        {
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            int value = GetValue();

            CssName.Add(BadgeCssName.Badge, BorderCssName.RoundedPill);
            if (value > 0)
            {
                CssName.Add(GtCssName);
            }
            else
            {
                CssName.Add(BgCssName.BgSecondary);
            }
            Content = value.ToString();
        }
    }
}
