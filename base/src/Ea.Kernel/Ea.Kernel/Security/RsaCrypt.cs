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
        /// 签名（SHA256+Pkcs1,签名为base64格式）
        /// </summary>
        /// <param name="data"></param>
        /// <param name="keyXml"></param>
        /// <returns></returns>
        public static string Sign(string keyXml, byte[] data)
        {
            return Convert.ToBase64String(Sign(keyXml, data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
        }

        /// <summary>
        /// 签名
        /// </summary>
        /// <param name="data"></param>
        /// <param name="keyXml"></param>
        /// <param name="hashAlgorithmName"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public static byte[] Sign(string keyXml, byte[] data, HashAlgorithmName hashAlgorithmName, RSASignaturePadding padding)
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
            return VerifySign(keyXml, data, Convert.FromBase64String(signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }

        /// <summary>
        /// 验证签名信息
        /// </summary>
        /// <param name="keyXml"></param>
        /// <param name="signature"></param>
        /// <param name="data"></param>
        /// <param name="hashAlgorithmName"></param>
        /// <param name="padding"></param>
        /// <returns></returns>
        public static bool VerifySign(string keyXml, byte[] data, byte[] signature, HashAlgorithmName hashAlgorithmName, RSASignaturePadding padding)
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
