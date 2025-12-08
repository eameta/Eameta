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
    [GuidAttribute("64428603-15a9-4b64-abc1-880c2d05bb56")] //03864264a915644babc1880c2d05bb56
    [SpecialParent(typeof(DynamicTable), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Boolean))]
    [DataControlDescription(DataControlTargets.Edit | DataControlTargets.View, typeof(BooleanBfield))]
    public sealed class DynamicTableBooleanBfieldColumn : DynamicTableBfieldColumn<BooleanBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableBooleanBfieldColumn";
        }
    }
}
