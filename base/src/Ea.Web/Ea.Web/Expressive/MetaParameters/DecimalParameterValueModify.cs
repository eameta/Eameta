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
    [Product(typeof(DecimalMetaParameter))]
    [GuidAttribute("521c7703-1f06-4c1f-af6e-b1864e821fdc")] //03771c52061f1f4caf6eb1864e821fdc
    sealed class DecimalParameterValueModify : AbstractMetaParameterValueModify<DecimalMetaParameter>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<MetaParameterValue>(nameof(MetaParameterValue.Value)));
            cellPanel.CreateFormContent(new PropertyDecimalInput<MetaParameterValue>(nameof(MetaParameterValue.Value)));
        }
    }
}
