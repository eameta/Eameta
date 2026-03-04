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
    [DataControlDescription(DataControlTargets.Edit, typeof(EmailBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("6aef7303-6e6d-4f53-92d3-15de3fde773b")] //0373ef6a6d6e534f92d315de3fde773b
    public sealed class EmailBfieldInput : AbstractBfieldInput<string, EmailBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public EmailBfieldInput() : base(HtmlInputType.Text)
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
