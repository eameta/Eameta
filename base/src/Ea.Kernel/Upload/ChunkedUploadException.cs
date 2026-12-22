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

namespace Ea.Upload
{
    /// <summary>
    /// 分片上传错误分类（供 Web 层映射为 HTTP 状态码）
    /// </summary>
    public enum ChunkedUploadError
    {
        /// <summary>
        /// 请求参数无效
        /// </summary>
        InvalidRequest = 0,

        /// <summary>
        /// 会话不存在或已过期
        /// </summary>
        NotFound = 1,

        /// <summary>
        /// 分片顺序/长度冲突或重复写入
        /// </summary>
        Conflict = 2,

        /// <summary>
        /// 超过技术上限
        /// </summary>
        TooLarge = 3
    }

    /// <summary>
    /// 分片上传异常
    /// </summary>
    public sealed class ChunkedUploadException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        public ChunkedUploadException(string message, ChunkedUploadError error, long currentOffset = 0, Exception innerException = null)
            : base(message, innerException)
        {
            Error = error;
            CurrentOffset = currentOffset;
        }

        /// <summary>
        /// 错误分类
        /// </summary>
        public ChunkedUploadError Error { get; }

        /// <summary>
        /// 发生冲突时已接收的字节数（用于客户端续传）
        /// </summary>
        public long CurrentOffset { get; }
    }
}
