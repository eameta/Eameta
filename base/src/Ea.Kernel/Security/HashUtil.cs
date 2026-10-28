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
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.IO;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using static QRCoder.PayloadGenerator.SwissQrCode;

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    public static class HashUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private static byte[] ComputeImpl(HashType type, byte[] content)
        {
            if (type == HashType.Sm3)
            {
                return Sm3Impl(content);
            }
            else if (type == HashType.Sha3_256)
            {
                return Sha3Impl(256, content);
            }
            else if (type == HashType.Sha3_512)
            {
                return Sha3Impl(512, content);
            }
            else if (type == HashType.Sha3_384)
            {
                return Sha3Impl(384, content);
            }
            else if (type == HashType.Sha3_224)
            {
                return Sha3Impl(224, content);
            }
            return CreateHashAlgorithm(type).ComputeHash(content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private static byte[] ComputeImpl(HashType type, Stream stream)
        {
            if (type == HashType.Sm3)
            {
                return Sm3Impl(stream);
            }
            else if (type == HashType.Sha3_256)
            {
                return Sha3Impl(256, stream);
            }
            else if (type == HashType.Sha3_512)
            {
                return Sha3Impl(512, stream);
            }
            else if (type == HashType.Sha3_384)
            {
                return Sha3Impl(384, stream);
            }
            else if (type == HashType.Sha3_224)
            {
                return Sha3Impl(224, stream);
            }
            return CreateHashAlgorithm(type).ComputeHash(stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static byte[] Compute(HashType type, byte[] content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return CreateHashAlgorithm(type).ComputeHash(content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static string Compute(HashType type, BinaryFormatType formatType, byte[] content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return Formatter.InternalBinary(formatType, ComputeImpl(type, content));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static byte[] Compute(HashType type, Stream stream)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            return ComputeImpl(type, stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static string Compute(HashType type, BinaryFormatType formatType, Stream stream)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            return Formatter.InternalBinary(formatType, ComputeImpl(type, stream));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static string Compute(HashType type, BinaryFormatType formatType, string content)
        {
            return Compute(type, formatType, content, Encoding.UTF8);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="content"></param>
        /// <param name="encoding">可为空，默认用Utf-8</param>
        /// <returns></returns>
        public static string Compute(HashType type, BinaryFormatType formatType, string content, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            return Formatter.InternalBinary(formatType, ComputeImpl(type, encoding.GetBytes(content)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ComputeFile(HashType type, string fileName)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return ComputeImpl(type, fs);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ComputeFile(HashType type, BinaryFormatType formatType, string fileName)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return Formatter.InternalBinary(formatType, ComputeImpl(type, fs));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hashType"></param>
        /// <returns></returns>
        internal static HashAlgorithm CreateHashAlgorithm(HashType hashType)
        {
            switch (hashType)
            {
                case HashType.Md5:
                    return MD5.Create();

                case HashType.Sha1:
                    return SHA1.Create();

                case HashType.Sha256:
                    return SHA256.Create();

                case HashType.Sha384:
                    return SHA384.Create();

                case HashType.Sha512:
                    return SHA512.Create();

                default:
                    throw new NotSupportedException();
            }
        }

        #region HMAC Hash

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private static byte[] ComputeHmacImpl(HashType type, byte[] key, byte[] content)
        {
            if (type == HashType.Sm3)
            {
                return HmacSm3.ComputeHash(key, content);
            }
            else if (type == HashType.Sha3_256)
            {
                return HmacSha3Impl(256, key, content);
            }
            else if (type == HashType.Sha3_512)
            {
                return HmacSha3Impl(512, key, content);
            }
            else if (type == HashType.Sha3_384)
            {
                return HmacSha3Impl(384, key, content);
            }
            else if (type == HashType.Sha3_224)
            {
                return HmacSha3Impl(224, key, content);
            }
            return CreateHmacHashAlgorithm(type, key).ComputeHash(content);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static byte[] ComputeHmac(HashType type, byte[] key, byte[] content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            return ComputeHmacImpl(type, key, content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static string ComputeHmac(HashType type, BinaryFormatType formatType, byte[] key, byte[] content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(type, key, content));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private static byte[] ComputeHmacImpl(HashType type, byte[] key, Stream stream)
        {
            if (type == HashType.Sm3)
            {
                return HmacSm3.ComputeHash(key, stream);
            }
            else if (type == HashType.Sha3_256)
            {
                return HmacSha3Impl(256, key, stream);
            }
            else if (type == HashType.Sha3_512)
            {
                return HmacSha3Impl(512, key, stream);
            }
            else if (type == HashType.Sha3_384)
            {
                return HmacSha3Impl(384, key, stream);
            }
            else if (type == HashType.Sha3_224)
            {
                return HmacSha3Impl(224, key, stream);
            }
            return CreateHmacHashAlgorithm(type, key).ComputeHash(stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static byte[] ComputeHmac(HashType type, byte[] key, Stream stream)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            ArgumentValidation.CheckNull(nameof(key), key);
            return ComputeHmacImpl(type, key, stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="key"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static string ComputeHmac(HashType type, BinaryFormatType formatType, byte[] key, Stream stream)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            ArgumentValidation.CheckNull(nameof(key), key);
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(type, key, stream));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <param name="encoding">可为空，默认用Utf-8</param>
        /// <returns></returns>
        public static string ComputeHmac(HashType type, BinaryFormatType formatType, byte[] key, string content, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(type, key, encoding.GetBytes(content)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <param name="encoding">可为空，默认用Utf-8</param>
        /// <returns></returns>
        public static string ComputeHmac(HashType type, BinaryFormatType formatType, string key, string content, Encoding encoding)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(type, (encoding ?? Encoding.UTF8).GetBytes(key), encoding.GetBytes(content)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="key"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static byte[] ComputeHmacFile(HashType type, byte[] key, string fileName)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            ArgumentValidation.CheckNull(nameof(key), key);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return ComputeHmacImpl(type, key, fs);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <param name="key"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string ComputeHmacFile(HashType type, BinaryFormatType formatType, byte[] key, string fileName)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            ArgumentValidation.CheckNull(nameof(key), key);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return Formatter.InternalBinary(formatType, ComputeHmacImpl(type, key, fs));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hashType"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        internal static HashAlgorithm CreateHmacHashAlgorithm(HashType hashType, byte[] key)
        {
            switch (hashType)
            {
                case HashType.Md5:
                    return new HMACMD5(key);

                case HashType.Sha1:
                    return new HMACSHA1(key);

                case HashType.Sha256:
                    return new HMACSHA256(key);

                case HashType.Sha384:
                    return new HMACSHA384(key);

                case HashType.Sha512:
                    return new HMACSHA512(key);

                default:
                    throw new NotSupportedException();
            }
        }

        #endregion

        #region 国密

        /// <summary>
        /// 国密SM3算法
        /// </summary>
        /// <param name="content"></param>
        /// <returns>32字节</returns>
        public static byte[] Sm3(byte[] content)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return Sm3Impl(content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        private static byte[] Sm3Impl(byte[] content)
        {
            // 创建SM3摘要实例  
            IDigest digest = new SM3Digest();
            // 计算摘要  
            digest.BlockUpdate(content, 0, content.Length);
            // 获取摘要的字节表示  
            byte[] hash = new byte[digest.GetDigestSize()];
            digest.DoFinal(hash, 0);

            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="bufferSize"></param>
        /// <returns></returns>
        private static byte[] Sm3Impl(Stream stream, int bufferSize = 8192)
        {
            // 创建SM3摘要实例  
            IDigest digest = new SM3Digest();
            // 计算摘要  

            // 使用缓冲区逐块读取数据
            byte[] buffer = new byte[bufferSize];
            int bytesRead;
            // 循环读取流直到结束，并将每一块数据更新到摘要中
            while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
            {
                digest.BlockUpdate(buffer, 0, bytesRead);
            }
            // 获取摘要的字节表示  
            byte[] hash = new byte[digest.GetDigestSize()];
            digest.DoFinal(hash, 0);

            return hash;
        }

        #endregion

        #region SHA3

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private static byte[] Sha3Impl(int length, byte[] content)
        {
            Sha3Digest sha3Digest = new Sha3Digest(length);
            sha3Digest.BlockUpdate(content, 0, content.Length);
            byte[] hash = new byte[sha3Digest.GetDigestSize()];
            sha3Digest.DoFinal(hash, 0);
            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private static byte[] Sha3Impl(int length, Stream stream)
        {
            Sha3Digest sha3Digest = new Sha3Digest(length);
            byte[] content = Util.ReadAllBytes(stream);
            sha3Digest.BlockUpdate(content, 0, content.Length);
            byte[] hash = new byte[sha3Digest.GetDigestSize()];
            sha3Digest.DoFinal(hash, 0);
            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        private static byte[] HmacSha3Impl(int length, byte[] key, byte[] content)
        {
            var hmac = new HMac(new Sha3Digest(length));
            hmac.Init(new KeyParameter(key));
            hmac.BlockUpdate(content, 0, content.Length);
            byte[] hash = new byte[hmac.GetMacSize()];
            hmac.DoFinal(hash, 0);
            return hash;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        /// <param name="key"></param>
        /// <param name="stream"></param>
        /// <returns></returns>
        private static byte[] HmacSha3Impl(int length, byte[] key, Stream stream)
        {
            var hmac = new HMac(new Sha3Digest(length));
            hmac.Init(new KeyParameter(key));
            byte[] content = Util.ReadAllBytes(stream);
            hmac.BlockUpdate(content, 0, content.Length);
            byte[] hash = new byte[hmac.GetMacSize()];
            hmac.DoFinal(hash, 0);
            return hash;
        }

        #endregion
    }
}