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
using System.Text;

namespace Ea.FileStoring
{
    /// <summary>
    /// 
    /// </summary>
    public interface IMimeTypeMappingService
    {
        /// <summary>
        /// 自定义的映射
        /// </summary>
        MimeTypeMapping Customization { get; }

        /// <summary>
        /// 内置的映射
        /// </summary>
        MimeTypeMapping Inbuilt { get; }

        /// <summary>
        /// 根据扩展名推断MimeType类型（扩展名不包含句点）
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        string DeduceMimeType(string extension);

        /// <summary>
        /// 根据扩展名获取
        /// </summary>
        /// <param name="extension"></param>
        /// <param name="mimeType"></param>
        /// <returns></returns>
        bool TryGetByExtension(string extension, out string mimeType);
    }
}
