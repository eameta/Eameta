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
    [GuidAttribute("96056d03-4bd3-40ad-8bb4-939fcb3277fc")] //036d0596d34bad408bb4939fcb3277fc
    [SpecialParent(typeof(DynamicTable), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Numeric))]
    [DataControlDescription(DataControlTargets.Edit | DataControlTargets.View, typeof(AbstractNumericBfield))]
    public class DynamicTableNumericBfieldColumn : DynamicTableBfieldColumn<AbstractNumericBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableNumericBfieldColumn";
        }
    }
}
