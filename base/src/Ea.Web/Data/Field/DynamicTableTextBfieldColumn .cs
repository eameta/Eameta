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
    [XmlSerializable]
    [GuidAttribute("f7d67403-129b-49af-870f-72a1702f711b")] //0374d6f79b12af49870f72a1702f711b
    [SpecialParent(typeof(DynamicTable), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [DataControlDescription(DataControlTargets.Edit | DataControlTargets.View, typeof(AbstractTextBfield))]
    public sealed class DynamicTableTextBfieldColumn : DynamicTableBfieldColumn<AbstractTextBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableTextBfieldColumn";
        }
    }
}
