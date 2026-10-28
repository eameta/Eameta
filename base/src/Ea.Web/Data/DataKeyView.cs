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

using Ea.Data;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[ControlTag(ControlTag.Data)]
[GuidAttribute("d1199e03-3e15-4f71-8e5e-48038ae6bfd1")] //039e19d1153e714f8e5e48038ae6bfd1
public sealed class DataKeyView: AbstractHtmlElementControl, IDataControl
{
    private readonly HtmlText tokenView;

    /// <summary>
    /// 
    /// </summary>
    public DataKeyView() : base(HtmlTag.Span)
    {
        Controls.Add(tokenView = new HtmlText());
    }

    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner(Data1 = typeof(DataKey), DataType2 = typeof(DataItemResource))]
    public string DataName { get; set; }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        DataKey dataKey = DataContext.Get<DataKey>(DataName);
        if (dataKey.IsEmpty)
        {
            tokenView.Value = GetString(UsualText.Empty);
            return;
        }

        string token;
        if (Inquiry.TryGetToken(RunningContext, dataKey, out token))
        {
            tokenView.Value = token;
        }
        else
        {
            tokenView.Value = dataKey.Id.ToString();
        }
    }
}
