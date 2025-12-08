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
