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
/// 局部刷新行内层，获取环境数据后到服务器端执行，然后在客户端呈现返回的内容
/// </summary>
[XmlSerializable]
[HtmlTag(HtmlTag.Span)]
[Children]
[ControlTag(ControlTag.Other)]
[GuidAttribute("71d2a103-c698-415b-af4e-ee34477d498f")] //03a1d27198c65b41af4eee34477d498f
public sealed class PartialSpan: PartialHtmlElementControl
{
    /// <summary>
    /// 
    /// </summary>
    public PartialSpan(): base(HtmlTag.Span)
    {
    }
}
