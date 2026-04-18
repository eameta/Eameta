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

using Ea.Data.FileStoring;
using Ea.Json;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.File;

/// <summary>
/// 
/// </summary>
[ControlTag(ControlTag.Entity)]
[XmlSerializable]
[GuidAttribute("3ca69f03-cf33-407d-aa25-8bb8f84a2429")] //039fa63c33cf7d40aa258bb8f84a2429
public sealed class BentityFileVideoView: AbstractHtmlElementControl, IEdataControl
{
    const string JS = @"(function(id, src, type, options, plyrOptions){
 const video = document.getElementById(id);
 const source = video.querySelector('source');
 const player = new Plyr('#' + id, plyrOptions);
 source.src = src;
 source.type = type;
 if (options.autoplay) player.play();
})";

    /// <summary>
    /// 
    /// </summary>
    public BentityFileVideoView(): base(HtmlTag.Video)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner]
    public string EntityName
    {
        get;
        set;
    }

    /// <summary>
    /// 数据项标识（可以是数据项标识，也可以是全局名称）
    /// </summary>
    [PropertyDesigner]
    [XmlIgnoreValue("")]
    public string DataName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue("")]
    public string JoinPrefix
    {
        get;
        set;
    }

    /// <summary>
    /// 控件:播放
    /// </summary>
    public bool Play
    {
        get;
        set;
    }

    /// <summary>
    /// 控件:播放(大)
    /// </summary>
    [XmlIgnoreValue(true)]
    public bool PlayLarge
    {
        get; set;
    } = true;

    /// <summary>
    /// 控件:进度条
    /// </summary>
    public bool Progress
    {
        get;
        set;
    }

    /// <summary>
    /// 控件:当前时间
    /// </summary>
    public bool CurrentTime
    {
        get;
        set;
    }

    /// <summary>
    /// 控件:静音
    /// </summary>
    public bool Mute
    {
        get;
        set;
    }

    /// <summary>
    /// 控件:音量调节
    /// </summary>
    public bool Volumn
    {
        get;
        set;
    }

    /// <summary>
    /// 控件:全屏
    /// </summary>
    public bool Fullscreen
    {
        get;
        set;
    }

    /// <summary>
    /// 自动播放
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool Autoplay
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    private string Src
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    private string MimeType
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override bool IsShowClientId { get => true; set { } }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dataContext"></param>
    /// <returns></returns>
    private Edata GetEdata(DataContext dataContext)
    {
        return dataContext.Get<Edata>(DataName);
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        Edata fileData = GetEdata(DataContext);
        if (fileData.Id.IsEmpty)
        {
            Visible = false;
            return;
        }

        Src = FileGet.CreateUrl(RunningContext, fileData, false).ToAbsoluteUrl(RunningContext, Request.PathBase);
        BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
        MimeType = fileData.GetString(bentitySpec.MimeTypeBfield.EntityFieldName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void Render(HtmlWriter writer)
    {
        if (IsDesigningControl)
        {
            base.Render(writer);
            return;
        }

        // 引入样式
        writer.RenderLinkStyleSheet(Request.ResolveUrl(RunningContext, "~/plyr/3.7.8/plyr.css"));
        // 呈现内容
        base.Render(writer);
        // 引入脚本
        writer.RenderScript(Request.ResolveUrl(RunningContext, "~/plyr/3.7.8/plyr.js"), defer: false);

        // 选项
        JsonDictionary options = new JsonDictionary().Add("autoplay", Autoplay);

        // 控制按钮
        JsonArray controls = new JsonArray()
            .AddIf(Play, "play")
            .AddIf(PlayLarge, "play-large")
            .AddIf(Progress, "progress")
            .AddIf(CurrentTime, "current-time")
            .AddIf(Mute, "mute")
            .AddIf(Volumn, "volumn")
            .AddIf(Fullscreen, "fullscreen");
        // 
        JsonDictionary plyrOptions = new JsonDictionary().Add("controls", controls);

        JavascriptBuilder js = new JavascriptBuilder(JS).LeftBracket()
            .String(ClientId)
            .CommaString(Src)
            .CommaString(MimeType)
            .Comma(options)
            .Comma(plyrOptions)
            .RightBracketSemicolon();
        writer.RenderInbuiltScript(js.ToString());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void RenderChildren(HtmlWriter writer)
    {
        if (string.IsNullOrEmpty(Src))
        {
            return;
        }

        writer.AddAttribute(HtmlAttribute.Src, Src);
        writer.AddAttribute(HtmlAttribute.Type, MimeType);
        writer.RenderBeginTag("source");
        writer.RenderEndTag();
    }
}
