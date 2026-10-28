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
using Ea.FileStoring;
using Ea.Json;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.File
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2aab9703-1dfe-4391-a6b3-de4a81becd00")] //0397ab2afe1d9143a6b3de4a81becd00
    public sealed class FileViewHyperlink: AbstractHtmlA, IEdataControl
    {
        string imageFileName;
        string imageSrc;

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
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EnableHistory
        {
            get => false;
            set {}
        }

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
        protected override void PreRendering()
        {
            base.PreRendering();

            BentityFileBentitySpec bentitySpec = BentitySpec.Get<BentityFileBentitySpec>(RunningContext);
            Edata fileData = GetEdata(DataContext);
            string extension = fileData.GetString(bentitySpec.ExtensionBfield.EntityFieldName);

            switch (extension)
            {
                case FileExtension.PDF:
                    ProcessPdf(fileData);
                    return;

                case FileExtension.OFD:
                    ProcessOfd(fileData);
                    return;

                case FileExtension.GIF:
                case FileExtension.JPE:
                case FileExtension.JPG:
                case FileExtension.JPEG:
                case FileExtension.PNG:
                case FileExtension.WEBP:
                    ProcessImage(bentitySpec, fileData);
                    return;

                case FileExtension.MP3:
                case FileExtension.MP4:
                case FileExtension.OGG:
                case FileExtension.WAV:
                case FileExtension.WEBM:
                    ProcessVideo(bentitySpec, fileData);
                    return;

                case FileExtension.DOCX:
                case FileExtension.MD:
                case FileExtension.PPTX:
                case FileExtension.TXT:
                case FileExtension.XLSX:
                    ProcessJitViewer(fileData);
                    return;

                case FileExtension.DOC:
                    ProcessDoc(bentitySpec, fileData);
                    return;
            }

            // 不可查看
            Visible = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileData"></param>
        private void ProcessPdf(Edata fileData)
        {
            SetTarget(AnchorTarget.Modal);
            SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);
            SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder("pdf/3.39.0/web/viewer.html");
            urlBuilder.Add("file", FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase));
            Href = urlBuilder.ToAbsoluteUrl(RunningContext, Request.PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileData"></param>
        private void ProcessOfd(Edata fileData)
        {
            SetTarget(AnchorTarget.Modal);
            SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);
            SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder("ofdview/1.7.0/ofdview.html");
            urlBuilder.Add("file", FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase));
            Href = urlBuilder.ToAbsoluteUrl(RunningContext, Request.PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="fileData"></param>
        private void ProcessImage(BentityFileBentitySpec bentitySpec, Edata fileData)
        {
            UsualTarget = AnchorTarget.Self;
            Href = JsUtil.HREF_JS_VOID0;
            imageSrc = FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase);
            JavascriptBuilder js = new JavascriptBuilder("new Viewer(document.getElementById(").String($"{ClientId}_").Append(")")
                .Comma("{url:'ea-src'}")
                .RightBracketSemicolon()
                .Append($"$('#{ClientId}_').click();");
            AddAttribute("onclick", js.ToString());
            imageFileName = bentitySpec.GetFileNameWithExtension(fileData);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="fileData"></param>
        private void ProcessVideo(BentityFileBentitySpec bentitySpec, Edata fileData)
        {
            SetTarget(AnchorTarget.Modal);
            SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);
            SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder("video.html");
            urlBuilder.Add("url", FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase))
                .Add("ext", fileData.GetString(bentitySpec.ExtensionBfield.EntityFieldName));
            Href = urlBuilder.ToAbsoluteUrl(RunningContext, Request.PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileData"></param>
        private void ProcessJitViewer(Edata fileData)
        {
            SetTarget(AnchorTarget.Modal);
            SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);
            Href = JitViewer.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="fileData"></param>
        private void ProcessDoc(BentityFileBentitySpec bentitySpec, Edata fileData)
        {
            SetTarget(AnchorTarget.Modal);
            SetModal(ModalSize.ExtraLarge, ModalReturnAction.None);
            SimpleUrlBuilder urlBuilder = new SimpleUrlBuilder("office-oxide-wasm/0.1.2/preview.html");
            urlBuilder.Add("url", FileGet.CreateUrl(RunningContext, fileData).ToAbsoluteUrl(RunningContext, Request.PathBase))
                .Add("ext", fileData.GetString(bentitySpec.ExtensionBfield.EntityFieldName));
            Href = urlBuilder.ToAbsoluteUrl(RunningContext, Request.PathBase);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);

            // 点击链接查看图片功能需要加一个隐藏的图片元素作为载体
            if (!string.IsNullOrEmpty(imageSrc))
            {
                writer.AddAttribute(HtmlAttribute.Id, $"{ClientId}_");
                writer.AddStyleAttribute(HtmlStyle.Display, HtmlStyleValue.NONE);
                writer.AddAttribute(HtmlAttribute.Alt, imageFileName);
                writer.AddAttribute("ea-src", imageSrc);
                writer.RenderBeginTag(HtmlTag.Img);
                writer.RenderEndTag();
            }
        }
    }
}
