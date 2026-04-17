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

using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.GM;
using Org.BouncyCastle.Asn1.X9;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Security
{
    /// <summary>
    /// 国密SM2非对称加密算法，秘钥长度为256位
    /// </summary>
    public static class Sm2Crypt
    {
        private const string PUBLIC_KEY_PEM_HEADER = "-----BEGIN PUBLIC KEY-----";
        private const string PRIVATE_KEY_PEM_HEADER = "-----BEGIN PRIVATE KEY-----";
        // 国密SM2默认ID（验签必须与签名时的ID一致）
        private const string SM2_GM_ID = "1234567812345678";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string[] GenerateKeyPair()
        {
            AsymmetricCipherKeyPair kPair = genCipherKeyPair();
            ECPrivateKeyParameters ecPrivateKey = (ECPrivateKeyParameters)kPair.Private;
            ECPublicKeyParameters ecPublicKey = (ECPublicKeyParameters)kPair.Public;
            BigInteger priKey = ecPrivateKey.D;
            ECPoint pubKey = ecPublicKey.Q;
            byte[] priByte = priKey.ToByteArray();
            byte[] pubByte = pubKey.GetEncoded(false);
            if (priByte.Length == 33)
            {
                byte[] newPriByte = new byte[32];
                Array.Copy(priByte, 1, newPriByte, 0, 32);
                priByte = newPriByte;
            }
            string[] keyPairs = new string[] { Hex.ToHexString(pubByte), Hex.ToHexString(priByte) };
            return keyPairs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static AsymmetricCipherKeyPair genCipherKeyPair()
        {
            SM2Param ecc_param = new SM2Param();
            ECDomainParameters ecDomainParamters = ecc_param.ecc_bc_spec;
            ECKeyGenerationParameters ecGenParam = new ECKeyGenerationParameters(ecDomainParamters, new SecureRandom());

            ECKeyPairGenerator ecKeyPairGenerator = new ECKeyPairGenerator();
            ecKeyPairGenerator.Init(ecGenParam);
            return ecKeyPairGenerator.GenerateKeyPair();
        }

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="mode">为空为默认值C1C2C3，java默认为C1C3C2</param>
        /// <param name="publicKey"></param>
        /// <param name="dataToEncrypt"></param>
        /// <returns></returns>
        public static byte[] Encrypt(string mode, string publicKey, byte[] dataToEncrypt)
        {
            ArgumentValidation.CheckNull( nameof(publicKey), publicKey);
            ArgumentValidation.CheckNull( nameof(dataToEncrypt), dataToEncrypt );

            //SM2Param sm2Param = new SM2Param();
            ECPublicKeyParameters publicKeyParameters = ParsePublicKey(publicKey);

            SM2Engine.Mode enumMode;
            if (!Enum.TryParse<SM2Engine.Mode>(mode, true, out enumMode))
            {
                enumMode = SM2Engine.Mode.C1C2C3;
            }

            SM2Engine engine = new SM2Engine(enumMode);
            engine.Init(true, new ParametersWithRandom(publicKeyParameters));
            return engine.ProcessBlock(dataToEncrypt, 0, dataToEncrypt.Length);
        }

        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="mode">为空为默认值C1C2C3，java默认为C1C3C2</param>
        /// <param name="privateKey"></param>
        /// <param name="dataToDecrypt"></param>
        /// <returns></returns>
        public static byte[] Decrypt(string mode, string privateKey, byte[] dataToDecrypt)
        {
            ArgumentValidation.CheckNull( nameof(privateKey), privateKey);
            ArgumentValidation.CheckNull( nameof(dataToDecrypt), dataToDecrypt );

            ECPrivateKeyParameters privateKeyParameters = ParsePrivateKey(privateKey);

            SM2Engine.Mode enumMode;
            if (!Enum.TryParse<SM2Engine.Mode>(mode, true, out enumMode))
            {
                enumMode = SM2Engine.Mode.C1C2C3;
            }

            SM2Engine engine = new SM2Engine(enumMode);
            engine.Init(false, privateKeyParameters);
            return engine.ProcessBlock(dataToDecrypt, 0, dataToDecrypt.Length);
        }

        #region 签名和验签，符合国密标准（GM/T 0003-2012）

        /// <summary>
        /// 签名（用私钥签名，用公钥验证签名），符合国密标准（GM/T 0003-2012），返回格式为原始(r,s)
        /// </summary>
        /// <param name="privateKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] SignGm(string privateKey, byte[] data)
        {
            ArgumentValidation.CheckNull(nameof(privateKey), privateKey);
            ArgumentValidation.CheckNull(nameof(data), data);

            ECPrivateKeyParameters privateKeyParameters = ParsePrivateKey(privateKey);

            SM2Signer sm2Signer = new SM2Signer();
            // SM2签名必须指定ID（国密默认1234567812345678），否则验签会失败
            sm2Signer.Init(true, new ParametersWithID(privateKeyParameters, Encoding.UTF8.GetBytes(SM2_GM_ID)));
            sm2Signer.BlockUpdate(data, 0, data.Length);
            byte[] asn1SignBytes = sm2Signer.GenerateSignature();
            return Asn1ToRaw(asn1SignBytes);
        }

        /// <summary>
        /// 验证签名信息（用私钥签名，用公钥验证签名），与国密标准（GM/T 0003-2012）兼容的SM2签名，格式兼容原始(r,s)和ASN.1
        /// </summary>
        /// <param name="signature"></param>
        /// <param name="data"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static bool VerifySignGm(string publicKey, byte[] data, byte[] signature)
        {
            ArgumentValidation.CheckNull(nameof(publicKey), publicKey);
            ArgumentValidation.CheckNull(nameof(data), data);
            ArgumentValidation.CheckNull(nameof(signature), signature);

            ECPublicKeyParameters publicKeyParameters = ParsePublicKey(publicKey);

            if (signature.Length == 64)
            {
                // 原始(r,s)为64字节
                SM2Signer sm2Signer = new SM2Signer();
                sm2Signer.Init(false, new ParametersWithID(publicKeyParameters, Encoding.UTF8.GetBytes(SM2_GM_ID)));
                sm2Signer.BlockUpdate(data, 0, data.Length);
                // 将64字节原始(r,s)转为ASN.1格式（适配SM2Signer验签逻辑）
                byte[] asn1Signature = RawToAsn1(signature);
                return sm2Signer.VerifySignature(asn1Signature);
            }
            else if (signature.Length == 70 || signature.Length == 71 || signature.Length == 72)
            {
                // ASN.1为70-72字节
                SM2Signer sm2Signer = new SM2Signer();
                sm2Signer.Init(false, new ParametersWithID(publicKeyParameters, Encoding.UTF8.GetBytes(SM2_GM_ID)));
                sm2Signer.BlockUpdate(data, 0, data.Length);
                return sm2Signer.VerifySignature(signature);
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="raw"></param>
        /// <returns></returns>
        public static byte[] RawToAsn1(byte[] raw)
        {
            byte[] r = new byte[32];
            byte[] s = new byte[32];
            Array.Copy(raw, 0, r, 0, 32);
            Array.Copy(raw, 32, s, 0, 32);

            var derSeq = new DerSequence(
                new DerInteger(new BigInteger(1, r)),
                new DerInteger(new BigInteger(1, s))
            );
            byte[] derSig = derSeq.GetDerEncoded();
            return derSig;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="asn1"></param>
        /// <returns></returns>
        public static byte[] Asn1ToRaw(byte[] asn1)
        {
            // 解析 ASN.1
            Asn1Sequence seq = (Asn1Sequence)Asn1Object.FromByteArray(asn1);
            var r = ((DerInteger)seq[0]).Value.ToByteArrayUnsigned();
            var s = ((DerInteger)seq[1]).Value.ToByteArrayUnsigned();

            // 补齐到 32 字节
            byte[] r32 = new byte[32];
            byte[] s32 = new byte[32];

            Array.Copy(r, 0, r32, 32 - r.Length, r.Length);
            Array.Copy(s, 0, s32, 32 - s.Length, s.Length);

            // 拼接为 64 字节原始签名
            byte[] rawSignature = new byte[64];
            Array.Copy(r32, 0, rawSignature, 0, 32);
            Array.Copy(s32, 0, rawSignature, 32, 32);
            return rawSignature;
        }

        #endregion

        #region 签名和验签，采用ASN.1标准，签名长度为70-72位

        /// <summary>
        /// 签名（用私钥签名，用公钥验证签名）,签名为ASN.1标准的70-72位
        /// </summary>
        /// <param name="privateKey"></param>
        /// <param name="id">注意：null为不使用ID和空数组有区别</param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] Sign(string privateKey, byte[] id, byte[] data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            ArgumentValidation.CheckNull(nameof(privateKey), privateKey);

            ECPrivateKeyParameters privateKeyParameters = ParsePrivateKey(privateKey);

            SM2Signer sm2Signer = new SM2Signer();
            if (id == null)
            {
                sm2Signer.Init(true, privateKeyParameters);
            }
            else
            {
                sm2Signer.Init(true, new ParametersWithID(privateKeyParameters, id));
            }

            sm2Signer.BlockUpdate(data, 0, data.Length);
            return sm2Signer.GenerateSignature();
        }

        /// <summary>
        /// 验证签名信息（用私钥签名，用公钥验证签名），采用ASN.1标准的70-72位
        /// </summary>
        /// <param name="signature"></param>
        /// <param name="data"></param>
        /// <param name="publicKey"></param>
        /// <param name="id">注意：null为不使用ID和空数组有区别</param>
        /// <returns></returns>
        public static bool VerifySign(string publicKey, byte[] id, byte[] data, byte[] signature)
        {
            ArgumentValidation.CheckNull(nameof(publicKey), publicKey);
            ArgumentValidation.CheckNull(nameof(data), data);
            ArgumentValidation.CheckNull(nameof(signature), signature);

            ECPublicKeyParameters publicKeyParameters = ParsePublicKey(publicKey);

            if (signature.Length == 70 || signature.Length == 71 || signature.Length == 72)
            {
                SM2Signer sm2Signer = new SM2Signer();
                if (id == null)
                {
                    sm2Signer.Init(true, publicKeyParameters);
                }
                else
                {
                    sm2Signer.Init(true, new ParametersWithID(publicKeyParameters, id));
                }
                sm2Signer.BlockUpdate(data, 0, data.Length);
                return sm2Signer.VerifySignature(signature);
            }
            else if (signature.Length == 64)
            {
                SM2Signer sm2Signer = new SM2Signer();
                if (id == null)
                {
                    sm2Signer.Init(true, publicKeyParameters);
                }
                else
                {
                    sm2Signer.Init(true, new ParametersWithID(publicKeyParameters, id));
                }
                sm2Signer.BlockUpdate(data, 0, data.Length);
                // 将64字节原始(r,s)转为ASN.1格式（适配SM2Signer验签逻辑）
                byte[] asn1Signature = RawToAsn1(signature);
                return sm2Signer.VerifySignature(asn1Signature);
            }

            return false;
        }

        #endregion

        #region 解析密钥

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyText"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FormatException"></exception>
        private static ECPublicKeyParameters ParsePublicKey(string keyText)
        {
            if (string.IsNullOrWhiteSpace(keyText))
                throw new ArgumentNullException(nameof(keyText));

            // 尝试PEM格式
            if (keyText.StartsWith(PUBLIC_KEY_PEM_HEADER))
            {
                return ParsePemPublicKey(keyText);
            }

            // 尝试HEX格式
            if (IsValidHexKey(keyText))
            {
                return ParseHexPublicKey(keyText);
            }

            // 尝试Base64格式
            if (IsValidBase64Key(keyText))
            {
                return ParseDerPublicKey(Convert.FromBase64String(keyText));
            }

            throw new FormatException("无法识别的公钥格式。支持格式：PEM、HEX或Base64 DER");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyText"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FormatException"></exception>
        private static ECPrivateKeyParameters ParsePrivateKey(string keyText)
        {
            if (string.IsNullOrWhiteSpace(keyText))
                throw new ArgumentNullException(nameof(keyText));

            // 尝试PEM格式
            if (keyText.StartsWith(PRIVATE_KEY_PEM_HEADER))
            {
                return ParsePemPrivateKey(keyText);
            }

            // 尝试HEX格式
            if (IsValidHexKey(keyText))
            {
                return ParseHexPrivateKey(keyText);
            }

            // 尝试Base64格式
            if (IsValidBase64Key(keyText))
            {
                return ParseDerPrivateKey(Convert.FromBase64String(keyText));
            }

            throw new FormatException("无法识别的私钥格式。支持格式：PEM、HEX或Base64 DER");
        }

        #region 密钥各种格式解析方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pem"></param>
        /// <returns></returns>
        private static ECPublicKeyParameters ParsePemPublicKey(string pem)
        {
            using var textReader = new StringReader(pem);
            var pemReader = new PemReader(textReader);
            var publicKey = (ECPublicKeyParameters)pemReader.ReadObject();
            return publicKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        private static ECPublicKeyParameters ParseHexPublicKey(string hex)
        {
            string cleanHex = CleanHex(hex);

            // 公钥应为65字节 (04 + X + Y)
            if (cleanHex.Length != 130)
                throw new FormatException("公钥HEX格式无效：长度应为130字符");

            if (!cleanHex.StartsWith("04"))
                throw new FormatException("公钥HEX格式无效：必须以04开头");

            byte[] keyBytes = Convert.FromHexString(cleanHex);
            return ConvertBytesToPublicKey(keyBytes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="derBytes"></param>
        /// <returns></returns>
        private static ECPublicKeyParameters ParseDerPublicKey(byte[] derBytes)
        {
            return (ECPublicKeyParameters)PublicKeyFactory.CreateKey(derBytes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pem"></param>
        /// <returns></returns>
        private static ECPrivateKeyParameters ParsePemPrivateKey(string pem)
        {
            using var textReader = new StringReader(pem);
            var pemReader = new PemReader(textReader);
            var privateKey = (ECPrivateKeyParameters)pemReader.ReadObject();
            return privateKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        /// <exception cref="FormatException"></exception>
        private static ECPrivateKeyParameters ParseHexPrivateKey(string hex)
        {
            string cleanHex = CleanHex(hex);

            // 私钥应为32字节 (64字符)
            if (cleanHex.Length != 64)
                throw new FormatException("私钥HEX格式无效：长度应为64字符");

            byte[] keyBytes = Convert.FromHexString(cleanHex);
            return new ECPrivateKeyParameters(
                new BigInteger(1, keyBytes),
                new ECDomainParameters(GMNamedCurves.GetByName("sm2p256v1")));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="derBytes"></param>
        /// <returns></returns>
        private static ECPrivateKeyParameters ParseDerPrivateKey(byte[] derBytes)
        {
            return (ECPrivateKeyParameters)PrivateKeyFactory.CreateKey(derBytes);
        }

        #region 辅助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static bool IsValidHexKey(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string clean = CleanHex(input);
            int length = clean.Length;

            // 支持32字节(私钥)或65字节(公钥)的HEX格式
            return length == 64 || length == 130;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static bool IsValidBase64Key(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            try
            {
                // 验证是否包含特殊结构标识头
                if (Convert.FromBase64String(input) is byte[] bytes && bytes.Length > 20)
                {
                    // 检查可能的ASN.1结构标识
                    return bytes[0] == 0x30 || bytes[0] == 0x02;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static string CleanHex(string input)
        {
            input = Regex.Replace(input, @"[^0-9a-fA-F]", "");
            if (input.Length == 66 && input[0] == '0' && input[1] == '0')
            {
                // 很多旧java库的密钥带有前导00，总长度为33字节；在标准实现中为32字节，没有前导00
                // 原因是Java端BigInteger.toByteArray()可能生成 33 字节（如数值高位为 0 时），因此很多工具包直接沿用该格式，避免前缀处理错误。
                return input[2..];
            }
            return input;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyBytes"></param>
        /// <returns></returns>
        private static ECPublicKeyParameters ConvertBytesToPublicKey(byte[] keyBytes)
        {
            // 获取SM2椭圆曲线参数
            X9ECParameters sm2p256v1 = GMNamedCurves.GetByName("sm2p256v1");
            ECDomainParameters domainParams = new ECDomainParameters(
                sm2p256v1.Curve,
                sm2p256v1.G,
                sm2p256v1.N,
                sm2p256v1.H,
                sm2p256v1.GetSeed());

            // 从字节创建椭圆曲线点
            ECPoint point = sm2p256v1.Curve.DecodePoint(keyBytes);

            return new ECPublicKeyParameters(point, domainParams);
        }

        /// <summary>
        /// 
        /// </summary>
        class HexUtils
        {
            private const string pattern = "^[a-f0-9]+$";

            /// <summary>
            /// 
            /// </summary>
            /// <param name="value"></param>
            /// <returns></returns>
            public static bool isHex(string value)
            {
                if (null == value)
                {
                    return false;
                }
                return System.Text.RegularExpressions.Regex.IsMatch(value, pattern);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="str"></param>
            /// <returns></returns>
            public static byte[] decode(String str)
            {
                if (null == str)
                {
                    return null;
                }
                if (isHex(str))
                {
                    return hexStrToByte(str);
                }
                return Org.BouncyCastle.Utilities.Encoders.Base64.Decode(str);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="hexStr"></param>
            /// <returns></returns>
            /// <exception cref="SystemException"></exception>
            public static byte[] hexStrToByte(String hexStr)
            {
                if ((null == hexStr) || (hexStr.Length == 0))
                {
                    return null;
                }
                char[] hexData = hexStr.ToCharArray();
                int len = hexData.Length;
                if ((len & 0x1) != 0)
                {
                    throw new SystemException("Odd number of characters.");
                }
                byte[] out1 = new byte[len >> 1];

                int i = 0;
                for (int j = 0; j < len; i++)
                {
                    int f = toDigit(hexData[j], j) << 4;
                    j++;
                    f |= toDigit(hexData[j], j);
                    j++;
                    out1[i] = ((byte)(f & 0xFF));
                }
                return out1;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="ch"></param>
            /// <param name="index"></param>
            /// <returns></returns>
            /// <exception cref="SystemException"></exception>
            private static int toDigit(char ch, int index)
            {
                int digit = Convert.ToInt32(ch.ToString(), 16);
                //int digit = Character.digit(ch, 16);
                if (digit == -1)
                {
                    throw new SystemException("Illegal hexadecimal character " + ch + " at index " + index);
                }
                return digit;
            }
        }

        #endregion

        #endregion

        #endregion

        #region 辅助类

        /// <summary>
        /// 
        /// </summary>
        private class SM2Param
        {
            public static String[] ecc_param = { "FFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF00000000FFFFFFFFFFFFFFFF", "FFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF00000000FFFFFFFFFFFFFFFC", "28E9FA9E9D9F5E344D5A9E4BCF6509A7F39789F515AB8F92DDBCBD414D940E93", "FFFFFFFEFFFFFFFFFFFFFFFFFFFFFFFF7203DF6B21C6052B53BBF40939D54123", "32C4AE2C1F1981195F9904466A39C9948FE30BBFF2660BE1715A4589334C74C7", "BC3736A2F4F6779C59BDCEE36B692153D0A9877CC62A474002DF32E52139F0A0" };
            public BigInteger ecc_p;
            public BigInteger ecc_a;
            public BigInteger ecc_b;
            public BigInteger ecc_n;
            public BigInteger ecc_gx;
            public BigInteger ecc_gy;
            public Org.BouncyCastle.Math.EC.ECCurve ecc_curve;
            public ECDomainParameters ecc_bc_spec;

            public SM2Param()
            {
                this.ecc_p = new BigInteger(ecc_param[0], 16);
                this.ecc_a = new BigInteger(ecc_param[1], 16);
                this.ecc_b = new BigInteger(ecc_param[2], 16);
                this.ecc_n = new BigInteger(ecc_param[3], 16);
                this.ecc_gx = new BigInteger(ecc_param[4], 16);
                this.ecc_gy = new BigInteger(ecc_param[5], 16);
                this.ecc_curve = new FpCurve(ecc_p, ecc_a, ecc_b, ecc_n, BigInteger.One);
                this.ecc_bc_spec = new ECDomainParameters(this.ecc_curve, this.ecc_curve.CreatePoint(this.ecc_gx, this.ecc_gy), this.ecc_n);
            }
        }

        #endregion
    }
}
