using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LongTextBfieldFormatter: AbstractBfieldFormatter<BrowserMedia, LongTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="media"></param>
        /// <param name="bfield"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        protected override string Format(IRunningContext runningContext, BrowserMedia media, LongTextBfield bfield, Edata data)
        {
            string text = data.GetString(bfield.EntityFieldName);
            return bfield.Formatting == Text.TextFormatting.Html ? WebUtil.ToHtml(text) : text;
        }
    }
}
