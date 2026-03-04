using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Logging;
using Ea.Web.Meta;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LogMetaModelView: AbstractHtmlElementControl
    {
        private readonly HtmlSpan sourceSpan;
        private readonly HtmlA hyperlink;

        /// <summary>
        /// 
        /// </summary>
        public LogMetaModelView(): base(HtmlTag.Div)
        {
            Controls.Add(sourceSpan = new HtmlSpan());
            Controls.Add(hyperlink = new HtmlA());
            AddCss(DisplayCssName.DFlex, OverflowCssName.OverflowHidden);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            sourceSpan.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);

            SimpleTableRow row = DataContext.Get<SimpleTableRow>();
            MetaModelKey key = Plain.DeserializeMetaModelKey(row.Get<string>(LogPersistence.FIELD_META_MODEL_KEY));
            MetaModelSource source = (MetaModelSource)row.Get<int>(LogPersistence.FIELD_META_MODEL_SOURCE);

            sourceSpan.AddCss(BgCssName.BgSecondary);
            sourceSpan.Content = Resource.GetString(source);

            hyperlink.Content = key.ToString();
            if (source == MetaModelSource.None)
            {
                return;
            }

            hyperlink.Href = MetaItemDetailUtil.GetUrl(RunningContext, source, key).ToAbsoluteUrl(RunningContext, Request);

        }
    }
}
