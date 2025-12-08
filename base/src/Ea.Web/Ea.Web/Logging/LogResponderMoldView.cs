using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Logging;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LogResponderMoldView : Control
    {
        private readonly HtmlSpan span;

        /// <summary>
        /// 
        /// </summary>
        public LogResponderMoldView()
        {
            Controls.Add(span = new HtmlSpan());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            span.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);

            SimpleTableRow row = DataContext.Get<SimpleTableRow>();
            Comb moldId = row.Get<Comb>(LogPersistence.FIELD_RESPONDER_MOLD_ID);
            if (moldId != Comb.Empty)
            {
                ResponderMold mold;
                if (ResponderMold.GetManager(Kernel).TryGet(moldId, out mold))
                {
                    span.Content = mold.GetDisplayName(Kernel);
                    span.AddCss(BgCssName.BgInfo);
                    return;
                }
            }

            span.AddCss(BgCssName.BgSecondary);
            span.Content = Plain.Serialize(moldId);
        }
    }
}
