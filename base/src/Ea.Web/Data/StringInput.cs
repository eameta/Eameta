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
using Ea.Web.UI;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data;

/// <summary>
/// 字符串编辑（针对数据上下文中的文本值）
/// </summary>
[XmlSerializable]
[ControlTag(ControlTag.Data)]
[GuidAttribute("14209e03-d067-4b3a-89b7-9b3e3210eaf2")] //039e201467d03a4b89b79b3e3210eaf2
public sealed class StringInput: AbstractHtmlInputValue<string>, IDataControl
{
    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner(Data1 = typeof(string), DataType2 = typeof(DataItemResource))]
    public string DataName
    {
        get;
        set;
    }

    /// <summary>
    /// 收集数据
    /// </summary>
    /// <param name="prodromal"></param>
    protected override void CollectControl(bool prodromal)
    {
        if (TryGetPostBackValue(out string value))
        {
            DataContext.Set<string>(DataName, value);
        }
        else
        {
            DataContext.Set<string>(DataName, null);
        }
    }
}
