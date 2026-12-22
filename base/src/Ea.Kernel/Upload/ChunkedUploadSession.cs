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
    /// 分片上传会话（持久化到会话目录下的 upload.meta.json）
    /// </summary>
    public sealed class ChunkedUploadSession
    {
        /// <summary>
        /// 会话标识（Comb 字符串）
        /// </summary>
        public string UploadId { get; set; }

        /// <summary>
        /// 合并后的临时文件标识（对应 Kernel.TempDir.GetFilePath）
        /// </summary>
        public string TemporaryFileId { get; set; }

        /// <summary>
        /// 原始文件名
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// MIME 类型
        /// </summary>
        public string MimeType { get; set; }

        /// <summary>
        /// 文件总字节数
        /// </summary>
        public long TotalSize { get; set; }

        /// <summary>
        /// 分片大小（字节）
        /// </summary>
        public int PartSize { get; set; }

        /// <summary>
        /// 分片数量
        /// </summary>
        public int PartCount { get; set; }

        /// <summary>
        /// 已接收字节数
        /// </summary>
        public long ReceivedBytes { get; set; }

        /// <summary>
        /// 创建时间（UTC）
        /// </summary>
        public DateTime CreatedAtUtc { get; set; }

        /// <summary>
        /// 上传者身份标识（用于防止跨用户拼接）
        /// </summary>
        public string IdentityId { get; set; }

        /// <summary>
        /// 所属文件字段标识
        /// </summary>
        public string BfieldId { get; set; }

        /// <summary>
        /// 所属主数据标识
        /// </summary>
        public string HostId { get; set; }

        /// <summary>
        /// 是否已完成合并
        /// </summary>
        public bool Completed { get; set; }

        /// <summary>
        /// 完成后的返回 JSON（用于重复 complete 的幂等返回）
        /// </summary>
        public string CompletedJson { get; set; }

        /// <summary>
        /// 是否已过期
        /// </summary>
        /// <param name="utcNow"></param>
        /// <param name="expire"></param>
        /// <returns></returns>
        public bool IsExpired(DateTime utcNow, TimeSpan expire)
        {
            return CreatedAtUtc.Add(expire) <= utcNow;
        }
    }
}
