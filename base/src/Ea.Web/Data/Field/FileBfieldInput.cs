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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.Upload;
using Ea.Web.UI;
using Ea.Web.Data.File;
using Ea.Xml;
using Ea.Data.Island;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summar
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractFileBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.File))]
    [XmlSerializable]
    [GuidAttribute("0d046d03-cd5a-45c2-9b2a-3110104b3f62")] //036d040d5acdc2459b2a3110104b3f62
    public sealed class FileBfieldInput : AbstractBfieldHtmlContainerElementControl<AbstractFileBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public FileBfieldInput()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;

            if (CssName.IsEmpty())
            {
                AddCss(Bfield.AppearanceStyle == FileAppearanceStyle.Item ? FileControlCssName.FileListInput: FileControlCssName.FileThumbInput);
            }

            Edata host = GetEdata(DataContext);

            FileBfieldInputClientOptions clientOptions = new FileBfieldInputClientOptions();
            clientOptions.EntitySn = Bfield.Parent.Entity.Sn;
            clientOptions.BfieldId = Bfield.Id;
            clientOptions.Container = ClientId;
            clientOptions.UniqueId = UniqueId;
            // 上传的处理页面
            clientOptions.UploadUrl = UrlBuilder.Create<FileBfieldUpload>(Kernel)
                .Add(FileBfieldUpload.PARAM_BFIELD, Bfield.Id)
                .Add(FileBfieldUpload.PARAM_HOST, host.Id)
                .ToAbsoluteUrl(RunningContext, Request);
            clientOptions.Accept = CUtil.Join(Bfield.GetAccepts(RunningContext), Formatter.COMMA);
            clientOptions.Current = GetInitialValue();
            clientOptions.AppearanceStyle = Bfield.AppearanceStyle;

            ApplicationCustom applicationCustom = ApplicationCustom.Get(RunningContext);
            clientOptions.MaxFileSize = applicationCustom.GetFileMaxSize();
            clientOptions.ImageMaxSize = applicationCustom.GetImageMaxSize();
            clientOptions.VideoMaxSize = applicationCustom.GetVideoMaxSize();
            clientOptions.ImageTypes = string.Join(",", applicationCustom.GetImageTypes());
            clientOptions.VideoTypes = string.Join(",", applicationCustom.GetVideoTypes());

            UploadConfiguration uploadConfiguration = UploadConfiguration.GetCurrent();
            clientOptions.ChunkSize = uploadConfiguration.ChunkSize;
            clientOptions.ChunkThreshold = uploadConfiguration.ChunkThreshold;
            clientOptions.ChunkRetry = uploadConfiguration.ChunkRetry;

            Script.RegisterAfterJs(new JavascriptBuilder().Append("Ea.Data.FileBfield(")
                                              .Append(JsonUtil.Serialize(Kernel, clientOptions))
                                              .Append(");"));
        }

        #region 设计呈现

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();
            if (CssName.IsEmpty())
            {
                AddCss(FileControlCssName.FileListInput);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildrenOnDesigning(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "list-view");
            writer.RenderBeginTag(HtmlTag.Div);

            writer.AddAttribute(HtmlAttribute.Class, "list-unstyled");
            writer.RenderBeginTag(HtmlTag.Ul);

            writer.RenderBeginTag(HtmlTag.Li);

            // file-type-icon
            writer.Write("<svg class=\"file-type-icon\" viewBox=\"0 0 32 32\" fill=\"none\" stroke=\"currentcolor\" stroke-linecap=\"round\" stroke-linejoin=\"round\" stroke-width=\"2\"><path d=\"M20 24 L12 16 2 26 2 2 30 2 30 24 M16 20 L22 14 30 22 30 30 2 30 2 24\"></path><circle cx=\"10\" cy=\"9\" r=\"3\"></circle></svg>");

            // file-name
            writer.AddAttribute(HtmlAttribute.Class, "file-name");
            writer.RenderBeginTag(HtmlTag.Span);
            writer.Write("易元Eametea范例文件.png");
            writer.RenderEndTag();

            // size
            writer.AddAttribute(HtmlAttribute.Class, "size");
            writer.RenderBeginTag(HtmlTag.Span);
            writer.Write("201KB");
            writer.RenderEndTag();

            // btn-del
            writer.AddAttribute(HtmlAttribute.Class, "btn-close btn-mini");
            writer.AddAttribute(HtmlAttribute.Href, JsUtil.HREF_JS_VOID0);
            writer.RenderBeginTag(HtmlTag.A);
            writer.RenderEndTag();

            // </li>
            writer.RenderEndTag();

            // </ul>
            writer.RenderEndTag();

            // </div>
            writer.RenderEndTag();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private UploadFile GetInitialValue()
        {
            string jsonString;
            if (Form.TryGet(UniqueId, out jsonString))
            {
                if (string.IsNullOrEmpty(jsonString))
                {
                    return null;
                }

                UploadFile[] uploadFiles = JsonUtil.DeserializeArray<UploadFile>(Kernel, jsonString);
                return uploadFiles.Length > 0 ? uploadFiles[0] : null;
            }

            Edata host = GetEdata(DataContext);
            Comb fileId = host.GetComb(Bfield.EntityFieldName);
            if (fileId != Comb.Empty)
            {
                BentityFileBentitySpec bentityFileSpecification = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
                Edata fileData;
                if (Inquiry.TryGet(RunningContext, bentityFileSpecification.EntityName, fileId, out fileData))
                {
                    return UploadFile.CreateByAttachment(RunningContext, fileData, Request);
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            string uploadFilesJsonString;
            if (!Form.TryGet(UniqueId, out uploadFilesJsonString))
            {
                return;
            }
            UploadFile[] uploadFiles = JsonUtil.DeserializeArray<UploadFile>(Kernel, uploadFilesJsonString);
            UploadFile uploadFile = uploadFiles.Length == 0 ? null : uploadFiles[0];

            BentityFileBentitySpec bentityFileBentitySpec = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            Edata host = DataContext.Get<Edata>(DataName);

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                if (uploadFile == null)
                {
                    // 删除附件
                    foreach (Edata old in bentityFileBentitySpec.GetAll(RunningContext, host.DataKey, Bfield.Id))
                    {
                        dataIslandBatcher.Delete(old.DataKey, old.ToKeyValuePairs());
                    }
                    host[Bfield.EntityFieldName] = Comb.Empty;
                }
                else
                {
                    host[Bfield.EntityFieldName] = uploadFile.AttachmentId;
                }

                dataIslandBatcher.Modify(host.DataKey, host.ToKeyValuePairs());
                dataIslandBatcher.Commit();
            }
        }
    }
}
