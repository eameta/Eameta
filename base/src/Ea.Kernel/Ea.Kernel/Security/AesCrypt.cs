using Ea.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// 
    /// </summary>
    public static class AesCrypt
    {
        /// <summary>
        /// 默认密码
        /// </summary>
        private const string PASSWORD = "2012@EAMETA.com";

        /// <summary>
        /// 默认盐
        /// </summary>
        private static readonly byte[] SALT = Encoding.ASCII.GetBytes("20120507");

        /// <summary>
        /// 默认的256位密钥Key
        /// </summary>
        private static readonly byte[] KEY256;

        /// <summary>
        /// 
        /// </summary>
        static AesCrypt()
        {
            // 生成默认的Key，用于简单加密
            Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(PASSWORD, SALT, 999);
            // AES密钥通常是128位、192位或256位长
            // 换成字节就是16位、24位或32位
            KEY256 = rfc2898DeriveBytes.GetBytes(32);
        }

        /// <summary>
        /// 生成新向量（base64格式）
        /// </summary>
        /// <returns></returns>
        public static string GenerateIv()
        {
            return Convert.ToBase64String(Util.GenerateRandomBytes(16));
        }

        /// <summary>
        /// 采用默认密码加密（默认的Key为256位（32字节），iv是16字节）
        /// </summary>
        /// <param name="data"></param>
        /// <param name="iv">16字节的向量的base64编码</param>
        /// <returns></returns>
        public static string Encrypt(string data, string iv)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            byte[] encrypted = Encrypt(Encoding.UTF8.GetBytes(data), KEY256, Convert.FromBase64String(iv), CipherMode.CBC, PaddingMode.PKCS7);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// 采用默认密码解密（默认的Key为256位（32字节），因此iv也应该是32字节）
        /// </summary>
        /// <param name="encrypted"></param>
        /// <param name="iv">16字节的向量的base64编码</param>
        /// <returns></returns>
        public static string Decrypt(string encrypted, string iv)
        {
            ArgumentValidation.CheckNull(nameof(encrypted), encrypted);
            byte[] decrypted = Decrypt(Convert.FromBase64String(encrypted), KEY256, Convert.FromBase64String(iv), CipherMode.CBC, PaddingMode.PKCS7);
            return Encoding.UTF8.GetString(decrypted);
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="data"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <param name="mode"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv, CipherMode mode, PaddingMode padding)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Mode = mode;
                aes.Key = key;
                aes.IV = iv;
                aes.Padding = padding;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        cs.Write(data);
                        cs.Close();
                    }
                    return ms.ToArray();
                }
            }
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <param name="decrypted"></param>
        /// <param name="mode"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public static byte[] Decrypt(byte[] decrypted, byte[] key, byte[] iv, CipherMode mode, PaddingMode padding)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Mode = mode;
                aes.Key = key;
                aes.IV = iv;
                aes.Padding = padding;

                ICryptoTransform encryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream ms = new MemoryStream(decrypted))
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Read))
                    {
                        using (MemoryStream oms = new MemoryStream())
                        {
                            cs.CopyTo(oms);
                            return oms.ToArray();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 加密（采用GCM）
        /// </summary>
        /// <param name="data"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static byte[] EncryptGcm(byte[] data, byte[] key, byte[] iv)
        {
            // 准备明文数据
            byte[] decrypted = new byte[data.Length];
            byte[] tag = new byte[16]; // 认证标签固定16字节

            // 执行加密
            using (AesGcm aesGcm = new AesGcm(key))
            {
                aesGcm.Encrypt(iv, data, decrypted, tag);
            }

            // 组合结果：密文 + 认证标签(16B)
            byte[] result = new byte[decrypted.Length + tag.Length];

            Buffer.BlockCopy(decrypted, 0, result, 0, decrypted.Length);
            Buffer.BlockCopy(tag, 0, result, decrypted.Length, tag.Length);

            return result;
        }

        /// <summary>
        /// 解密（采用GCM）
        /// </summary>
        /// <param name="decrypted"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static byte[] DecryptGcm(byte[] decrypted, byte[] key, byte[] iv)
        {
            // 分离密文和认证标签（最后16字节为标签）
            int withoutTagLength = decrypted.Length - 16;
            byte[] withoutTag = new byte[withoutTagLength];
            byte[] tag = new byte[16];

            Buffer.BlockCopy(decrypted, 0, withoutTag, 0, withoutTagLength);
            Buffer.BlockCopy(decrypted, withoutTagLength, tag, 0, 16);

            // 使用 .NET 6 原生的 AesGcm 类进行解密
            byte[] plain = new byte[withoutTagLength];

            using (AesGcm aesGcm = new AesGcm(key))
            {
                try
                {
                    aesGcm.Decrypt(iv, withoutTag, tag, plain);
                    return plain;
                }
                catch (CryptographicException ex)
                {
                    throw new Exception("解密失败：认证标签验证未通过", ex);
                }
            }
        }
    }
}
