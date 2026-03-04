using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Net;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractTextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("f9d67403-6477-45c7-b3e9-bb4f46bd55b4")] //0374d6f97764c745b3e9bb4f46bd55b4
    public sealed class TextBfieldHtmlView : AbstractBfieldControl<AbstractLongTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            string html = data.GetString(Bfield.EntityFieldName);
            if (!string.IsNullOrEmpty(html))
            {
                html = new HtmlProcessor(RunningContext, Request).ToRenderable(html);
                writer.Write(html);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode("Display ", writer);
            writer.RenderBeginTag(HtmlTag.Strong);
            HttpUtil.HtmlEncode("HTML", writer);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlFilter : IDataControlFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="creationOptions"></param>
            /// <returns></returns>
            public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
            {
                if (creationOptions.Bfield is AbstractLongTextBfield longBfield)
                {
                    return longBfield.Formatting == Text.TextFormatting.Html;
                }
                else if (creationOptions.Bfield is TextBfield textBfield)
                {
                    return textBfield.Formatting == Text.TextFormatting.Html;
                }
                return false;
            }
        }
    }
}