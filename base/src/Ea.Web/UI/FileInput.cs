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
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Globalization;
using Ea.Upload;
using Ea.Security;
using Ea.FileStoring;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("46d77403-8e51-4b8f-bb1b-441cbab18eb6")] //0374d746518e8f4bbb1b441cbab18eb6
    public class FileInput: AbstractHtmlElementControl
    {
        private UploadFileCollection initialFiles;

        /// <summary>
        /// 
        /// </summary>
        public FileInput()
            : base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public int FileSizeMax
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Accept
        {
            get;
            set;
        }

        /// <summary>
        /// 初始文件
        /// </summary>
        public UploadFileCollection InitialFiles
        {
            get { return initialFiles ??= new UploadFileCollection(); }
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
                AddCss(FileControlCssName.FileListInput);
            }

            FileInputClientOptions clientOptions = new FileInputClientOptions();
            clientOptions.Container = ClientId;
            clientOptions.UniqueId = UniqueId;
            clientOptions.UploadUrl = UrlBuilder.Create<Upload>(Kernel).ToAbsoluteUrl(RunningContext, Request);
            if (!string.IsNullOrEmpty(Accept))
            {
                clientOptions.Accept = Accept;
            }
            clientOptions.CountUpperLimit = 1;
            clientOptions.Currents.AddRange(InitialFiles);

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

            Script.RegisterAfterJs(new JavascriptBuilder().Append("Ea.UI.FileInput(")
                                              .Append(JsonUtil.Serialize(Kernel, clientOptions))
                                              .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public UploadFile[] GetFiles()
        {
            string jsonString;
            if (Form.TryGet(UniqueId, out jsonString))
            {
                if (!string.IsNullOrEmpty(jsonString))
                {
                    return JsonUtil.DeserializeArray<UploadFile>(Kernel, jsonString);
                }
            }
            return new UploadFile[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(FileControlCssName.FileListInput);
        }

        #region 内嵌类 - 上传处理

        /// <summary>
        /// 
        /// </summary>
        [DesignIgnore]
        [GuidAttribute("4cd77403-a43a-47fb-bc79-384d990a6076")] //0374d74c3aa4fb47bc79384d990a6076
        internal sealed class Upload: FileUpload
        {
            /// <summary>
            /// 通用文件上传按应用级“其他文件”默认上限校验（图片/视频仍按扩展名选择）
            /// </summary>
            /// <param name="fileName"></param>
            /// <returns></returns>
            protected override long GetMaxFileSize(string fileName)
            {
                return ApplicationCustom.Get(RunningContext).GetFileMaxSize(fileName);
            }
        }

        #endregion
    }
}
