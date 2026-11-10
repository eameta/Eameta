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

using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("f86d8e03-2f57-41b6-ad80-5c293464b937")] //038e6df8572fb641ad805c293464b937
public sealed class TableIndividualityColumn
{
    /// <summary>
    /// 
    /// </summary>
    public Comb DesignId
    {
        get;
        set;
    }

    /// <summary>
    /// 宽度
    /// </summary>
    public int Width
    {
        get;
        set;
    }

    /// <summary>
    /// 是否显示（旧数据无此属性时默认为显示）
    /// </summary>
    [XmlIgnoreValue(true)]
    public bool Visible
    {
        get;
        set;
    } = true;
}
