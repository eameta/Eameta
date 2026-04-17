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
using System.Security.Cryptography;
using System.Text;

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class HmacHasher
    {
        private readonly HashAlgorithm hashAlgorithm;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        public HmacHasher(HashType type, byte[] key)
        {
            hashAlgorithm = HashUtil.CreateHmacHashAlgorithm(type, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        public void Write(byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            hashAlgorithm.TransformBlock(bytes, 0, bytes.Length, bytes, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="index"></param>
        /// <param name="length"></param>
        public void Write(byte[] bytes, int index, int length)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            hashAlgorithm.TransformBlock(bytes, index, length, bytes, 0);
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public void Write(string text)
        {
            Write(text, Encoding.UTF8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="encoding"></param>
        public void Write(string text, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(text), text);
            byte[] bytes = (encoding ?? Encoding.UTF8).GetBytes(text);
            hashAlgorithm.TransformBlock(bytes, 0, bytes.Length, bytes, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        public HmacHasher End()
        {
            hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public byte[] GetHash()
        {
            return hashAlgorithm.Hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public string GetHash(BinaryFormatType formatType)
        {
            return Formatter.InternalBinary(formatType, hashAlgorithm.Hash);
        }
    }
}
