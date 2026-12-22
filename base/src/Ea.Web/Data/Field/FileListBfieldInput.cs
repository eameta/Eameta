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
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AbstractFileListBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.File))]
    [XmlSerializable]
    [GuidAttribute("47f66c03-8cc6-4fe2-b2e8-1c67bf56e401")] //036cf647c68ce24fb2e81c67bf56e401
    public sealed class FileListBfieldInput : AbstractBfieldHtmlContainerElementControl<AbstractFileListBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public FileListBfieldInput()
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
                AddCss(Bfield.AppearanceStyle == FileListAppearanceStyle.Item? FileControlCssName.FileListInput: FileControlCssName.FileListThumbInput);
            }

            Edata host = GetEdata(DataContext);

            FileListBfieldInputClientOptions clientOptions = new FileListBfieldInputClientOptions();
            clientOptions.EntitySn = Bfield.Parent.Entity.Sn;
            clientOptions.BfieldId = Bfield.Id;
            clientOptions.Container = ClientId;
            clientOptions.UniqueId = UniqueId;
            clientOptions.Accept = CUtil.Join(Bfield.GetAccept(RunningContext), Formatter.COMMA);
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

            // 上传的处理页面
            clientOptions.UploadUrl = UrlBuilder.Create<FileBfieldUpload>(Kernel)
                .Add(FileBfieldUpload.PARAM_BFIELD, Bfield.Id)
                .Add(FileBfieldUpload.PARAM_HOST, host.Id)
                .ToAbsoluteUrl(RunningContext, Request);

            // 
            SetInitialValue(clientOptions);

            Script.RegisterAfterJs(new JavascriptBuilder().Append("Ea.Data.FileListBfield(")
                                              .Append(JsonUtil.Serialize(Kernel, clientOptions))
                                              .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientOptions"></param>
        private void SetInitialValue(FileListBfieldInputClientOptions clientOptions)
        {
            string jsonString;
            if (Form.TryGet(UniqueId, out jsonString))
            {
                if(!string.IsNullOrEmpty(jsonString))
                {
                    clientOptions.Currents.AddRange(JsonUtil.DeserializeArray<UploadFile>(Kernel, jsonString));
                }
                return;
            }

            Edata host = DataContext.Get<Edata>(DataName);
            int fileCount = host.GetInt32(Bfield.EntityFieldName);
            if (fileCount > 0)
            {
                foreach (Edata fileData in Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>().GetAll(RunningContext, host.DataKey, Bfield.Id))
                {
                    clientOptions.Currents.Add(UploadFile.CreateByAttachment(RunningContext, fileData, Request));
                }
            }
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

            BentityFileBentitySpec specification = Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            Edata host = DataContext.Get<Edata>(DataName);

            Dictionary<Comb, Edata> existeds = new Dictionary<Comb, Edata>();
            foreach (Edata old in specification.GetAll(RunningContext, host.DataKey, Bfield.Id))
            {
                existeds.Add(old.Id, old);
            }

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {

                // 处理新增和不变
                foreach (UploadFile uploadFile in uploadFiles)
                {
                    if (!uploadFile.AttachmentId.IsEmpty)
                    {
                        // 去掉仍然存在的
                        existeds.Remove(uploadFile.AttachmentId);
                    }
                    else
                    {
                        Edata attachment = uploadFile.CreateAttachment(RunningContext);
                        attachment.SetDataKey(specification.HostBfield.EntityBicite, host.DataKey);
                        attachment[specification.BfieldBfield.EntityFieldName] = Bfield.Id;

                        dataIslandBatcher.Create(attachment.DataKey, attachment.ToKeyValuePairs());
                    }
                }

                // 处理删除不存在
                foreach (Edata attachment in existeds.Values)
                {
                    dataIslandBatcher.Delete(attachment.DataKey, attachment.ToKeyValuePairs());
                }

                host[Bfield.EntityFieldName] = uploadFiles.Length;
                dataIslandBatcher.Modify(host.DataKey, host.ToKeyValuePairs());

                dataIslandBatcher.Commit();
            }
            RunningContext.SaveDataIsland();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {
                writer.AddAttribute(HtmlAttribute.Class, Css.CssName.ToString(RunningContext, BtnCssName.Btn, BtnCssName.BtnOutlineSecondary, BtnCssName.BtnSmall));
                writer.RenderBeginTag(HtmlTag.Span);
                writer.Write("上传文件..");
                writer.RenderEndTag();
            }
            else
            {
                base.RenderChildren(writer);
            }
        }
    }
}
