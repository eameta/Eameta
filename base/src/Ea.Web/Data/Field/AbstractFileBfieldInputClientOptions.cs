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
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractFileBfieldInputClientOptions : BfieldClientOptions
    {
        /// <summary>
        /// 客户端呈现容器标识
        /// </summary>
        public string Container
        {
            get;
            set;
        }

        /// <summary>
        /// 客户端值唯一标识
        /// </summary>
        public string UniqueId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UploadUrl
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
        /// 其他文件的默认大小上限（字节）
        /// </summary>
        public long MaxFileSize
        {
            get;
            set;
        }

        /// <summary>
        /// 图片大小上限（字节）
        /// </summary>
        public long ImageMaxSize
        {
            get;
            set;
        }

        /// <summary>
        /// 视频大小上限（字节）
        /// </summary>
        public long VideoMaxSize
        {
            get;
            set;
        }

        /// <summary>
        /// 图片扩展名列表（逗号分隔）
        /// </summary>
        public string ImageTypes
        {
            get;
            set;
        }

        /// <summary>
        /// 视频扩展名列表（逗号分隔）
        /// </summary>
        public string VideoTypes
        {
            get;
            set;
        }

        /// <summary>
        /// 分片大小（字节）
        /// </summary>
        public int ChunkSize
        {
            get;
            set;
        } = 5 * 1024 * 1024;

        /// <summary>
        /// 启用分片的上限阈值（字节，小于等于该值走整文件）
        /// </summary>
        public int ChunkThreshold
        {
            get;
            set;
        } = 5 * 1024 * 1024;

        /// <summary>
        /// 分片失败重试次数
        /// </summary>
        public int ChunkRetry
        {
            get;
            set;
        } = 2;
    }
}
