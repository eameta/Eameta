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
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class AESUtil
    {
        // 使用符合FIPS标准的加密提供程序
        private const int KEY_SIZE = 128;

        /// <summary>
        /// 生成符合PKCS#7标准的16字节随机密钥（网页1）
        /// </summary>
        public static string GetKey()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random(Guid.NewGuid().GetHashCode());
            StringBuilder sb = new StringBuilder(16);
            for (int i = 0; i < 16; i++)
            {
                int number = random.Next(chars.Length);
                sb.Append(chars[number]);
            }
            return sb.ToString();
        }

        /// <summary>
        /// AES加密核心方法（兼容Java PKCS5Padding标准）
        /// </summary>
        public static byte[] AesEncryptToBytes(string content, string encryptKey)
        {
            using (var aes = new AesCryptoServiceProvider())
            {
                ConfigureProvider(aes, encryptKey);

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] contentBytes = Encoding.UTF8.GetBytes(content);
                    return encryptor.TransformFinalBlock(contentBytes, 0, contentBytes.Length);
                }
            }
        }

        /// <summary>
        /// 带Base64编码的加密方法（网页1）
        /// </summary>
        public static string AesEncrypt(string content, string encryptKey)
        {
            if (string.IsNullOrEmpty(encryptKey)) return content;

            byte[] encryptedBytes = AesEncryptToBytes(content, encryptKey);
            return Convert.ToBase64String(encryptedBytes);
        }

        /// <summary>
        /// AES解密核心方法（网页1）
        /// </summary>
        public static string AesDecryptByBytes(byte[] encryptBytes, string decryptKey)
        {
            using (var aes = new AesCryptoServiceProvider())
            {
                ConfigureProvider(aes, decryptKey);

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptBytes, 0, encryptBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes).TrimEnd('\0');
                }
            }
        }

        /// <summary>
        /// 带Base64解码的解密方法（网页1）
        /// </summary>
        public static string AesDecrypt(string encryptStr, string decryptKey)
        {
            if (string.IsNullOrEmpty(decryptKey)) return encryptStr;

            byte[] cipherBytes = Convert.FromBase64String(encryptStr);
            return AesDecryptByBytes(cipherBytes, decryptKey);
        }

        /// <summary>
        /// 统一配置加密参数（网页1）
        /// </summary>
        private static void ConfigureProvider(AesCryptoServiceProvider aes, string key)
        {
            aes.Key = ValidateKey(key);
            aes.Mode = CipherMode.ECB;
            aes.Padding = PaddingMode.PKCS7;
            aes.BlockSize = KEY_SIZE;  // 显式设置块大小增强兼容性
        }

        /// <summary>
        /// 密钥标准化处理（网页1）
        /// </summary>
        private static byte[] ValidateKey(string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);

            // 密钥长度修正逻辑
            if (keyBytes.Length > 16)
            {
                Array.Resize(ref keyBytes, 16);
            }
            else if (keyBytes.Length < 16)
            {
                Array.Resize(ref keyBytes, 16);
                for (int i = keyBytes.Length; i < 16; i++)
                {
                    keyBytes[i] = 0x20; // 使用空格填充
                }
            }
            return keyBytes;
        }
    }
}
