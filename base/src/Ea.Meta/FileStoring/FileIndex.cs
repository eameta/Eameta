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
using System.IO;
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public class FileIndex
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="hash"></param>
        /// <param name="size"></param>
        /// <param name="name">文件名</param>
        /// <param name="extension"></param>
        public FileIndex(Comb id, string hash, long size, string name, string extension)
        {
            Id = id;
            Hash = hash;
            Size = size;
            Name = name;
            Extension = string.IsNullOrEmpty(extension) ? null : extension.ToLowerInvariant();
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            private set;
        }

        /// <summary>
        /// 盘序号（-1表示未定）
        /// </summary>
        public int Disk
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// Hash值
        /// </summary>
        public string Hash
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件大小
        /// </summary>
        public long Size
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件名（不含扩展名）
        /// </summary>
        public string Name
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件扩展名
        /// </summary>
        public string Extension
        {
            get;
            private set;
        }

        /// <summary>
        /// 获取文件路径
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static string GetRelativeDirectory(Comb id)
        {
            return GetRelativeDirectory(id.GetUtcDateTime());
        }

        /// <summary>
        /// 获取相对目录
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string GetRelativeDirectory(DateTime dateTime)
        {
            return Path.Combine(Path.Combine(dateTime.ToString("yyyy"), dateTime.ToString("MM")), dateTime.ToString("dd"));
        }
    }
}
