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
    [Product(typeof(StringMetaParameter))]
    [GuidAttribute("5e197703-d409-4bb6-8d43-4c1d063b909b")] //0377195e09d4b64b8d434c1d063b909b
    sealed class StringParameterValueModify : AbstractMetaParameterValueModify<StringMetaParameter>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<MetaParameterValue>(nameof(MetaParameterValue.Value)));
            cellPanel.CreateFormContent(new ValueEdit());
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ValueEdit: Control, INamingContainer
        {
            private PropertyStringInput<MetaParameterValue> plainSingle;
            private PropertyStringTextArea<MetaParameterValue> plainMultiple;

            /// <summary>
            /// 
            /// </summary>
            public ValueEdit()
            {
                Controls.Add(plainSingle = new PropertyStringInput<MetaParameterValue>(nameof(MetaParameterValue.Value)));
                Controls.Add(plainMultiple = new PropertyStringTextArea<MetaParameterValue>(nameof(MetaParameterValue.Value)));
                plainMultiple.AddStyle(HtmlStyle.Height, 16);
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();

                StringMetaParameter parameter = DataContext.Get<StringMetaParameter>();
                if (parameter.IsMultiple)
                {
                    plainSingle.Visible = false;
                    plainMultiple.Visible = true;
                }
                else
                {
                    plainSingle.Visible = true;
                    plainMultiple.Visible = false;
                }
            }
        }
    }
}
