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
/// 数字身份证书（本平台的正版凭证）
/// </summary>
public sealed class DigitalIdentityCredential: DigitalIdentityCredentialSlim
{
    /// <summary>
    /// 
    /// </summary>
    public const string CustomPath = $"__{nameof(DigitalIdentityCredential)}__";

    /// <summary>
    /// 
    /// </summary>
    internal readonly static string[] PublicKeys = new string[]
    {
        "0452162a2cca9f3893d8ebdf00f4975650f85794b33d75559bc7a602ef9c44064a025064a8fa7760e102db2936e6e891b1e99182bd9501bdf0d3b59d2324ed9968"
    };

    /// <summary>
    /// 产品
    /// </summary>
    public string Product
    {
        get;
        private set;
    }

    /// <summary>
    /// 产品等级
    /// </summary>
    public ProductLevel Level
    {
        get;
        private set;
    }

    /// <summary>
    /// 商业版
    /// </summary>
    public bool Commercial
    {
        get => Verified && IsCommercial(Level);
    }

    /// <summary>
    /// 选项
    /// </summary>
    public DigitalIdentityCredentialOptions Options
    {
        get;
        private set;
    }

    /// <summary>
    /// 数量
    /// </summary>
    public int Count
    {
        get;
        private set;
    } = 1;

    /// <summary>
    /// 简化版证书（用于对外展示）
    /// </summary>
    public string Slim
    {
        get;
        private set;
    }

    /// <summary>
    /// 获取证书摘要
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public string GetBrief(Kernel kernel)
    {
        return string.Format(Resources.TypeRes_Ea_DigitalIdentityCredential_BriefTemplate, Id, Licensee,
            Product == Kernel.ProductKey ? Kernel.SoftwareName : Product,
            kernel.Resource.GetString(Level),
            Count == int.MaxValue ? kernel.Resource.GetString(UsualText.Unlimited): Count);
    }

    /// <summary>
    /// 获取等级说明
    /// </summary>
    /// <returns></returns>
    public string GetLevelSpec()
    {
        switch (Level)
        {
            case ProductLevel.Free:
                return Resources.TypeRes_Ea_DigitalIdentityCredential_Free;

            case ProductLevel.Trial:
                return Resources.TypeRes_Ea_DigitalIdentityCredential_Trial;

            case ProductLevel.Enterprise:
                return Resources.TypeRes_Ea_DigitalIdentityCredential_Enterprise;

            case ProductLevel.Distribution:
                return Resources.TypeRes_Ea_DigitalIdentityCredential_Distribution;

            default:
                return Resources.TypeRes_Ea_DigitalIdentityCredential_Free;
        }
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

        Validate(nameof(Product), Product);
        ArgumentValidation.CheckStringLength(nameof(Product), Product, 20);

        ArgumentValidation.CheckRange(nameof(Count), Count, 0, int.MaxValue);

        ArgumentValidation.CheckRange(nameof(Version), Version, 0, 99);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override string ToString()
    {
        return $"{nameof(Id)}={Id};{nameof(Licensee)}={Licensee};{nameof(Product)}={Product};{nameof(Level)}={Level};{nameof(Options)}={(int)Options};{nameof(Count)}={Count};{nameof(Version)}={Version}";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static DigitalIdentityCredential Parse(string text)
    {
        ArgumentValidation.CheckNull(nameof(text), text);

        string[] segments = text.Split(';');
        if (segments.Length != 7)
        {
            throw new ArgumentException("证书格式异常");
        }

        DigitalIdentityCredential dic = new DigitalIdentityCredential();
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

                case nameof(Product):
                    dic.Product = value;
                    break;

                case nameof(Level):
                    dic.Level = Plain.DeserializeEnum<ProductLevel>(value);
                    break;

                case nameof(Options):
                    dic.Options = Plain.DeserializeEnum<DigitalIdentityCredentialOptions>(value);
                    break;

                case nameof(Count):
                    dic.Count = Plain.DeserializeInt32(value);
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
    public static DigitalIdentityCredential Create(string credentialContent)
    {
        ArgumentValidation.CheckEmpty(nameof(credentialContent), credentialContent);

        var contents = credentialContent.Split("#");
        if (contents.Length != 2)
        {
            throw new DigitalIdentityCredentialException("证书内容格式异常");
        }

        var parts = contents[0].Split('.');
        if (parts.Length != 2)
        {
            throw new DigitalIdentityCredentialException("证书内容格式异常");
        }

        string bodyBase64 = parts[0];
        byte[] bodyBytes = ZipUtil.UnzipBrotli(Base64UrlSafe.GetBytes(bodyBase64));
        string body = Encoding.UTF8.GetString(bodyBytes);
        DigitalIdentityCredential credential = Parse(body);

        // 验证签名
        string signatureBase64 = parts[1];
        byte[] signatureBytes = Base64UrlSafe.GetBytes(signatureBase64);
        string publicKey = PublicKeys[credential.Version];
        credential.Verified = Sm2Crypt.VerifySignGm(publicKey, bodyBytes, signatureBytes);

        // 验证简化版签名
        if (credential.Verified)
        {
            credential.Verified = CreateSlim(contents[1]).Verified;
            credential.Slim = contents[1];
        }

        return credential;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static DigitalIdentityCredential CreateFree()
    {
        DigitalIdentityCredential credential = new DigitalIdentityCredential();
        credential.Licensee = "免费用户（仅限非商业用途）";
        credential.Product = Kernel.ProductKey;
        credential.Level = ProductLevel.Free;
        credential.Id = Comb.Empty;
        return credential;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public static DigitalIdentityCredential CreateTrial()
    {
        DigitalIdentityCredential credential = new DigitalIdentityCredential();
        credential.Licensee = "体验用户（仅限非商业用途）";
        credential.Product = Kernel.ProductKey;
        credential.Level = ProductLevel.Trial;
        credential.Id = Comb.Empty;
        return credential;
    }

    /// <summary>
    /// 是否是商业版本
    /// </summary>
    /// <param name="productLevel"></param>
    /// <returns></returns>
    public static bool IsCommercial(ProductLevel productLevel)
    {
        return productLevel == ProductLevel.Enterprise || productLevel == ProductLevel.Distribution;
    }
}
