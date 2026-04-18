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

using Ea.FileStoring;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 文件或文件列表字段接口
    /// </summary>
    public interface IFileBfield
    {
        /// <summary>
        /// 文件区
        /// </summary>
        FileDisk FileDisk { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        long GetSupportFileMaxSize(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable<string> GetSupportFileExtensions(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        bool CheckFileType(IRunningContext runningContext, string fileName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fileSize"></param>
        /// <returns></returns>
        bool CheckFileSize(IRunningContext runningContext, long fileSize);

        /// <summary>
        /// 是否压缩图片
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        bool IsCompressImage(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        int GetImageWidthLimit(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        int GetImageHeightLimit(IRunningContext runningContext);
    }
}
