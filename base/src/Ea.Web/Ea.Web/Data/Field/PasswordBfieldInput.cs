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
    [DataControlDescription(DataControlTargets.Edit, typeof(PasswordBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("fad67403-2f1e-444a-964e-06ab52dfde76")] //0374d6fa1e2f4a44964e06ab52dfde76
    public sealed class PasswordBfieldInput : AbstractBfieldInput<string, PasswordBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public PasswordBfieldInput(): base(HtmlInputType.Password)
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(string value)
        {
            return value;
        }
    }
}
