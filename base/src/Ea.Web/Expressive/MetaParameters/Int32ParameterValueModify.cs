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
    [Product(typeof(Int32MetaParameter))]
    [GuidAttribute("2e1c7703-8f89-4563-859c-f17da15312b6")] //03771c2e898f6345859cf17da15312b6
    sealed class Int32ParameterValueModify : AbstractMetaParameterValueModify<Int32MetaParameter>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<Int32MetaParameter>(nameof(Int32MetaParameter.LowerLimit)));
            cellPanel.CreateFormContent(HtmlText.Eval<Int32MetaParameter>(nameof(Int32MetaParameter.LowerLimit)));

            cellPanel.CreateFormTitle(GetPropertyString<Int32MetaParameter>(nameof(Int32MetaParameter.UpperLimit)));
            cellPanel.CreateFormContent(HtmlText.Eval<Int32MetaParameter>(nameof(Int32MetaParameter.UpperLimit)));

            cellPanel.CreateFormTitle(GetPropertyString<MetaParameterValue>(nameof(MetaParameterValue.Value)));
            cellPanel.CreateFormContent(new PropertyInt32Select<MetaParameterValue>(nameof(MetaParameterValue.Value)));
        }
    }
}
