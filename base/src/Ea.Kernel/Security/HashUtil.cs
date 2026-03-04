using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.IO;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;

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
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static byte[] ComputeImpl(byte[] content, HashType type)
        {
            if (type == HashType.Sm3)
            {
                return Sm3Impl(content);
            }
            return CreateHashAlgorithm(type).ComputeHash(content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static byte[] ComputeImpl(Stream stream, HashType type)
        {
            if (type == HashType.Sm3)
            {
                return Sm3Impl(Util.ReadAllBytes(stream));
            }
            return CreateHashAlgorithm(type).ComputeHash(stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static byte[] Compute(byte[] content, HashType type)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return CreateHashAlgorithm(type).ComputeHash(content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string Compute(byte[] content, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            return Formatter.InternalBinary(formatType, ComputeImpl(content, type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static byte[] Compute(Stream stream, HashType type)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            return ComputeImpl(stream, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string Compute(Stream stream, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            return Formatter.InternalBinary(formatType, ComputeImpl(stream, type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string Compute(string content, HashType type, BinaryFormatType formatType)
        {
            return Compute(content, Encoding.UTF8, type, formatType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="encoding">可为空，默认用Utf-8</param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string Compute(string content, Encoding encoding, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            return Formatter.InternalBinary(formatType, ComputeImpl(encoding.GetBytes(content), type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static byte[] ComputeFile(string fileName, HashType type)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return ComputeImpl(fs, type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string ComputeFile(string fileName, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return Formatter.InternalBinary(formatType, ComputeImpl(fs, type));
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
        /// <param name="content"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static byte[] ComputeHmacImpl(byte[] content, byte[] key, HashType type)
        {
            if (type == HashType.Sm3)
            {
                return HmacSm3.ComputeHash(content, key);
            }
            return CreateHmacHashAlgorithm(key, type).ComputeHash(content);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static byte[] ComputeHmac(byte[] content, byte[] key, HashType type)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            return ComputeHmacImpl(content, key, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string ComputeHmac(byte[] content, byte[] key, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(content, key ,type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static byte[] ComputeHmacImpl(Stream stream, byte[] key, HashType type)
        {
            if (type == HashType.Sm3)
            {
                return HmacSm3.ComputeHash(stream, key);
            }
            return CreateHmacHashAlgorithm(key, type).ComputeHash(stream);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static byte[] ComputeHmac(Stream stream, byte[] key, HashType type)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            ArgumentValidation.CheckNull(nameof(key), key);
            return ComputeHmacImpl(stream, key, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string ComputeHmac(Stream stream, byte[] key, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(stream), stream);
            ArgumentValidation.CheckNull(nameof(key), key);
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(stream, key, type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="encoding">可为空，默认用Utf-8</param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string ComputeHmac(string content, Encoding encoding, byte[] key, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(encoding.GetBytes(content), key, type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="encoding">可为空，默认用Utf-8</param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string ComputeHmac(string content, Encoding encoding, string key, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(content), content);
            ArgumentValidation.CheckNull(nameof(key), key);
            if (encoding == null)
            {
                encoding = Encoding.UTF8;
            }
            return Formatter.InternalBinary(formatType, ComputeHmacImpl(encoding.GetBytes(content), (encoding ?? Encoding.UTF8).GetBytes(key), type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static byte[] ComputeHmacFile(string fileName, byte[] key, HashType type)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            ArgumentValidation.CheckNull(nameof(key), key);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return ComputeHmacImpl(fs, key, type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
        /// <param name="formatType"></param>
        /// <returns></returns>
        public static string ComputeHmacFile(string fileName, byte[] key, HashType type, BinaryFormatType formatType)
        {
            ArgumentValidation.CheckNull(nameof(fileName), fileName);
            ArgumentValidation.CheckNull(nameof(key), key);
            using (FileStream fs = File.OpenRead(fileName))
            {
                return Formatter.InternalBinary(formatType, ComputeHmacImpl(fs, key, type));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="hashType"></param>
        /// <returns></returns>
        internal static HashAlgorithm CreateHmacHashAlgorithm(byte[] key, HashType hashType)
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
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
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

        #endregion
    }
}