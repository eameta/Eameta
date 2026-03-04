using Ea.Expressive;
using Ea.Expressive.MetaParameters;
using Ea.Extensive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(DateTimeMetaParameter))]
    [GuidAttribute("651c7703-d6e5-4f26-b8c9-9d8fd195055d")] //03771c65e5d6264fb8c99d8fd195055d
    sealed class DateTimeParameterValueModify : AbstractMetaParameterValueModify<DateTimeMetaParameter>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<MetaParameterValue>(nameof(MetaParameterValue.Value)));
            cellPanel.CreateFormContent(new PropertyDateTimeInput<MetaParameterValue>(nameof(MetaParameterValue.Value)));
        }
    }
}
