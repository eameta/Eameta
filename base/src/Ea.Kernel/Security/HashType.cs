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

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    public enum HashType
    {
        /// <summary>
        /// 输出128bits，16bytes，用Base32压缩为26字符（128/5）
        /// </summary>
        Md5,
        /// <summary>
        /// 输出160bits，20bytes，用Base32压缩为32字符（160/5）
        /// </summary>
        Sha1,
        /// <summary>
        /// 输出256bits，32bytes，用Base32压缩为52字符（256/5）
        /// </summary>
        Sha256,
        /// <summary>
        /// 输出224bits，28bytes，用Base32压缩为45字符（224/5）
        /// </summary>
        Sha3_224,
        /// <summary>
        /// 输出256bits，32bytes，用Base32压缩为52字符（256/5）
        /// </summary>
        Sha3_256,
        /// <summary>
        /// 输出384bits，48bytes，用Base32压缩为77字符（384/5）
        /// </summary>
        Sha3_384,
        /// <summary>
        /// 输出512bits，64bytes，用Base32压缩为103字符（512/5）
        /// </summary>
        Sha3_512,
        /// <summary>
        /// 输出384bits，48bytes，用Base32压缩为77字符（384/5）
        /// </summary>
        Sha384,
        /// <summary>
        /// 输出512bits，64bytes，用Base32压缩为103字符（512/5）
        /// </summary>
        Sha512,
        /// <summary>
        /// 国密SM3，输出256bits，32bytes，用Base32压缩为52字符（256/5）
        /// </summary>
        Sm3
    }
}
