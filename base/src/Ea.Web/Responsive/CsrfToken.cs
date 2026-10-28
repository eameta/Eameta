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

using Ea.Security;
using Ea.Web.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace Ea.Web.Responsive;

/// <summary>
/// CSRF Token帮助类（CSRF跨站请求伪造）
/// </summary>
public static class CsrfToken
{
    /// <summary>
    /// 生成合法的CSRF Token
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public static string Create(IRunningContext runningContext)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

        byte[] secretKey = RequestConfiguration.GetCurrent(runningContext.Kernel).CsrfSecretKeyBytes;
        int nonce = RandomNumberGenerator.GetInt32(int.MaxValue);
        long timestamp = DateTimeUtil.GetTicksFromBirthday();
        string data = $"{nonce}.{timestamp}";
        string signature = HashUtil.ComputeHmac(HashType.Sm3, BinaryFormatType.Base64UrlSafe, secretKey, Encoding.UTF8.GetBytes(data));
        return $"{data}.{signature}";
    }

    /// <summary>
    /// 检查CSRF Token的合法性
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="csrfToken"></param>
    /// <returns></returns>
    public static bool Check(IRunningContext runningContext, string csrfToken)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

        if (string.IsNullOrEmpty(csrfToken))
        {
            return false;
        }

        string[] parts = csrfToken.Split('.');
        if (parts.Length != 3)
        {
            return false;
        }

        string nonce = parts[0];
        string timestamp = parts[1];
        string signature = parts[2];

        string data = $"{nonce}.{timestamp}";
        byte[] secretKey = RequestConfiguration.GetCurrent(runningContext.Kernel).CsrfSecretKeyBytes;
        return signature == HashUtil.ComputeHmac(HashType.Sm3, BinaryFormatType.Base64UrlSafe, secretKey, Encoding.UTF8.GetBytes(data));
    }
}
