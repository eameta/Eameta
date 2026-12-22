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
using Ea.Security;
using Ea.UI;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Data.Field;
using Ea.Web.Data.File;
using Ea.Web.Resource;
using Ea.Web.Script;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// UEditor是由百度web前端研发部开发的所见即所得富文本web编辑器
    /// </summary>
    [Script(AfterImports = new string[] { "Ea.Web.Resources.ueditor.ueditor.config.js", "Ea.Web.Resources.ueditor.ueditor.all.js" })]
    public abstract class Ueditor : Control, IBfieldControl, IEdataControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const int DEFAULT_HEIGHT = 200;

        private static readonly string[] Tools_All = new string[]
                                                    {
                                                     "fullscreen", "source", "|", "undo", "redo", "|",
                                                     "bold", "italic", "underline", "fontborder", "strikethrough", "superscript", "subscript", "removeformat", "formatmatch", "autotypeset", "blockquote", "pasteplain", "|", "forecolor", "backcolor", "insertorderedlist", "insertunorderedlist", "selectall", "cleardoc", "|",
                                                     "rowspacingtop", "rowspacingbottom", "lineheight", "|",
                                                     "customstyle", "paragraph", "fontfamily", "fontsize", "|",
                                                     "directionalityltr", "directionalityrtl", "indent", "|",
                                                     "justifyleft", "justifycenter", "justifyright", "justifyjustify", "|", "touppercase", "tolowercase", "|",
                                                     "link", "unlink", "anchor", "|", "imagenone", "imageleft", "imageright", "imagecenter", "|",
                                                     "simpleupload", "insertimage", "emotion", "scrawl", "insertvideo", "attachment", "map", "insertframe", "insertcode", "pagebreak", "template", "background", "|",
                                                     "horizontal", "date", "time", "spechars", "wordimage", "|",
                                                     "inserttable", "deletetable", "insertparagraphbeforetable", "insertrow", "deleterow", "insertcol", "deletecol", "mergecells", "mergeright", "mergedown", "splittocells", "splittorows", "splittocols", "|",
                                                     "print", "preview", "searchreplace", "drafts"
                                                    };

        private static readonly string[] Tools_Normal = new string[]
                                                    {
                                                     "fullscreen", "source", "undo", "redo", "|",
                                                     "bold", "italic", "underline", "strikethrough", "removeformat", "autotypeset", "|", "horizontal", "insertorderedlist", "insertunorderedlist", "|",
                                                     "paragraph", "|",
                                                     "justifyleft", "justifycenter", "justifyright", "justifyjustify", "|",
                                                     "link", "unlink", "simpleupload", "insertimage", "insertvideo", "inserttable", "|",
                                                     "preview", "drafts"
                                                    };

        private static readonly string[] Tools_Phone = new string[] { "fullscreen", "source", "|", "simpleupload", "inserttable", "drafts" };

        private string afterCreateEditorJs;
        private string afterRenderEditorJs;

        /// <summary>
        /// 高度（为0表示自动为200高度）
        /// </summary>
        [XmlIgnoreValue(DEFAULT_HEIGHT)]
        public int Height
        {
            get;
            set;
        } = DEFAULT_HEIGHT;

        /// <summary>
        /// 宽度（为0表示整宽）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Width
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected Comb HostId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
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
        /// 
        /// </summary>
        protected string InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 编辑器创建后脚本（其中固化有editor变量）
        /// </summary>
        protected string AfterCreateEditorJs
        {
            get { return afterCreateEditorJs; }
            set { afterCreateEditorJs = value; }
        }

        /// <summary>
        /// 编辑器render方法执行完成后执行脚本（其中固化有editor变量）
        /// </summary>
        protected string AfterRenderEditorJs
        {
            get { return afterRenderEditorJs; }
            set { afterRenderEditorJs = value; }
        }

        /// <summary>
        /// 功能范围类型
        /// </summary>
        public UeditorFunctionRangeType FunctionRangeType
        {
            get;
            set;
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
        /// <returns></returns>
        private UeditorFunctionRangeType GetFunctionRangeType()
        {
            if (FunctionRangeType != UeditorFunctionRangeType.Auto)
            {
                return FunctionRangeType;
            }
            return UeditorFunctionRangeType.Normal;
        }

        #region 设计时界面

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            writer.RenderLinkStyleSheet(UrlBuilder.Create<Route>(Kernel)
                .Add(Route.PARAM_FILE, "themes/default/css/ueditor.css").ToAbsoluteUrl(RunningContext, Request));
            writer.AddAttribute(HtmlAttribute.Class, "edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-editor");
            writer.RenderBeginTag(HtmlTag.Div);

            RenderToolbar(writer);

            writer.AddStyleAttribute(HtmlStyle.Height, $"{(Height <= 0 ? 54: Height)}px");
            if (Width > 0)
            {
                writer.AddStyleAttribute(HtmlStyle.Width, $"{Width}px");
            }
            writer.AddAttribute(HtmlAttribute.Class, "edui-editor-iframeholder edui-default");
            writer.RenderBeginTag(HtmlTag.Div);
            writer.RenderEndTag();

            writer.RenderEndTag();

            // edui-default结束
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderToolbar(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "edui-editor-toolbarbox edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-editor-toolbarboxinner edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-toolbar edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-box edui-button edui-for-source edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-button-wrap edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-button-body edui-default");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "edui-box edui-icon edui-default");
            writer.RenderBeginTag(HtmlTag.Div);


            writer.RenderEndTag();

            writer.RenderEndTag();

            writer.RenderEndTag();

            writer.RenderEndTag();

            writer.RenderEndTag();

            writer.RenderEndTag();

            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            // 编辑区
            // 这里如果直接用writer.RenderBeginTag(HtmlTextWriterTag.Script)的方式，会导致编辑内容前后被自动增加若干制表符、换行等
            // 所以采用直接写文本的方式实现
            // 例如：<script id="ctl04_ctl34" name="ctl04$ctl34" type="text/plain" style="height:400px;width:100%;">

            StringBuilder contentHeadBuilder = new StringBuilder("<script")
               .AppendFormat(" id=\"{0}\"", ClientId)
               .AppendFormat(" name=\"{0}\"", UniqueId)
               .Append(" type=\"text/plain\"");
            contentHeadBuilder.Append(" style=\"")
               .AppendFormat("height:{0}px;", Height);
            if (Width > 0)
            {
                contentHeadBuilder.AppendFormat("width:{0}px;", Width);
            }
            else
            {
                contentHeadBuilder.Append("width:100%;");
            }
            contentHeadBuilder.Append("\"").Append(">");
            writer.Write(contentHeadBuilder.ToString());
            // 内容
            if (!String.IsNullOrEmpty(InitialValue))
            {
                writer.Write(InitialValue);
            }
            writer.Write("</script>");

            List<string> tools;
            if (Request.Support.IsMobile)
            {
                tools = new List<string>(Tools_Phone);
            }
            else
            {
                switch (GetFunctionRangeType())
                {
                    case UeditorFunctionRangeType.All:
                        tools = new List<string>(Tools_All);
                        break;

                    case UeditorFunctionRangeType.Normal:
                        tools = new List<string>(Tools_Normal);
                        break;

                    default:
                        tools = new List<string>(Tools_Normal);
                        break;
                }
            }

            // 设置排除工具
            if (!(string.IsNullOrEmpty(EntityName) || string.IsNullOrEmpty(BfieldName)))
            {
                AbstractLongTextBfield longTextBfield = GetBentity(EntityName).Get<AbstractLongTextBfield>(BfieldName);
                if (String.IsNullOrEmpty(longTextBfield.ImageListBfieldName))
                {
                    tools.Remove("simpleupload");
                    tools.Remove("insertimage");
                    tools.Remove("scrawl");
                    tools.Remove("wordimage");
                }
                if (String.IsNullOrEmpty(longTextBfield.VideoListBfieldName))
                {
                    tools.Remove("insertvideo");
                }
                if (String.IsNullOrEmpty(longTextBfield.FileListBfieldName))
                {
                    tools.Remove("attachment");
                }
            }

            // 
            JsonObject ueditorConfigJson = new JsonObject()
               .AddValue("serverUrl", GetServerUrl())
               .Add("toolbars", new JsonArray().Add(new JsonArray().AddRange(tools)));

            JavascriptBuilder javascriptBuilder = new JavascriptBuilder()
               .Append($"let editor = window['{ClientId}_for_submit'] = UE.getEditor('{ClientId}', {ueditorConfigJson.ToJsonString()});")
               .Append(AfterCreateEditorJs);
            if (!String.IsNullOrEmpty(AfterRenderEditorJs))
            {
                javascriptBuilder.Append($"editor.addListener('ready', function( editor ) {{ {AfterRenderEditorJs} }});");
            }
            // 退出事件
            javascriptBuilder.Append($"window['{ClientId}_Unload']=function(){{UE.delEditor('{ClientId}');}};");
            javascriptBuilder.Append($"Ea.Pages.bindUnloadEvent(null,'{ClientId}_Unload');");

            Script.RegisterAfterJs(javascriptBuilder, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetServerUrl()
        {
            return UrlBuilder.Create<Server>(Kernel)
               .Add(WebConfiguration.GetCurrent(Kernel).DataIslandParamName, DataIsland.Id)
               .Add(Server.PARAM_ENTITY, EntityName)
               .Add(Server.PARAM_BFIELD, BfieldName)
               .Add(Server.PARAM_HOST_ID, HostId)
               .ToAbsoluteUrl(RunningContext, Request);
        }

        /// <summary>
        /// 尝试获取回发值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostbackValue(out string value)
        {
            return Form.TryGet(UniqueId, out value);
        }

        /// <summary>
        /// 尝试获取回发值
        /// </summary>
        /// <returns></returns>
        public string GetPostbackValue()
        {
            return Form.Get<string>(UniqueId);
        }

        #region 文件路由（处理对静态文件的请求）

        /// <summary>
        /// 文件路由（处理对静态文件的请求）
        /// </summary>
        [QueryString(PARAM_FILE, typeof(string), true)]
        [ModuleCheckSkip]
        [GuidAttribute("b4429703-fc07-4109-b18f-8caa04d765ea")] //039742b407fc0941b18f8caa04d765ea
        internal sealed class Route : AbstractAsyncHttpHandler
        {
            public const string PARAM_FILE = "file";

            /// <summary>
            /// 
            /// </summary>
            protected override async Task ProcessRequestAsync()
            {
                string file = QueryString.Get<string>(PARAM_FILE);
                await TransferFile(file);
            }

            #region 传输文件

            /// <summary>
            /// 传输文件
            /// </summary>
            /// <param name="filePath"></param>
            private async Task TransferFile(string filePath)
            {
                // 修正路径
                // 因为资源文件编译时，会把文件夹的中划线处理为下划线，所以这里特殊进行转换
                if (filePath.Contains("/"))
                {
                    string directoryPath = filePath.Substring(0, filePath.LastIndexOf('/'));
                    if (directoryPath.Contains("-"))
                    {
                        filePath = directoryPath.Replace('-', '_') + filePath.Substring(directoryPath.Length);
                    }
                }

                // 去掉?后面的参数部分（包括?），参数部分主要是为了清除缓存的，没有实际用处
                int questionIndex = filePath.IndexOf('?');
                if (questionIndex >= 0)
                {
                    filePath = filePath.Substring(0, questionIndex);
                }

                await Transfer("Ea.Web.Resources.ueditor." + filePath.Replace('/', '.'));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="resourceName"></param>
            private async Task Transfer(string resourceName)
            {
                string extension = Path.GetExtension(resourceName);
                string mimeType;
                if (!Service<IMimeTypeMappingService>().TryGetByExtension(extension, out mimeType))
                {
                    mimeType = MimeTypeMapping.APPLICATION_X_MSDOWNLOAD;
                }

                WebResource webResource = new WebResource(Kernel, GetType().Assembly, resourceName, mimeType, null, false);
                await GetWebResource.TransferAsync(RunningContext, HttpContext, webResource, true);
            }

            #endregion
        }

        #endregion

        #region 服务器端处理

        /// <summary>
        /// 服务器端处理
        /// </summary>
        [QueryString(PARAM_ACTION, typeof(string), true)]
        [GuidAttribute("b3429703-c8ac-42d4-882f-c00e01d54ba5")] //039742b3acc8d442882fc00e01d54ba5
        internal sealed class Server : AbstractHttpHandler
        {
            public const string PARAM_ENTITY = "entity";
            public const string PARAM_BFIELD = "bfield";
            public const string PARAM_HOST_ID = "host";
            public const string PARAM_ACTION = "action";

            private const string UPLOAD_FIELD_NAME = "ueditor_Upload_Field";

            private Comb hostId;
            private string entityName;
            private Bentity bentity;
            private string bfieldName;
            private AbstractLongTextBfield longTextBfield;
            private string action;

            private JsonObject resultJson;

            /// <summary>
            /// 
            /// </summary>
            protected override void ProcessRequest()
            {
                resultJson = new JsonObject();

                try
                {
                    hostId = QueryString.Get(PARAM_HOST_ID, Comb.Empty);
                    entityName = QueryString.Get(PARAM_ENTITY, (string)null);
                    bfieldName = QueryString.Get(PARAM_BFIELD, (string)null);
                    action = QueryString.Get<string>(PARAM_ACTION);

                    if (!String.IsNullOrEmpty(entityName))
                    {
                        bentity = GetBentity(entityName);
                    }
                    if (bentity != null && !String.IsNullOrEmpty(bfieldName))
                    {
                        longTextBfield = bentity.Get<AbstractLongTextBfield>(bfieldName);
                    }

                    switch (action)
                    {
                        case "config":
                            OnConfig();
                            break;

                        case "uploadimage":
                            OnUpload(FileType.Image);
                            break;

                        case "uploadfile":
                            OnUpload(FileType.Attachment);
                            break;

                        case "uploadvideo":
                            OnUpload(FileType.Video);
                            break;

                        case "listimage":
                            OnList(FileType.Image);
                            break;

                        case "listfile":
                            OnList(FileType.Attachment);
                            break;

                        case "uploadscrawl":
                            OnUploadScrawl();
                            break;

                        default:
                            Return404("Not found " + HttpContext.Request.UnrewritedUrl);
                            return;
                    }
                }
                catch (ThreadAbortException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    resultJson.AddValue("error", EaException.MessageAndStack(ex));
                }

                ReturnJson(resultJson);
            }

            /// <summary>
            /// 
            /// </summary>
            private void OnConfig()
            {
                if (longTextBfield != null)
                {
                    ApplicationCustom globalRestriction = ApplicationCustom.Get(RunningContext);

                    long imageMaxSize, videoMaxSize, attachmentMaxSize;
                    IEnumerable<string> imageFileTypes, videoFileTypes, attachmentFileTypes;
                    if (String.IsNullOrEmpty(longTextBfield.ImageListBfieldName))
                    {
                        imageMaxSize = globalRestriction.GetImageMaxSize();
                        imageFileTypes = globalRestriction.GetImageTypes();
                    }
                    else
                    {
                        IFileBfield imageElement = (IFileBfield)bentity.Get(longTextBfield.ImageListBfieldName);
                        imageMaxSize = imageElement.GetSupportFileMaxSize(RunningContext, FileKind.Image);
                        imageFileTypes = imageElement.GetSupportFileExtensions(RunningContext);
                    }

                    if (String.IsNullOrEmpty(longTextBfield.VideoListBfieldName))
                    {
                        videoMaxSize = globalRestriction.GetVideoMaxSize();
                        videoFileTypes = globalRestriction.GetVideoTypes();
                    }
                    else
                    {
                        IFileBfield videoElement = (IFileBfield)bentity.Get(longTextBfield.VideoListBfieldName);
                        videoMaxSize = videoElement.GetSupportFileMaxSize(RunningContext, FileKind.Video);
                        videoFileTypes = videoElement.GetSupportFileExtensions(RunningContext);
                    }

                    if (String.IsNullOrEmpty(longTextBfield.FileListBfieldName))
                    {
                        attachmentMaxSize = globalRestriction.GetFileMaxSize();
                        attachmentFileTypes = globalRestriction.GetFileTypes();
                    }
                    else
                    {
                        IFileBfield attachmentElement = (IFileBfield)bentity.Get(longTextBfield.FileListBfieldName);
                        attachmentMaxSize = attachmentElement.GetSupportFileMaxSize(RunningContext, FileKind.Default);
                        attachmentFileTypes = attachmentElement.GetSupportFileExtensions(RunningContext);
                    }

                    resultJson.AddValue("imageActionName", "uploadimage")
                       .AddValue("imageFieldName", UPLOAD_FIELD_NAME)
                       .AddValue("imageUrlPrefix", String.Empty)
                       .AddValue("imageMaxSize", imageMaxSize * 1024L)
                       .Add("imageAllowFiles", new JsonArray().AddRange(imageFileTypes))
                       // imageCompressEnable必须为true，且imageCompressBorder也必须设置，否则wordimage功能不正常，无法上传文件
                       .AddValue("imageCompressEnable", true)
                       .AddValue("imageCompressBorder", 1600)
                       .AddValue("imageManagerActionName", "listimage")
                       .AddValue("imageManagerUrlPrefix", String.Empty)
                       .Add("imageManagerAllowFiles", new JsonArray().AddRange(imageFileTypes))

                       .AddValue("scrawlActionName", "uploadscrawl")
                       .AddValue("scrawlFieldName", UPLOAD_FIELD_NAME)
                       .AddValue("scrawlUrlPrefix", String.Empty)

                       .AddValue("fileActionName", "uploadfile")
                       .AddValue("fileFieldName", UPLOAD_FIELD_NAME)
                       .AddValue("fileUrlPrefix", String.Empty)
                       .AddValue("fileMaxSize", attachmentMaxSize * 1024L)
                       .Add("fileAllowFiles", new JsonArray().AddRange(attachmentFileTypes))
                       .AddValue("fileManagerActionName", "listfile")
                       .AddValue("fileManagerUrlPrefix", String.Empty)
                       .Add("fileManagerAllowFiles", new JsonArray().AddRange(attachmentFileTypes))

                       .AddValue("videoActionName", "uploadvideo")
                       .AddValue("videoFieldName", UPLOAD_FIELD_NAME)
                       .AddValue("videoUrlPrefix", String.Empty)
                       .AddValue("videoMaxSize", videoMaxSize * 1024L)
                       .Add("videoAllowFiles", new JsonArray().AddRange(videoFileTypes));
                }
            }

            /// <summary>
            /// 文件类型
            /// </summary>
            private enum FileType
            {
                Image,
                Attachment,
                Video
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="fileType"></param>
            /// <returns></returns>
            private string GetBizFileListName(FileType fileType)
            {
                switch (fileType)
                {
                    case FileType.Attachment:
                        return longTextBfield.FileListBfieldName;

                    case FileType.Image:
                        return longTextBfield.ImageListBfieldName;

                    case FileType.Video:
                        return longTextBfield.VideoListBfieldName;

                    default:
                        return null;
                }
            }

            #region 处理上传

            /// <summary>
            /// 处理上传
            /// </summary>
            /// <param name="fileType"></param>
            private void OnUpload(FileType fileType)
            {
                HttpFile file = HttpContext.Request.Files[UPLOAD_FIELD_NAME];
                BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
                Bentity bentity = bentitySpec.Bentity;
                Edata attachment = bentity.CreateNew(RunningContext, Comb.NewComb());
                DataKey hostKey = new DataKey(GetEntity(entityName).Sn, hostId);
                Edata host = new DataIslandInquiry(RunningContext).Get(RunningContext, hostKey);

                string bizFileListName = GetBizFileListName(fileType);
                if (String.IsNullOrEmpty(bizFileListName))
                {
                    resultJson.AddValue("state", "不支持上传文件");
                    return;
                }
                FileListBfield bizFileList = this.bentity.Get<FileListBfield>(bizFileListName);
                IFileBfield bizFile = bizFileList;

                attachment[bentitySpec.NameBfield.EntityFieldName] = file.FileName;
                attachment[bentitySpec.ExtensionBfield.EntityFieldName] = Path.GetExtension(file.FileName).ToLowerInvariant();
                attachment[bentitySpec.MimeTypeBfield.EntityFieldName] = file.ContentType;

                // 验证文件类型
                if (!bizFile.CheckFileType(RunningContext, bentitySpec.GetFileNameWithExtension(attachment)))
                {
                    resultJson.AddValue("state", "不允许的文件格式");
                    return;
                }

                Comb temporaryId = Comb.NewComb();
                file.SaveAs(Kernel.TempDir.GetFilePath(temporaryId));

                if (!bizFile.CheckFileSize(RunningContext, file.FileName, file.ContentLength))
                {
                    if (file.ContentLength == 0)
                    {
                        resultJson.AddValue("state", String.Format("文件{0}大小不能为0", file.FileName));
                    }
                    else
                    {
                        resultJson.AddValue("state", String.Format("文件大小不能大于{0}", Formatter.MemorySizeCompact(bizFile.GetSupportFileMaxSize(RunningContext, file.FileName))));
                    }
                    return;
                }

                int width = 0;
                int height = 0;
                // 压缩图片高度和宽度
                if (MimeTypeMapping.IsWebImage(file.ContentType))
                {
                    int targetWidth = bizFile.GetImageWidthLimit(RunningContext), targetHeight = bizFile.GetImageHeightLimit(RunningContext);
                    byte[] imageBytes = Util.ReadAllBytes(file.InputStream);
                    if (ImageUtil.Shrink(imageBytes, targetWidth, targetHeight, out byte[] newImageBytes, out int currentWidth, out int currentHeight))
                    {
                        File.WriteAllBytes(Kernel.TempDir.GetFilePath(temporaryId), newImageBytes);
                    }
                    width = currentWidth;
                    height = currentHeight;
                }

                // 重新计算文件的哈希值
                attachment[bentitySpec.BfieldBfield.EntityFieldName] = bizFileList.Id;
                attachment[bentitySpec.SizeBfield.EntityFieldName] = file.InputStream.Length;
                file.InputStream.Position = 0;
                attachment[bentitySpec.HashBfield.EntityFieldName] = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, file.InputStream);
                attachment[bentitySpec.IndexBfield.EntitySicite.LocalIdFieldName] = temporaryId;
                attachment[bentitySpec.WidthBfield.EntityFieldName] = width;
                attachment[bentitySpec.HeightBfield.EntityFieldName] = height;
                attachment.SetDataKey(bentitySpec.HostBfield.EntityBicite, hostKey);

                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
                {
                    dataIslandBatcher.Create(attachment.DataKey, attachment.ToKeyValuePairs());
                    // 增加附件数
                    host[bizFileList.EntityFieldName] = host.GetInt32(bizFileList.EntityFieldName) + 1;
                    dataIslandBatcher.Modify(host.DataKey, host.ToKeyValuePairs());

                    dataIslandBatcher.Commit();
                }
                RunningContext.SaveDataIsland();

                resultJson.AddValue("state", "SUCCESS")
                   .AddValue("url", FileGet.CreateUrl(RunningContext, attachment, withIsland: true).ToAbsoluteUrl(RunningContext, Request.PathBase))
                   .AddValue("title", file.FileName)
                   .AddValue("original", file.FileName);
            }

            #endregion

            #region 图片列表

            /// <summary>
            /// 图片列表
            /// </summary>
            /// <param name="fileType"></param>
            private void OnList(FileType fileType)
            {
                string bizFileListName = GetBizFileListName(fileType);
                if (String.IsNullOrEmpty(bizFileListName))
                {
                    resultJson.AddValue("state", "不支持图片列表");
                    return;
                }

                FileListBfield bizFileList = bentity.Get<FileListBfield>(bizFileListName);
                DataKey hostKey = new DataKey(GetEntity(entityName).Sn, hostId);

                int start = QueryString.Get("start", 0);
                int size = QueryString.Get("size", 10);

                int total = 0;
                JsonArray fileNames = new JsonArray();
                foreach (Edata fileData in Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>().GetAll(RunningContext, hostKey, bizFileList.Id))
                {
                    total++;
                    fileNames.Add(new JsonObject().AddValue("url", FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase)));
                }

                resultJson.AddValue("state", "SUCCESS")
                   .Add("list", fileNames)
                   .AddValue("start", start)
                   .AddValue("size", size)
                   .AddValue("total", total);
            }

            #endregion

            #region 处理上传涂鸦

            /// <summary>
            /// 处理上传涂鸦
            /// </summary>
            private void OnUploadScrawl()
            {
                string bizFileListName = GetBizFileListName(FileType.Image);
                if (String.IsNullOrEmpty(bizFileListName))
                {
                    resultJson.AddValue("state", "不支持上传涂鸦");
                    return;
                }

                BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
                Edata attachment = bentitySpec.Bentity.CreateNew(RunningContext, Comb.NewComb());
                DataKey hostKey = new DataKey(GetEntity(entityName).Sn, hostId);
                Edata host = new DataIslandInquiry(RunningContext).Get(RunningContext, hostKey);

                FileListBfield bizFileList = bentity.Get<FileListBfield>(bizFileListName);
                IFileBfield bizFile = bizFileList;

                attachment[bentitySpec.NameBfield.EntityFieldName] = "scrawl.png";
                attachment[bentitySpec.ExtensionBfield.EntityFieldName] = ".png";
                attachment[bentitySpec.MimeTypeBfield.EntityFieldName] = "image/png";

                Comb temporaryId = Comb.NewComb();
                byte[] fileBytes = Convert.FromBase64String(Request.Form.GetString(UPLOAD_FIELD_NAME));

                if (!bizFile.CheckFileSize(RunningContext, "scrawl.png", fileBytes.LongLength))
                {
                    if (fileBytes.LongLength == 0)
                    {
                        resultJson.AddValue("state", "涂鸦大小不能为0");
                    }
                    else
                    {
                        resultJson.AddValue("state", String.Format("涂鸦大小不能大于{0}", Formatter.MemorySizeCompact(bizFile.GetSupportFileMaxSize(RunningContext, "scrawl.png"))));
                    }
                    return;
                }

                File.WriteAllBytes(Kernel.TempDir.GetFilePath(temporaryId), fileBytes);
                // 重新计算文件的哈希值
                attachment[bentitySpec.BfieldBfield.EntityFieldName] = bizFileList.Id;
                attachment[bentitySpec.SizeBfield.EntityFieldName] = fileBytes.Length;
                attachment[bentitySpec.HashBfield.EntityFieldName] = HashUtil.Compute(HashType.Sha1, BinaryFormatType.ZBase32, fileBytes);
                attachment[bentitySpec.IndexBfield.EntitySicite.LocalIdFieldName] = temporaryId;
                attachment.SetDataKey(bentitySpec.HostBfield.EntityBicite, hostKey);

                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
                {
                    dataIslandBatcher.Create(attachment.DataKey, attachment.ToKeyValuePairs());
                    // 增加附件数
                    host[bizFileList.EntityFieldName] = host.GetInt32(bizFileList.EntityFieldName) + 1;
                    dataIslandBatcher.Modify(host.DataKey, host.ToKeyValuePairs());

                    dataIslandBatcher.Commit();
                }
                RunningContext.SaveDataIsland();

                resultJson.AddValue("state", "SUCCESS")
                   .AddValue("url", FileGet.CreateUrl(RunningContext, attachment).ToAbsoluteUrl(RunningContext, Request.PathBase))
                   .AddValue("title", "scrawl.png")
                   .AddValue("original", "scrawl.png");
            }

            #endregion
        }

        #endregion
    }
}
