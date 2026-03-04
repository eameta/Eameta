using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1c428603-a848-4e57-a6a5-0ff04c91ce90")] //0386421c48a8574ea6a50ff04c91ce90
    [SpecialParent(typeof(DynamicTable), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.DateTime))]
    [DataControlDescription(DataControlTargets.Edit | DataControlTargets.View, typeof(AbstractDateTimeBfield))]
    public sealed class DynamicTableDateTimeBfieldColumn : DynamicTableBfieldColumn<AbstractDateTimeBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetColumnClientTypeName()
        {
            return "Ea.Data.DynamicTableDateTimeBfieldColumn";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnOptions"></param>
        /// <param name="bentityRuntimeAccess"></param>
        protected override void BuildColumnOptions(JsonDictionary columnOptions, BentityRuntimeAccess bentityRuntimeAccess)
        {
            base.BuildColumnOptions(columnOptions, bentityRuntimeAccess);

            JeDateUtil.ParseOptions(Bfield, out string format, out bool onClose);
            columnOptions.Add("je", new JsonDictionary()
                .Add("format", format)
                .Add("onClose", onClose));
        }
    }
}
