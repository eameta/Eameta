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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2ab96e03-04b8-4ffb-8c79-7b69f4c08664")] //036eb92ab804fb4f8c797b69f4c08664
    public sealed class FileInputClientOptions
    {
        private string container;
        private string uniqueId;
        private string uploadUrl;
        private string accept;
        private int countUpperLimit = Int32.MaxValue;
        private UploadFileCollection currents;

        /// <summary>
        /// 客户端呈现容器标识
        /// </summary>
        public string Container
        {
            get { return container; }
            set { container = value; }
        }

        /// <summary>
        /// 客户端值唯一标识
        /// </summary>
        public string UniqueId
        {
            get { return uniqueId; }
            set { uniqueId = value; }
        }

        /// <summary>
        /// 上传的处理页面
        /// </summary>
        public string UploadUrl
        {
            get { return uploadUrl; }
            set { uploadUrl = value; }
        }

        /// <summary>
        /// 可以接受的文件类型列表（用逗号,分隔开的若干个带英文句点的文件扩展名）
        /// </summary>
        public string Accept
        {
            get { return accept; }
            set { accept = value; }
        }

        /// <summary>
        /// 数量上限
        /// </summary>
        public int CountUpperLimit
        {
            get { return countUpperLimit; }
            set { countUpperLimit = value; }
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

        /// <summary>
        /// 
        /// </summary>
        public UploadFileCollection Currents
        {
            get { return currents ??(currents = new UploadFileCollection()); }
        }
    }
}
