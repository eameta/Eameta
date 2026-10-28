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
