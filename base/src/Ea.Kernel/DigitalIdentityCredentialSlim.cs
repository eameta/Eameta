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

using Ea.Properties;
using Ea.Security;
using Ea.Text;
using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Ea;

/// <summary>
/// 数字身份证书简化版
/// </summary>
public class DigitalIdentityCredentialSlim
{
    /// <summary>
    /// 证书ID
    /// </summary>
    public Comb Id
    {
        get;
        protected set;
    }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime DateTime
    {
        get => Id.GetLocalDateTime();
    }

    /// <summary>
    /// 持有人
    /// </summary>
    public string Licensee
    {
        get;
        protected set;
    }

    /// <summary>
    /// 证书版本，默认版本为0
    /// </summary>
    public int Version
    {
        get;
        protected set;
    }

    /// <summary>
    /// 正版
    /// </summary>
    public bool Verified
    {
        get;
        protected set;
    }

    /// <summary>
    /// 
    /// </summary>
    public Exception Exception
    {
        get;
        internal set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private void Validate()
    {
        ArgumentValidation.CheckEmpty(nameof(Id), Id);

        Validate(nameof(Licensee), Licensee);
        ArgumentValidation.CheckStringLength(nameof(Licensee), Licensee, 120);

        ArgumentValidation.CheckRange(nameof(Version), Version, 0, 99);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return $"{nameof(Id)}={Id};{nameof(Licensee)}={Licensee};{nameof(Version)}={Version}";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static DigitalIdentityCredentialSlim ParseSlim(string text)
    {
        ArgumentValidation.CheckNull(nameof(text), text);
        string[] segments = text.Split(';');
        if (segments.Length != 3)
        {
            throw new ArgumentException("证书格式异常");
        }

        DigitalIdentityCredentialSlim dic = new DigitalIdentityCredentialSlim();
        foreach(string segment in segments)
        {
            string[] parts = segment.Split('=');
            if (parts.Length != 2)
            {
                throw new ArgumentException("证书格式异常");
            }

            string name = parts[0];
            string value = parts[1];
            switch (name)
            {
                case nameof(Id):
                    dic.Id = Comb.Parse(value);
                    break;

                case nameof(Licensee):
                    dic.Licensee = value;
                    break;

                case nameof(Version):
                    dic.Version = Plain.DeserializeInt32(value);
                    break;

                default:
                    throw new ArgumentException("证书格式异常");
            }
        }

        dic.Validate();
        return dic;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="variableName"></param>
    /// <param name="value"></param>
    private static void Validate(string variableName, string value)
    {
        ArgumentValidation.CheckEmpty(variableName, value);

        for (int i = 0; i < value.Length; i++)
        {
            if (!VisibleClearlyCharFilter.IsValid(value[i]))
            {
                throw new ArgumentOutOfRangeException(variableName, "含有不可见的非法字符");
            }

            switch (value[i])
            {
                case ';':
                case '=':
                case ' ':
                    throw new ArgumentOutOfRangeException(variableName, "不允许;=和空格字符");
            }
        }
    }

    /// <summary>
    /// 创建数字身份证书并验证签名
    /// </summary>
    /// <param name="credentialContent"></param>
    /// <returns></returns>
    public static DigitalIdentityCredentialSlim CreateSlim(string credentialContent)
    {
        ArgumentValidation.CheckEmpty(nameof(credentialContent), credentialContent);

        var parts = credentialContent.Split('.');
        if (parts.Length != 2)
        {
            throw new DigitalIdentityCredentialException("证书内容格式异常");
        }

        string bodyBase64 = parts[0];
        byte[] bodyBytes = ZipUtil.UnzipBrotli(Base64UrlSafe.GetBytes(bodyBase64));
        string body = Encoding.UTF8.GetString(bodyBytes);
        DigitalIdentityCredentialSlim credential = ParseSlim(body);

        // 验证签名
        string signatureBase64 = parts[1];
        byte[] signatureBytes = Base64UrlSafe.GetBytes(signatureBase64);
        string publicKey = DigitalIdentityCredential.PublicKeys[credential.Version];
        credential.Verified = Sm2Crypt.VerifySignGm(publicKey, bodyBytes, signatureBytes);

        return credential;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static DigitalIdentityCredentialSlim CreateFreeSlim()
    {
        DigitalIdentityCredentialSlim credential = new DigitalIdentityCredentialSlim();
        credential.Id = Comb.Empty;
        credential.Licensee = "开源免费";
        return credential;
    }
}
