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
        /// <param name="key"></param>
        /// <param name="type"></param>
        public HmacHasher(byte[] key, HashType type)
        {
            hashAlgorithm = HashUtil.CreateHmacHashAlgorithm(key, type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        public void Write(byte[] bytes)
        {
            ArgumentValidation.CheckNull("bytes", bytes);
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
            ArgumentValidation.CheckNull("bytes", bytes);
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
            ArgumentValidation.CheckNull("text", text);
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
