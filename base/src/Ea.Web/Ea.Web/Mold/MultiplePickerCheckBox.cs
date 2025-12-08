using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [ControlTag(ControlTag.Data)]
    [GuidAttribute("38f19303-5998-4aa4-9288-1d8b179b825b")] //0393f1389859a44a92881d8b179b825b
    public sealed class MultiplePickerCheckBox: HtmlInputCheckBox
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MultiplePickerOptions multiplePickerOptions = DataContext.Get<MultiplePickerOptions>();
            Attributes.Add(HtmlAttribute.Onclick,
                                new JavascriptBuilder().Append(multiplePickerOptions.ClientSelector)
                                .Append(".s(").Append(DataContext.IndexInParent.ToString(CultureInfo.InvariantCulture)).Append(");")
                                    .ToString());
        }
    }
}
