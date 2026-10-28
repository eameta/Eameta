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

using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Hasher
    {
        private readonly HashAlgorithm hashAlgorithm;
        private readonly IDigest digest;
        // sm3算法计算的hash值
        private byte[] hash;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public Hasher(HashType type)
        {
            Type = type;
            if (type == HashType.Sm3)
            {
                digest = new SM3Digest();
            }
            else
            {
                hashAlgorithm = HashUtil.CreateHashAlgorithm(type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public HashType Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_byte"></param>
        public void Write(byte _byte)
        {
            if (hashAlgorithm != null)
            {
                byte[] bytes = new byte[] { _byte };
                hashAlgorithm.TransformBlock(bytes, 0, bytes.Length, bytes, 0);
            }
            else
            {
                digest.Update(_byte);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        public void Write(byte[] bytes)
        {
            ArgumentValidation.CheckNull(nameof(bytes), bytes);
            if (hashAlgorithm != null)
            {
                hashAlgorithm.TransformBlock(bytes, 0, bytes.Length, bytes, 0);
            }
            else
            {
                digest.BlockUpdate(bytes);
            }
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
            if (hashAlgorithm != null)
            {
                hashAlgorithm.TransformBlock(bytes, index, length, bytes, 0);
            }
            else
            {
                digest.BlockUpdate(bytes, index, length);
            }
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
            if (hashAlgorithm != null)
            {
                byte[] bytes = (encoding ?? Encoding.UTF8).GetBytes(text);
                hashAlgorithm.TransformBlock(bytes, 0, bytes.Length, bytes, 0);
            }
            else
            {
                digest.BlockUpdate((encoding ?? Encoding.UTF8).GetBytes(text));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Hasher End()
        {
            if (hashAlgorithm != null)
            {
                hashAlgorithm.TransformFinalBlock(new byte[0], 0, 0);
            }
            else
            {
                hash = new byte[digest.GetDigestSize()];
                digest.DoFinal(hash, 0);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public byte[] GetHash()
        {
            if (hashAlgorithm != null)
            {
                return hashAlgorithm.Hash;
            }
            else
            {
                return hash;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public string GetHash(BinaryFormatType formatType)
        {
            if (hashAlgorithm != null)
            {
                return Formatter.InternalBinary(formatType, hashAlgorithm.Hash);
            }
            else
            {
                return Formatter.InternalBinary(formatType, hash);
            }
        }
    }
}
