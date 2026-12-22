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
    /// 分片上传配置（appsettings.json 的 Ea.Web:Upload 段）
    /// </summary>
    public sealed class UploadConfiguration
    {
        /// <summary>
        /// 默认分片大小（5MB）
        /// </summary>
        public const int DEFAULT_CHUNK_SIZE = 5 * 1024 * 1024;

        /// <summary>
        /// 默认启用分片阈值（5MB）
        /// </summary>
        public const int DEFAULT_CHUNK_THRESHOLD = 5 * 1024 * 1024;

        /// <summary>
        /// 默认分片重试次数
        /// </summary>
        public const int DEFAULT_CHUNK_RETRY = 2;

        /// <summary>
        /// 默认会话过期小时数
        /// </summary>
        public const int DEFAULT_CHUNK_EXPIRE_HOURS = 24;

        /// <summary>
        /// 默认最大分片数
        /// </summary>
        public const int DEFAULT_MAX_CHUNKS = 10000;

        /// <summary>
        /// 默认技术总上限（20GB）
        /// </summary>
        public const long DEFAULT_MAX_TOTAL_SIZE = 20L * 1024 * 1024 * 1024;

        /// <summary>
        /// 分片大小（字节）
        /// </summary>
        public int ChunkSize { get; set; } = DEFAULT_CHUNK_SIZE;

        /// <summary>
        /// 启用分片的上限阈值（字节）
        /// </summary>
        public int ChunkThreshold { get; set; } = DEFAULT_CHUNK_THRESHOLD;

        /// <summary>
        /// 分片失败重试次数
        /// </summary>
        public int ChunkRetry { get; set; } = DEFAULT_CHUNK_RETRY;

        /// <summary>
        /// 分片会话过期小时数
        /// </summary>
        public int ChunkExpireHours { get; set; } = DEFAULT_CHUNK_EXPIRE_HOURS;

        /// <summary>
        /// 最大分片数
        /// </summary>
        public int MaxChunks { get; set; } = DEFAULT_MAX_CHUNKS;

        /// <summary>
        /// 技术总上限（字节；业务上限仍由 ApplicationCustom 决定）
        /// </summary>
        public long MaxTotalSize { get; set; } = DEFAULT_MAX_TOTAL_SIZE;

        /// <summary>
        /// 获取当前配置（未配置或读取失败时返回默认值）
        /// </summary>
        /// <returns></returns>
        public static UploadConfiguration GetCurrent()
        {
            try
            {
                UploadConfiguration configuration = ConfigurationAccessor.GetSection<UploadConfiguration>("Ea.Web:Upload");
                configuration.Normalize();
                return configuration;
            }
            catch
            {
                return new UploadConfiguration();
            }
        }

        /// <summary>
        /// 钳制到安全范围
        /// </summary>
        public void Normalize()
        {
            if (ChunkSize <= 0)
            {
                ChunkSize = DEFAULT_CHUNK_SIZE;
            }
            ChunkSize = Math.Min(Math.Max(ChunkSize, ChunkedUploadManager.MIN_PART_SIZE), ChunkedUploadManager.MAX_PART_SIZE);

            if (ChunkThreshold <= 0)
            {
                ChunkThreshold = ChunkSize;
            }

            if (ChunkRetry < 0)
            {
                ChunkRetry = DEFAULT_CHUNK_RETRY;
            }
            if (ChunkRetry > 10)
            {
                ChunkRetry = 10;
            }

            if (ChunkExpireHours <= 0)
            {
                ChunkExpireHours = DEFAULT_CHUNK_EXPIRE_HOURS;
            }
            if (ChunkExpireHours > 24 * 30)
            {
                ChunkExpireHours = 24 * 30;
            }

            if (MaxChunks <= 0)
            {
                MaxChunks = DEFAULT_MAX_CHUNKS;
            }

            if (MaxTotalSize <= 0)
            {
                MaxTotalSize = DEFAULT_MAX_TOTAL_SIZE;
            }
            if (MaxTotalSize < ChunkSize)
            {
                MaxTotalSize = ChunkSize;
            }
        }
    }
}
