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
    [DataControlDescription(DataControlTargets.Edit, typeof(TelephoneBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("27f46c03-a98c-47a6-be1e-77dc939a5762")] //036cf4278ca9a647be1e77dc939a5762
    public sealed class TelephoneBfieldInput : AbstractBfieldInput<string, TelephoneBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public TelephoneBfieldInput() : base(HtmlInputType.Text)
        {
        }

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
