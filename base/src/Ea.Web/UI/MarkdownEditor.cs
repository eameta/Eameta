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
using Ea.Data.FileStoring;
using Ea.Data.Island;
using Ea.FileStoring;
using Ea.Json;
using Ea.Net;
using Ea.Security;
using Ea.UI;
using Ea.Web.Configuration;
using Ea.Web.Css;
using Ea.Web.Data.File;
using Ea.Xml;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class MarkdownEditor : AbstractHtmlElementControl, IControlHeight
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 最简模式顶菜单中切换按钮的标记
        /// </summary>
        private const string SWITCH_ATTRIBUTE = "data-ea-markdown-switch";

        /// <summary>
        /// 切换按钮文案
        /// </summary>
        private const string SWITCH_TEXT = "切换更多编辑格式";

        /// <summary>
        /// 默认编辑高度
        /// </summary>
        private const string DEFAULT_HEIGHT = "16rem";

        /// <summary>
        /// 按需加载脚本（最简模式下点击切换后才加载 editormd）
        /// </summary>
        private const string SCRIPT = "~/markdown/ea-markdown-editor.js";

        /// <summary>
        /// editormd 样式地址
        /// </summary>
        private const string EDITORMD_CSS = "/editormd/css/editormd.css";

        /// <summary>
        /// editormd 主脚本地址
        /// </summary>
        private const string EDITORMD_JS = "/editormd/editormd.min.js";

        /// <summary>
        /// editormd 依赖库目录
        /// </summary>
        private const string EDITORMD_LIB_PATH = "/editormd/lib/";

        /// <summary>
        /// 
        /// </summary>
        public MarkdownEditor()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        public MarkdownEditor(DataResourceCreatingType dataResourceCreatingType)
            : base(HtmlTag.Div, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId
        {
            get { return true; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string Height
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual Comb HostId
        {
            get;
            set;
        }

        /// <summary>
        /// 是否使用最简模式：只显示 textarea 与“切换为高级模式”按钮，按下后才动态加载 Markdown 编辑器。
        /// </summary>
        protected virtual bool IsSimpleMode
        {
            get { return true; }
        }

        /// <summary>
        /// 承载 textarea 的容器标识（editormd 在此初始化）
        /// </summary>
        private string EditorHolderId
        {
            get { return ClientId + "_editor"; }
        }

        /// <summary>
        /// 最简模式顶菜单标识
        /// </summary>
        private string ToolbarId
        {
            get { return ClientId + "_toolbar"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JsonObject options = new JsonObject()
                .AddValue("width", "100%")
                .AddValue("toolbarIcons", "simple")
                .AddValue("path", new SimpleUrlBuilder(EDITORMD_LIB_PATH).ToAbsoluteUrl(RunningContext, Request.PathBase))
                .AddValue("flowChart", true)
                .AddValue("tex", true)
                .AddValue("sequenceDiagram", true);
            if (string.IsNullOrEmpty(Height))
            {
                options.AddValue("height", DEFAULT_HEIGHT);
            }
            else
            {
                options.AddValue("height", Height);
            }

            // 图片上传
            /*
             * [
            "undo", "redo", "|", 
            "bold", "del", "italic", "quote", "|", 
            "h1", "h2", "h3", "h4", "h5", "h6", "|", 
            "list-ul", "list-ol", "hr", "link","reference-link","|",
            "image","code","preformatted-text","code-block","table","|",
            "watch", "preview", "fullscreen", "|",
            "help", "info"
        ]
             */
            if (!HostId.IsEmpty && !string.IsNullOrEmpty(EntityName) && !string.IsNullOrEmpty(BfieldName))
            {
                Bfield bfield = GetBfield(EntityName, BfieldName);
                if (bfield is AbstractLongTextBfield longTextBfield)
                {
                    if (!string.IsNullOrEmpty(longTextBfield.ImageListBfieldName))
                    {
                        options.AddValue("imageUpload", true)
                            .Add("imageFormats", new JsonArray().AddRange<string>(new string[] { "jpg", "jpeg", "gif", "png", "webp" }))
                            .AddValue("imageUploadURL", GetImageUploadUrl());
                    }
                }
                else
                {
                    options.AddValue("imageUpload", false);
                }
            }
            else
            {
                options.AddValue("imageUpload", false);
            }

            Script.RegisterExternalJsUrl(Request.ResolveUrl(RunningContext, SCRIPT));

            JsonObject initOptions = new JsonObject()
                .AddValue("simpleMode", IsSimpleMode)
                .AddValue("toolbarId", ToolbarId)
                .AddValue("holderId", EditorHolderId)
                .AddValue("cssUrl", new SimpleUrlBuilder(EDITORMD_CSS).ToAbsoluteUrl(RunningContext, Request.PathBase))
                .AddValue("jsUrl", new SimpleUrlBuilder(EDITORMD_JS).ToAbsoluteUrl(RunningContext, Request.PathBase))
                .AddValue("switchText", SWITCH_TEXT)
                .Add("editorOptions", options);

            Script.RegisterAfterJs(new JavascriptBuilder("window.Ea&&Ea.UI&&Ea.UI.MarkdownEditor&&Ea.UI.MarkdownEditor.init(").Append(initOptions.ToJsonString()).Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="options"></param>
        protected virtual void PrepareOptions(JsonObject options)
        {
            JsonArray styleSheets = new JsonArray();
            PrepareStyleSheets(styleSheets);
            if (styleSheets.Count > 0)
            {
                options.Add("styleSheets", styleSheets);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="styleSheets"></param>
        protected virtual void PrepareStyleSheets(JsonArray styleSheets)
        {
            GlobalCss globalCss = Service<ICssService>().GlobalCss;
            styleSheets.Add(UrlBuilder.Create<GetGlobalCss>(Kernel).Add(globalCss.Hash, null).ToAbsoluteUrl(RunningContext, Request));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            // 最简模式：顶部只放“切换为高级模式”按钮，按下后才加载 editormd
            if (IsSimpleMode && !IsDesigningControl)
            {
                writer.AddAttribute(HtmlAttribute.Class, "d-flex justify-content-end");
                writer.AddAttribute(HtmlAttribute.Id, ToolbarId);
                writer.RenderBeginTag(HtmlTag.Div);

                writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
                writer.AddAttribute(HtmlAttribute.Class, GetSwitchButtonCssClass());
                writer.AddAttribute(SWITCH_ATTRIBUTE, null);
                writer.RenderBeginTag(HtmlTag.Button);
                HttpUtil.HtmlEncode(SWITCH_TEXT, writer);
                writer.RenderEndTag();

                writer.RenderEndTag();
            }

            // editormd 必须在包含 textarea 的容器上初始化
            writer.AddAttribute(HtmlAttribute.Id, EditorHolderId);
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Id, UniqueId);
            writer.AddAttribute(HtmlAttribute.Name, UniqueId);
            writer.AddAttribute(HtmlAttribute.Class, "form-control");
            if (IsSimpleMode)
            {
                writer.AddStyleAttribute(HtmlStyle.Height, string.IsNullOrEmpty(Height) ? DEFAULT_HEIGHT : $"{Height}px");
            }
            writer.RenderBeginTag(HtmlTag.Textarea);
            if (!string.IsNullOrEmpty(InitialValue))
            {
                HttpUtil.HtmlEncode(InitialValue, writer);
            }
            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        /// <summary>
        /// 切换按钮的样式类
        /// </summary>
        /// <returns></returns>
        private string GetSwitchButtonCssClass()
        {
            return CssName.ToString(RunningContext, BtnCssName.Btn, BtnCssName.BtnInline, TextCssName.Small);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetPostBackValue()
        {
            return Request.Form.Get<string>(UniqueId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out string value)
        {
            return Request.Form.TryGet(UniqueId, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetImageUploadUrl()
        {
            return UrlBuilder.Create<ImageUpload>(Kernel)
               .Add(WebConfiguration.GetCurrent(Kernel).DataIslandParamName, DataIsland.Id)
               .Add(ImageUpload.PARAM_ENTITY, EntityName)
               .Add(ImageUpload.PARAM_BFIELD, BfieldName)
               .Add(ImageUpload.PARAM_HOST_ID, HostId)
               .ToAbsoluteUrl(RunningContext, Request);
        }

        #region 图片上传

        /// <summary>
        /// 
        /// </summary>
        [QueryString(PARAM_ENTITY, typeof(string), true)]
        [QueryString(PARAM_BFIELD, typeof(string), true)]
        [QueryString(PARAM_HOST_ID, typeof(string), true)]
        [GuidAttribute("a5409903-9a7a-4347-b2db-ce8c0c76c7be")] //039940a57a9a4743b2dbce8c0c76c7be
        internal sealed class ImageUpload : AbstractAsyncHttpHandler
        {
            internal const string PARAM_ENTITY = "entity";
            internal const string PARAM_BFIELD = "bfield";
            internal const string PARAM_HOST_ID = "host";

            private Comb hostId;
            private string entityName;
            private Bentity bentity;
            private string bfieldName;
            private AbstractLongTextBfield longTextBfield;

            private JsonObject resultJson;

            /// <summary>
            /// 
            /// </summary>
            protected override async Task ProcessRequestAsync()
            {
                resultJson = new JsonObject();

                try
                {
                    hostId = QueryString.Get(PARAM_HOST_ID, Comb.Empty);
                    entityName = QueryString.Get(PARAM_ENTITY, (string)null);
                    bfieldName = QueryString.Get(PARAM_BFIELD, (string)null);

                    if (!String.IsNullOrEmpty(entityName))
                    {
                        bentity = GetBentity(entityName);
                    }
                    if (bentity != null && !String.IsNullOrEmpty(bfieldName))
                    {
                        longTextBfield = bentity.Get<AbstractTextBfield>(bfieldName) as AbstractLongTextBfield;
                    }

                    await OnUpload();
                }
                catch (ThreadAbortException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    resultJson.Set("success", JsonValue.Create(0))
                        .AddValue("message", ex.Message);
                    Logger.Error($"为{entityName}.{hostId}的字段{bfieldName}上传文件时发生错误。", ex);
                }

                await ReturnJson(resultJson);
            }

            #region 处理上传

            /// <summary>
            /// 处理上传
            /// </summary>
            private async Task OnUpload()
            {
                HttpFile file = HttpContext.Request.Files[0];
                BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
                Bentity bentity = bentitySpec.Bentity;
                Edata attachment = bentity.CreateNew(RunningContext, Comb.NewComb());
                DataKey hostKey = new DataKey(GetEntity(entityName).Sn, hostId);
                Edata host = new DataIslandInquiry(RunningContext).Get(RunningContext, hostKey);

                string imageListBfieldName = longTextBfield?.ImageListBfieldName;
                if (String.IsNullOrEmpty(imageListBfieldName))
                {
                    resultJson.AddValue("success", 0).AddValue("message", "不支持上传文件");
                    return;
                }

                FileListBfield fileListBfield = this.bentity.Get<FileListBfield>(imageListBfieldName);
                IFileBfield fileBfield = fileListBfield;

                attachment[bentitySpec.NameBfield.EntityFieldName] = Path.GetFileNameWithoutExtension(file.FileName);
                attachment[bentitySpec.ExtensionBfield.EntityFieldName] = Path.GetExtension(file.FileName).ToLowerInvariant();
                attachment[bentitySpec.MimeTypeBfield.EntityFieldName] = file.ContentType;

                // 验证文件类型
                if (!fileBfield.CheckFileType(RunningContext, bentitySpec.GetFileNameWithExtension(attachment)))
                {
                    resultJson.AddValue("success", 0).AddValue("message", "不允许的文件格式");
                    return;
                }

                Comb temporaryId = Comb.NewComb();
                await file.SaveAsAsync(Kernel.TempDir.GetFilePath(temporaryId));

                if (!fileBfield.CheckFileSize(RunningContext, file.FileName, file.ContentLength))
                {
                    if (file.ContentLength == 0)
                    {
                        resultJson.AddValue("success", 0).AddValue("message", String.Format("文件{0}大小不能为0", file.FileName));
                    }
                    else
                    {
                        resultJson.AddValue("success", 0).AddValue("message", String.Format("文件大小不能大于{0}", Formatter.MemorySizeCompact(fileBfield.GetSupportFileMaxSize(RunningContext, file.FileName))));
                    }
                    return;
                }

                int width = 0;
                int height = 0;
                // 压缩图片高度和宽度
                if (MimeTypeMapping.IsWebImage(file.ContentType))
                {
                    int targetWidth = fileBfield.GetImageWidthLimit(RunningContext), targetHeight = fileBfield.GetImageHeightLimit(RunningContext);
                    byte[] imageBytes = Util.ReadAllBytes(file.InputStream);
                    if (ImageUtil.Shrink(imageBytes, targetWidth, targetHeight, out byte[] newImageBytes, out int currentWidth, out int currentHeight))
                    {
                        File.WriteAllBytes(Kernel.TempDir.GetFilePath(temporaryId), newImageBytes);
                    }
                    width = currentWidth;
                    height = currentHeight;
                }

                // 重新计算文件的哈希值
                attachment[bentitySpec.BfieldBfield.EntityFieldName] = fileListBfield.Id;
                attachment[bentitySpec.SizeBfield.EntityFieldName] = file.InputStream.Length;
                file.InputStream.Position = 0;
                attachment[bentitySpec.HashBfield.EntityFieldName] = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, file.InputStream);
                // 索引
                attachment[bentitySpec.IndexBfield.EntitySicite.LocalIdFieldName] = temporaryId;
                attachment[bentitySpec.WidthBfield.EntityFieldName] = width;
                attachment[bentitySpec.HeightBfield.EntityFieldName] = height;
                attachment.SetDataKey(bentitySpec.HostBfield.EntityBicite, hostKey);

                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
                {
                    dataIslandBatcher.Create(attachment.DataKey, attachment.ToKeyValuePairs());
                    // 增加附件数
                    host[fileListBfield.EntityFieldName] = host.GetInt32(fileListBfield.EntityFieldName) + 1;
                    dataIslandBatcher.Modify(host.DataKey, host.ToKeyValuePairs());

                    dataIslandBatcher.Commit();
                }
                await RunningContext.SaveDataIslandAsync();

                resultJson.AddValue("success", 1)
                   .AddValue("url", FileGet.CreateUrl(RunningContext, attachment, withIsland: true).ToAbsoluteUrl(RunningContext, Request.PathBase))
                   .AddValue("alt", attachment.GetString(bentitySpec.NameBfield.EntityFieldName))
                   .AddValue("message", file.FileName);
            }

            #endregion

        }

        #endregion
    }
}