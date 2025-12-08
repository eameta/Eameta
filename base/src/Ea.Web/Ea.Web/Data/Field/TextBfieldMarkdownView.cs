using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Net;
using Ea.Web.UI.Designable;
using Ea.Xml;
using Markdig;
using Markdig.Syntax;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractTextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("d0449903-e040-46eb-ab28-8d2fee43925f")] //039944d040e0eb46ab288d2fee43925f
    public sealed class TextBfieldMarkdownView : AbstractBfieldControl<AbstractTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            string value = data.GetString(Bfield.EntityFieldName);
            if (!string.IsNullOrEmpty(value))
            {
                value = new MarkdownProcessor(RunningContext, Request).StorableToRenderable(value);
                MarkdownDocument markdownDocument = Markdown.Parse(value, MarkdownUtil.Pipeline);
                writer.Write(markdownDocument.ToHtml(MarkdownUtil.Pipeline));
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
            HttpUtil.HtmlEncode("Markdown", writer);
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
                if (creationOptions.Bfield is LongTextBfield longBfield)
                {
                    return longBfield.Formatting == Text.TextFormatting.Markdown;
                }
                else if (creationOptions.Bfield is TextBfield textBfield)
                {
                    return textBfield.Formatting == Text.TextFormatting.Markdown;
                }
                return false;
            }
        }
    }
}