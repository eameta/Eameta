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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.Data.Schema;
using Ea.FileStoring;
using Ea.Json;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.Properties;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.File;

/// <summary>
/// 文件查看
/// </summary>
[QueryString(PARAM_DATA_ID, typeof(Comb), true)]
[PageType(PageType.Special, FormType.None, PageStyle = Responsive.PageStyle.None, DisableCss = true, DisableJs = true)]
[GuidAttribute("21969f03-d820-4eb6-bb01-7a1eecbf4c7f")] //039f962120d8b64ebb017a1eecbf4c7f
sealed class JitViewer: AbstractPageControl
{
    /// <summary>
    /// 表文件数据ID
    /// </summary>
    public const string PARAM_DATA_ID = "id";
    /// <summary>
    /// Hash
    /// </summary>
    public const string PARAM_HASH = "hash";

    const string JS = @"(function(container,options){
const viewer = JitViewer.createViewer(options);
viewer.mount(container);
})";

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="fileData"></param>
    /// <param name="withIsland"></param>
    /// <returns></returns>
    public static IUrlBuilder CreateUrl(IRunningContext runningContext, Edata fileData, bool withIsland = false)
    {
        BentityFileBentitySpec bentityFileBentitySpec = BentitySpec.Get<BentityFileBentitySpec>(runningContext);
        int diskKey = fileData.GetInt32(bentityFileBentitySpec.DiskBfield.EntityFieldName);
        FileDisk disk = runningContext.Service<IFileDiskService>().Get(diskKey);
        FileDiskCustom diskCustom = disk.GetCustom(runningContext);
        IFileStorage fileStorage = diskCustom.GetStorage(runningContext);

        if (fileStorage is IFileStreamAccess)
        {
            UrlBuilder urlBuilder = UrlBuilder.Create<JitViewer>(runningContext.Kernel)
                .Add(PARAM_DATA_ID, fileData.Id)
                .Add(PARAM_HASH, fileData.GetString(bentityFileBentitySpec.HashBfield.EntityFieldName));
            if (withIsland)
            {
                urlBuilder.Add(WebConfiguration.GetCurrent(runningContext.Kernel).DataIslandParamName, runningContext.GetDataIsland().Id);
            }
            return urlBuilder;
        }

        if (fileStorage is IFileUrlAccess fileUrlAccess)
        {
            return new SimpleUrlBuilder(fileUrlAccess.GetUrl(runningContext, fileData.GetComb(bentityFileBentitySpec.IndexBfield.EntityFieldName), null));
        }

        throw new NotSupportedException(string.Format("\"{0}\" has not any Access interface.", fileStorage.GetType()));
    }

    private readonly HtmlDiv container;

    /// <summary>
    /// 
    /// </summary>
    public JitViewer()
    {
        container = new HtmlDiv();
        Controls.Add(container);
        container.AddStyle(HtmlStyle.Height, HtmlStyleValue.HUNDRED_PERCENT)
            .AddStyle(HtmlStyle.Width, HtmlStyleValue.HUNDRED_PERCENT);
        container.IsShowClientId = true;
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    protected override void Render(HtmlWriter writer)
    {
        writer.RenderInbuiltStyle(@"html,body,main[ea-page],form[ea-page-form]{height:100%;}");

        writer.RenderLinkStyleSheet(Request.ResolveUrl(RunningContext, "~/jit-viewer/1.2.0/jit-viewer.min.css"));
        writer.RenderScript(Request.ResolveUrl(RunningContext, "~/jit-viewer/1.2.0/jit-viewer.min.js"));

        base.Render(writer);

        BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
        DataKey hostKey = new DataKey(bentitySpec.Bentity.Entity.Sn, QueryString.Get<Comb>(PARAM_DATA_ID));
        Edata fileData;

        IDataIsland dataIsland = RunningContext.NullSafeGetDataIsland();
        IUrlBuilder urlBuilder;
        if (dataIsland == null)
        {
            fileData = Inquiry.Get(RunningContext, hostKey);
            urlBuilder = FileGet.CreateUrl(RunningContext, fileData, false);
        }
        else
        {
            // 从数据岛中获取
            fileData = new DataIslandInquiry(dataIsland).Get(RunningContext, hostKey);
            urlBuilder = FileGet.CreateUrl(RunningContext, fileData, true);
        }

        JsonDictionary options = new JsonDictionary()
            .Add("file", urlBuilder.ToAbsoluteUrl(RunningContext, Request.PathBase))
            .Add("filename", bentitySpec.GetFileNameWithExtension(fileData))
            .Add("toolbar", true)
            .Add("theme", "light");

        JavascriptBuilder js = new JavascriptBuilder(JS)
            .LeftBracket()
            .String($"#{container.ClientId}")
            .Comma(options)
            .RightBracketSemicolon();
        writer.RenderInbuiltScript(js.ToString());
    }
}
