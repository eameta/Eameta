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

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件内容
    /// </summary>
    public sealed class FileContent
    {
        /// <summary>
        /// 缺省文件类型
        /// </summary>
        public const string DEFAULT_MIME_TYPE = "application/octet-stream";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName">文件名（含扩展名）</param>
        /// <param name="mimeType">文件类型</param>
        /// <param name="data">文件内容</param>
        public FileContent(string fileName, string mimeType, byte[] data)
        {
            FileName = fileName;
            MimeType = mimeType;
            Data = data ?? Array.Empty<byte>();
        }

        /// <summary>
        /// 文件名（含扩展名）
        /// </summary>
        public string FileName
        {
            get;
        }

        /// <summary>
        /// 文件类型
        /// </summary>
        public string MimeType
        {
            get;
        }

        /// <summary>
        /// 文件内容
        /// </summary>
        public byte[] Data
        {
            get;
        }

        /// <summary>
        /// 是否为图片
        /// </summary>
        public bool IsImage
        {
            get => MimeType != null && MimeType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 获取内容的数据URL（data:文件类型;base64,文件内容）
        /// </summary>
        /// <returns></returns>
        public string GetDataUrl()
        {
            string mimeType = String.IsNullOrEmpty(MimeType) ? DEFAULT_MIME_TYPE : MimeType;
            return string.Concat("data:", mimeType, ";base64,", Convert.ToBase64String(Data));
        }
    }
}
