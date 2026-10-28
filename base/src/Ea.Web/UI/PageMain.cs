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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Web.Css;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.UI;

/// <summary>
/// 系统自用控件，不支持自定义
/// </summary>
public sealed class PageMain : AbstractHtmlContainerElementControl, INamingContainer
{
    private string csrfToken;

    /// <summary>
    /// 
    /// </summary>
    public PageMain()
        : base( HtmlTag.Main )
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override bool IsShowClientId
    {
        get => true;
        set { }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override CssName CssName
    {
        get => base.CssName;
        set => base.CssName = value;
    }

    /// <summary>
    /// 
    /// </summary>
    internal string CsrfToken
    {
        get => csrfToken ??= Responsive.CsrfToken.Create(RunningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        ResponderMold mold = Responder.Mold;
        if (mold.IsMultiple)
        {
            AddAttribute("ea-page", mold.Id.ToString());
        }
        else
        {
            AddAttribute("ea-page", $"{mold.Id}-{Responder.Id}");
        }

        // partial panel parameter name
        // 局部更新面板名的请求参数名称
        AddAttribute("ea-pppn", WebUtil.QUERY_PARAM_PPCI);

        // 客户端缓存
        AddAttribute("ea-client-cache", ResponderExtension.EnableClientCache ? "on": "off");

        // 地址
        AddAttribute("ea-page-src", Request.UnrewritedUrl);

        // csrf-token
        AddAttribute("ea-csrf-token", CsrfToken);

        // Nonce参数名
        AddAttribute("ea-noncen", WebUtil.QUERY_PARAM_NONCE);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void Render(HtmlWriter writer)
    {
        // 页面标题，放在这里确保已初始化完毕
        AddAttribute("ea-page-title", PageTitle);
        if (!writer.Nonce.IsEmpty)
        {
            AddAttribute("ea-nonce", writer.Nonce.ToString());
        }
        base.Render(writer);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildren(HtmlWriter writer)
    {
        // 页面特殊声明的样式
        RenderCss(writer);

        base.RenderChildren(writer);

        if (!Responder.Mold.DisableJs)
        {
            // 呈现页面错误
            if (Page.InternalExceptionManager.Count > 0)
            {
                Page.InternalExceptionManager.Render(writer);
            }

            // 页面加载条
            JsonObject options = new JsonObject()
                .AddValue("css", CssName.ToString(RunningContext, PageLoadingCssName.Loading));
            writer.RenderInbuiltScript(new JavascriptBuilder("Ea.PageLoading(").JQuery(this).Comma(options).Append(");").ToString());
        }
    }

    /// <summary>
    /// 处理页面上的样式
    /// </summary>
    /// <param name="writer"></param>
    private void RenderCss(HtmlWriter writer)
    {
        // 不允许样式
        if (Responder.Mold.DisableCss)
        {
            return;
        }

        // 页面特殊声明的样式（这个需要确认是否生效，且是否会冲突）
        if (Responder.Mold.CssResources.Count > 0)
        {
            CssResourceManager cssResourceManager = CssResourceManager.GetInstance(RunningContext);
            bool debugResource = WebConfigurationSection.GetCurrent().DebugResource;
            foreach (string cssResourceName in Responder.Mold.CssResources)
            {
                cssResourceManager.Write(RunningContext, Request, writer, cssResourceName, debugResource);
            }
        }

        // 内嵌样式（仅在正常状态下使用）
        if (Kernel.Status == KernelStatus.Normal)
        {
            IEnumerable<AnyCss> inbuiltCsses = Service<IAnyCssService>().GetCsses(Responder.GetExtension(RunningContext));
            if (inbuiltCsses.Any())
            {
                writer.RenderBeginTag(HtmlTag.Style);
                try
                {
                    foreach (AnyCss anyCss in inbuiltCsses)
                    {
                        writer.Write(anyCss.Compressed);
                    }
                }
                finally
                {
                    writer.RenderEndTag();
                }
            }
        }
    }
}
