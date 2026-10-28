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

using Ea.Globalization;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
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
    /// 国密SM4分组密码算法，是一种对称加密算法
    /// </summary>
    public static class Sm4Crypt
    {
        // SM4密钥长度固定为16字节  
        private const int SM4_KEY_SIZE = 16;
        // SM4分组长度为128位，即16字节 
        private const int BLOCK_SIZE = 16;

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="key">SM4密钥，长度固定为16字节</param>
        /// <param name="data"></param>
        /// <param name="algorithm">算法</param>
        /// <returns></returns>
        public static byte[] Encrypt(byte[] key, byte[] data, string algorithm = "SM4/ECB/NoPadding")
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            ArgumentValidation.CheckNull(nameof(key), key);

            if (key.Length != SM4_KEY_SIZE)
                throw new ArgumentException("Invalid key size for SM4");

            // 补齐（NoPadding 的情况下需要校验数据长度是16的倍数）
            if (algorithm.EndsWith("/NoPadding", StringComparison.OrdinalIgnoreCase))
            {
                int remainder;
                if ((remainder = (data.Length % BLOCK_SIZE)) != 0)
                {
                    byte[] newData = new byte[data.Length + (BLOCK_SIZE - remainder)];
                    data.CopyTo(newData, 0);
                    data = newData;
                }
            }

            IBufferedCipher cipher = CipherUtilities.GetCipher(algorithm);
            KeyParameter keyParam = ParameterUtilities.CreateKeyParameter("SM4", key);
            cipher.Init(true, keyParam); // 初始化为加密模式  

            byte[] output = new byte[cipher.GetOutputSize(data.Length)];
            int outputLen = cipher.ProcessBytes(data, 0, data.Length, output, 0);
            // 完成加密操作
            int finalLen = cipher.DoFinal(output, outputLen);

            return output[..(outputLen + finalLen)];
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="key">SM4密钥，长度固定为16字节</param>
        /// <param name="encrypted"></param>
        /// <param name="algorithm">算法</param>
        /// <returns></returns>
        public static byte[] Decrypt(byte[] key, byte[] encrypted, string algorithm = "SM4/ECB/NoPadding")
        {
            if (key.Length != SM4_KEY_SIZE)
                throw new ArgumentException("Invalid key size for SM4");

            // 校验NoPadding模式下的密文长度
            if (algorithm.EndsWith("/NoPadding", StringComparison.OrdinalIgnoreCase))
            {
                if (encrypted.Length % BLOCK_SIZE != 0)
                    throw new ArgumentException("Ciphertext length must be multiple of block size in NoPadding mode");
            }

            IBufferedCipher cipher = CipherUtilities.GetCipher(algorithm);
            KeyParameter keyParam = ParameterUtilities.CreateKeyParameter("SM4", key);
            cipher.Init(false, keyParam); // 初始化为解密模式  

            byte[] output = new byte[cipher.GetOutputSize(encrypted.Length)];
            int outputLen = cipher.ProcessBytes(encrypted, 0, encrypted.Length, output, 0);
            int finalLen = cipher.DoFinal(output, outputLen); // 完成解密操作
            int totalLen = outputLen + finalLen;

            // 返回精确长度的解密数据
            byte[] result = new byte[totalLen];
            Array.Copy(output, 0, result, 0, totalLen);
            return result;
        }
    }
}
