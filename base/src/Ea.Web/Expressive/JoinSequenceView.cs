using Ea.Data;
using Ea.Data.Expressive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public class JoinSequenceView: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public bool EndEntityIsShow
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence Value
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Value == null)
            {
                return;
            }

            foreach (JoinSegment segment in Value)
            {
                HtmlSpan badge = new HtmlSpan();
                Controls.Add(badge);
                badge.AddCss(BadgeCssName.Badge, TextCssName.FontWeightNormal, segment.IsNegative ? BgCssName.TextBgWarning : BgCssName.TextBgSuccess, SpacingCssName.ME1);
                badge.Content = JoinSequenceUtil.GetDisplayName(RunningContext, segment);
                badge.AddAttribute(HtmlAttribute.Title, segment.ToString());
            }

            if (EndEntityIsShow)
            {
                Bentity endBentity = GetBentity(Value.EndEntity.Name);
                new HtmlSpan()
                    .SetContent(endBentity.DisplayName.Get(RunningContext) ?? endBentity.EntityName)
                    .AddCss(BadgeCssName.Badge, TextCssName.FontWeightNormal, BgCssName.TextBgInfo, BorderCssName.RoundedPill)
                    .AddAttribute(HtmlAttribute.Title, endBentity.EntityName)
                    .AppendTo(Controls);
            }
        }
    }
}
