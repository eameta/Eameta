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

namespace Ea.Web.UI;

/// <summary>
/// 局部刷新控件基类，获取环境数据后到服务器端执行，然后在客户端呈现返回的内容
/// </summary>
[Children]
public abstract class PartialHtmlElementControl: AbstractHtmlElementControl, INamingContainer
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="tag"></param>
    protected PartialHtmlElementControl(HtmlTag tag) : base(tag)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="tag"></param>
    /// <param name="dataResourceCreatingType"></param>
    protected PartialHtmlElementControl(HtmlTag tag, DataResourceCreatingType dataResourceCreatingType)
        : base(tag, dataResourceCreatingType)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override sealed bool IsShowClientId
    {
        get => true;
        set { }
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();
        AddAttribute("ea-partial", "on");
    }
}
