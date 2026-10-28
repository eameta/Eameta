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

using Ea.Data;
using Ea.Security;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SsoClient
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        internal SsoClient(SsoClientBentitySpec bentitySpec, Edata data)
        {
            Id = data.Id;
            SignKey = data.GetString(bentitySpec.SignKeyBfield.EntityFieldName);
            SignType = data.GetEnum<HashType>(bentitySpec.SignTypeBfield.EntityFieldName);
            SecretKey = data.GetString(bentitySpec.SecretKeyBfield.EntityFieldName);
            if (!string.IsNullOrEmpty(SecretKey))
            {
                SecretKeyBytes = Formatter.HexToBytes(SecretKey);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SignKey
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public HashType SignType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SecretKey
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        private byte[] SecretKeyBytes
        {
            get;
        }

        public bool HasSecretKey
        {
            get => SecretKeyBytes != null;
        }

        #region 签名及校验

        /// <summary>
        /// 校验签名
        /// </summary>
        /// <param name="redirect"></param>
        /// <param name="nonce"></param>
        /// <param name="timestamp"></param>
        /// <param name="sign"></param>
        /// <returns></returns>
        public bool CheckSign(string redirect, string nonce, long timestamp, string sign)
        {
            string calculatedSign = Sign(SignType, Id, redirect, nonce, timestamp, SignKey);
            return calculatedSign == sign;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hashType"></param>
        /// <param name="clientId"></param>
        /// <param name="redirect"></param>
        /// <param name="nonce"></param>
        /// <param name="timestamp"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Sign(HashType hashType, Comb clientId, string redirect, string nonce, long timestamp, string key)
        {
            StringBuilder builder = new StringBuilder()
               .Append(clientId.ToString())
               .Append(Formatter.SPACE_CHAR).Append(redirect)
               .Append(Formatter.SPACE_CHAR).Append(nonce)
               .Append(Formatter.SPACE_CHAR).Append(timestamp.ToString())
               .Append(Formatter.SPACE_CHAR).Append(key);
            return HashUtil.Compute(hashType, BinaryFormatType.Base64UrlSafe, builder.ToString());
        }

        /// <summary>
        /// 校验签名
        /// </summary>
        /// <param name="code"></param>
        /// <param name="nonce"></param>
        /// <param name="timestamp"></param>
        /// <param name="sign"></param>
        /// <returns></returns>
        public bool CheckSign(Comb code, string nonce, long timestamp, string sign)
        {
            string calculatedSign = Sign(SignType, Id, code, nonce, timestamp, SignKey);
            return calculatedSign == sign;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hashType"></param>
        /// <param name="clientId"></param>
        /// <param name="code"></param>
        /// <param name="nonce"></param>
        /// <param name="timestamp"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Sign(HashType hashType, Comb clientId, Comb code, string nonce, long timestamp, string key)
        {
            StringBuilder builder = new StringBuilder()
               .Append(clientId.ToString())
               .Append(Formatter.SPACE_CHAR).Append(code.ToString())
               .Append(Formatter.SPACE_CHAR).Append(nonce)
               .Append(Formatter.SPACE_CHAR).Append(timestamp.ToString())
               .Append(Formatter.SPACE_CHAR).Append(key);
            return HashUtil.Compute(hashType, BinaryFormatType.Base64UrlSafe, builder.ToString());
        }

        #endregion

        #region 认证码

        /// <summary>
        /// 创建Code
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        public Comb CreateCode(IRunningContext runningContext, Identity identity)
        {
            SsoCodeBentitySpec bentitySpec = BentitySpec.Get<SsoCodeBentitySpec>(runningContext);
            Edata data = runningContext.Service<IBentityService>().Get(bentitySpec.EntityName).CreateNew(runningContext, Comb.NewComb());
            data[bentitySpec.ClientBfield.EntitySicite.LocalIdFieldName] = Id;
            data[bentitySpec.IdentityBfield.EntitySicite.LocalIdFieldName] = identity.Id;
            data[bentitySpec.ExpiryTimeBfield.EntityFieldName] = DateTimeUtil.NowOffset().AddMinutes(10);
            Data.Command.EdataCommand.Execute(runningContext, data);
            return data.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public Comb GetIdentityIdByCode(IRunningContext runningContext, Comb code)
        {
            SsoCodeBentitySpec bentitySpec = BentitySpec.Get<SsoCodeBentitySpec>(runningContext);
            Edata data = Inquiry.Get(runningContext, bentitySpec.EntityName, code);
            if (data.GetDateTimeOffset(bentitySpec.ExpiryTimeBfield.EntityFieldName) < DateTimeUtil.NowOffset())
            {
                throw new EaException("单点认证码已失效");
            }
            return data.GetComb(bentitySpec.IdentityBfield.EntitySicite.LocalIdFieldName);
        }

        #endregion

        #region 消息加密解密

        /// <summary>
        /// 
        /// </summary>
        /// <param name="original"></param>
        /// <returns></returns>
        public string Encrypt(string original)
        {
            ArgumentValidation.CheckNull(nameof(original), original);
            if (HasSecretKey)
            {
                return Convert.ToBase64String(Sm4Crypt.Encrypt(SecretKeyBytes, Encoding.UTF8.GetBytes(original)));
            }
            return original;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="encrypted"></param>
        /// <param name="secretKeyBytes"></param>
        /// <returns></returns>
        public static string Decrypt(string encrypted, byte[] secretKeyBytes)
        {
            ArgumentValidation.CheckNull(nameof(encrypted), encrypted);
            ArgumentValidation.CheckNull(nameof(secretKeyBytes), secretKeyBytes);
            return Encoding.UTF8.GetString(Sm4Crypt.Decrypt(secretKeyBytes, Convert.FromBase64String(encrypted)));
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static SsoClient Get(IRunningContext runningContext, Comb id)
        {
            return runningContext.Service<SsoClientService>().Get(id);
        }
    }
}
