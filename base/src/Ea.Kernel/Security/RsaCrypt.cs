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
    public static class RsaCrypt
    {
        /// <summary>
        /// RSA加密
        /// </summary>
        /// <param name="dataToEncrypt"></param>
        /// <param name="keyXml"></param>
        /// <returns></returns>
        public static byte[] Encrypt(byte[] dataToEncrypt, string keyXml)
        {
            ArgumentValidation.CheckNull( nameof(keyXml), keyXml );
            ArgumentValidation.CheckNull( nameof(dataToEncrypt), dataToEncrypt );
            using ( RSACryptoServiceProvider provider = new RSACryptoServiceProvider() )
            {
                provider.FromXmlString( keyXml );
                return provider.Encrypt( dataToEncrypt, false );
            }
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="dataToDecrypt"></param>
        /// <param name="keyXml"></param>
        /// <returns></returns>
        public static byte[] Decrypt(byte[] dataToDecrypt, string keyXml)
        {
            ArgumentValidation.CheckNull( nameof(keyXml), keyXml );
            ArgumentValidation.CheckNull( nameof(dataToDecrypt), dataToDecrypt );
            using ( RSACryptoServiceProvider provider = new RSACryptoServiceProvider() )
            {
                provider.FromXmlString( keyXml );
                return provider.Decrypt( dataToDecrypt, false );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static HashAlgorithmName GetHashAlgorithmName(string value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            switch (value.ToUpper())
            {
                case nameof(HashAlgorithmName.SHA1):
                    return HashAlgorithmName.SHA1;

                case nameof(HashAlgorithmName.SHA256):
                    return HashAlgorithmName.SHA256;

                case nameof(HashAlgorithmName.SHA384):
                    return HashAlgorithmName.SHA384;

                case nameof(HashAlgorithmName.SHA512):
                    return HashAlgorithmName.SHA512;

                default:
                    throw new ArgumentException($"Error Hash Algorithm: {value}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static RSASignaturePadding GetRSASignaturePadding(string value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            switch (value.ToUpper())
            {
                case nameof(RSASignaturePadding.Pkcs1):
                    return RSASignaturePadding.Pkcs1;

                case nameof(RSASignaturePadding.Pss):
                    return RSASignaturePadding.Pss;

                default:
                    throw new ArgumentException($"Error RSA Signature Padding: {value}");
            }
        }

        /// <summary>
        /// 签名（SHA256+Pkcs1,签名为base64格式）
        /// </summary>
        /// <param name="data"></param>
        /// <param name="keyXml"></param>
        /// <returns></returns>
        public static string Sign(string keyXml, byte[] data)
        {
            return Convert.ToBase64String(Sign(HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1, keyXml, data));
        }

        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="hashAlgorithmName"></param>
        /// <param name="padding"></param>
        /// <param name="keyXml"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] Sign(HashAlgorithmName hashAlgorithmName, RSASignaturePadding padding, string keyXml, byte[] data)
        {
            ArgumentValidation.CheckNull(nameof(keyXml), keyXml);
            ArgumentValidation.CheckNull(nameof(data), data);

            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(keyXml);
                return rsa.SignData(data, hashAlgorithmName, padding);
            }
        }

        /// <summary>
        /// 验证签名信息（SHA256+Pkcs1,签名为base64格式）
        /// </summary>
        /// <param name="keyXml"></param>
        /// <param name="data"></param>
        /// <param name="signature"></param>
        /// <returns></returns>
        public static bool VerifySign(string keyXml, byte[] data, string signature)
        {
            return VerifySign(HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1, keyXml, data, Convert.FromBase64String(signature));
        }

        /// <summary>
        /// 验证签名信息
        /// </summary>
        /// <param name="hashAlgorithmName"></param>
        /// <param name="padding"></param>
        /// <param name="keyXml"></param>
        /// <param name="data"></param>
        /// <param name="signature"></param>
        /// <returns></returns>
        public static bool VerifySign(HashAlgorithmName hashAlgorithmName, RSASignaturePadding padding, string keyXml, byte[] data, byte[] signature)
        {
            ArgumentValidation.CheckNull(nameof(keyXml), keyXml);
            ArgumentValidation.CheckNull(nameof(data), data);
            ArgumentValidation.CheckNull(nameof(signature), signature);

            using (RSA rsa = RSA.Create())
            {
                rsa.FromXmlString(keyXml);
                return rsa.VerifyData(data, signature, hashAlgorithmName, padding);
            }
        }
    }
}
