using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(UrlBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("2b0f7803-cf23-4272-9b73-1861d5e5cb73")] //03780f2b23cf72429b731861d5e5cb73
    public sealed class UrlBfieldInput : AbstractBfieldInput<string, UrlBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".TextBfieldInput();"));
        }
    }
}
