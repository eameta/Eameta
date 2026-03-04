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
    [Product(typeof(BooleanMetaParameter))]
    [GuidAttribute("571c7703-be7d-4fc1-8da7-6c29fbf42129")] //03771c577dbec14f8da76c29fbf42129
    sealed class BooleanParameterValueModify : AbstractMetaParameterValueModify<BooleanMetaParameter>
    {
        private PropertyBooleanRadioList<MetaParameterValue> edit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();
            edit.UsualMeaning = DataContext.Get<BooleanMetaParameter>().Meaning;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<MetaParameterValue>(nameof(MetaParameterValue.Value)));
            cellPanel.CreateFormContent(edit = new PropertyBooleanRadioList<MetaParameterValue>(nameof(MetaParameterValue.Value)));
        }
    }
}
