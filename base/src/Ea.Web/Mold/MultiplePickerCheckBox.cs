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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [ControlTag(ControlTag.Data)]
    [GuidAttribute("38f19303-5998-4aa4-9288-1d8b179b825b")] //0393f1389859a44a92881d8b179b825b
    public sealed class MultiplePickerCheckBox: HtmlInputCheckBox
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            MultiplePickerOptions multiplePickerOptions = DataContext.Get<MultiplePickerOptions>();
            Attributes.Add(HtmlAttribute.Onclick,
                                new JavascriptBuilder().Append(multiplePickerOptions.ClientSelector)
                                .Append(".s(").Append(DataContext.IndexInParent.ToString(CultureInfo.InvariantCulture)).Append(");")
                                    .ToString());
        }
    }
}
