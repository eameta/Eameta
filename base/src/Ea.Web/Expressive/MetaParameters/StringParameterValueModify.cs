// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
