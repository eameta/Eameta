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
using System.IO;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.FileStoring;
using Ea.Web.Data.File;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 上传文件
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c1f66c03-6a59-4935-852f-fecee1c9752f")] //036cf6c1596a3549852ffecee1c9752f
    public sealed class UploadFile
    {
        private string extension;
        private string fileSizeText;

        /// <summary>
        /// 
        /// </summary>
        public string FileName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件扩展名
        /// </summary>
        public string Extension
        {
            get { return extension ??= FileUtil.GetNeatExtension(Path.GetExtension(FileName)); }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public string MimeType
        {
            get;
            set;
        }

        /// <summary>
        /// 修正MIME Type（特别是浏览器没有正确识别MIME Type的情况）
        /// </summary>
        /// <param name="runningContext"></param>
        public void FixMimeType(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (!string.IsNullOrEmpty(MimeType) && MimeType != MimeTypeMapping.APPLICATION_OCTET_STREAM)
            {
                return;
            }

            if (String.IsNullOrEmpty(FileName))
            {
                MimeType = MimeTypeMapping.APPLICATION_OCTET_STREAM;
                return;
            }

            string extension = FileUtil.GetNeatExtension(Path.GetExtension(FileName));
            if (string.IsNullOrEmpty(extension))
            {
                MimeType = MimeTypeMapping.APPLICATION_OCTET_STREAM;
                return;
            }

            MimeType = runningContext.Service<IMimeTypeMappingService>().DeduceMimeType(extension);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0L)]
        public long Length
        {
            get;
            set;
        }

        /// <summary>
        /// 文件大小文字说明
        /// </summary>
        [XmlIgnoreValue(null)]
        public string FileSizeText
        {
            get { return fileSizeText ??= Formatter.MemorySizeCompact(Length); }
            set { fileSizeText = value; }
        }

        /// <summary>
        /// 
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
        [XmlIgnoreValue(0)]
        public int Height
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get;
            set;
        }

        /// <summary>
        /// 附件标识
        /// </summary>
        public Comb AttachmentId
        {
            get;
            set;
        }

        /// <summary>
        /// 临时文件标识
        /// </summary>
        public Comb TemporaryFileId
        {
            get;
            set;
        }

        /// <summary>
        /// 文件链接（用于外部存储时，预览文件用，因为外部文件的访问地址不一样，不能用统一的<see cref="Ea.Web.FileStoring.FileGet"/>获取）
        /// </summary>
        public string Url
        {
            get;
            set;
        }

        #region 创建或设置附件数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Edata CreateAttachment(IRunningContext runningContext)
        {
            BentityFileBentitySpec specification = runningContext.Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            Edata data = new Edata(specification.Bentity.Entity);
            data.SetId(Comb.NewComb());
            InnerSetAttachment(specification, data);
            return data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void SetAttachment(IRunningContext runningContext, Edata data)
        {
            BentityFileBentitySpec specification = runningContext.Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();
            InnerSetAttachment(specification, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="specification"></param>
        /// <param name="data"></param>
        private void InnerSetAttachment(BentityFileBentitySpec specification, Edata data)
        {
            data[specification.NameBfield.EntityFieldName] = Path.GetFileNameWithoutExtension(FileName);
            data[specification.MimeTypeBfield.EntityFieldName] = MimeType;
            data[specification.ExtensionBfield.EntityFieldName] = FileUtil.GetNeatExtension(Path.GetExtension(FileName));
            data[specification.SizeBfield.EntityFieldName] = Length;
            data[specification.WidthBfield.EntityFieldName] = Width;
            data[specification.HeightBfield.EntityFieldName] = Height;
            data[specification.IndexBfield.EntityFieldName] = TemporaryFileId;
            data[specification.HashBfield.EntityFieldName] = Hash;
        }

        #endregion

        #region 通过附件数据创建上传文件数据

        /// <summary>
        /// 通过附件数据创建上传文件数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="attachment"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public static UploadFile CreateByAttachment(IRunningContext runningContext, Edata attachment, HttpRequest request)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(attachment), attachment);

            BentityFileBentitySpec specification = runningContext.Service<IBentitySpecService>().GetValid<BentityFileBentitySpec>();

            UploadFile uploadFile = new UploadFile();
            uploadFile.AttachmentId = attachment.Id;
            uploadFile.FileName = attachment.GetString(specification.NameBfield.EntityFieldName) + attachment.GetString(specification.ExtensionBfield.EntityFieldName);
            uploadFile.Hash = attachment.GetString(specification.HashBfield.EntityFieldName);
            uploadFile.Height = attachment.GetInt32(specification.HeightBfield.EntityFieldName);
            uploadFile.Width = attachment.GetInt32(specification.WidthBfield.EntityFieldName);
            uploadFile.Length = attachment.GetInt64(specification.SizeBfield.EntityFieldName);
            uploadFile.MimeType = attachment.GetString(specification.MimeTypeBfield.EntityFieldName);
            if (attachment.Status == DataStatus.Existing)
            {
                uploadFile.Url = FileGet.CreateUrl(runningContext, attachment, isDownload: false).ToAbsoluteUrl(runningContext, request.PathBase);
            }

            return uploadFile;
        }

        #endregion
    }
}
