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
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Ea.Oauth21;

/// <summary>
/// 不透明令牌的生成、摘要与 PKCE 校验工具。
/// <para>
/// 令牌明文只在签发响应中出现一次，服务端一律只保存摘要：
/// <list type="bullet">
/// <item><description>令牌与客户端密钥类摘要使用 SHA-256 的十六进制小写文本（64 字符）；</description></item>
/// <item><description>PKCE 的 code_challenge 使用 BASE64URL(SHA256(ASCII(code_verifier)))，即 RFC 7636 的 S256。</description></item>
/// </list>
/// 全部基于 <see cref="System.Security.Cryptography"/>，不引入任何第三方加密包。
/// </para>
/// </summary>
public static class Oauth21TokenGenerator
{
    /// <summary>
    /// 随机令牌的字节长度（256 位随机性）。
    /// </summary>
    private const int TokenByteLength = 32;

    /// <summary>
    /// 生成随机的不透明令牌（BASE64URL 文本，无填充）。
    /// </summary>
    /// <returns>令牌明文。</returns>
    public static string CreateToken()
    {
        byte[] bytes = new byte[TokenByteLength];
        using (RandomNumberGenerator generator = RandomNumberGenerator.Create())
        {
            generator.GetBytes(bytes);
        }

        return ToBase64Url(bytes);
    }

    /// <summary>
    /// 计算文本的 SHA-256 摘要（十六进制小写，64 字符）。
    /// </summary>
    /// <param name="value">待摘要的文本。</param>
    /// <returns>摘要文本。</returns>
    public static string ComputeHash(string value)
    {
        ArgumentValidation.CheckNull(nameof(value), value);

        byte[] hash = ComputeSha256(Encoding.UTF8.GetBytes(value));
        StringBuilder builder = new StringBuilder(hash.Length * 2);
        foreach (byte item in hash)
        {
            builder.Append(item.ToString("x2", CultureInfo.InvariantCulture));
        }

        return builder.ToString();
    }

    /// <summary>
    /// 计算 PKCE S256 的 code_challenge：BASE64URL(SHA256(ASCII(code_verifier)))。
    /// </summary>
    /// <param name="codeVerifier">客户端提供的 code_verifier。</param>
    /// <returns>code_challenge。</returns>
    public static string ComputeCodeChallenge(string codeVerifier)
    {
        ArgumentValidation.CheckNull(nameof(codeVerifier), codeVerifier);

        return ToBase64Url(ComputeSha256(Encoding.ASCII.GetBytes(codeVerifier)));
    }

    /// <summary>
    /// 以固定时间比较两段文本，避免因比较耗时差异泄露信息。
    /// </summary>
    /// <param name="left">文本一。</param>
    /// <param name="right">文本二。</param>
    /// <returns>两段文本相等时返回 true。</returns>
    public static bool FixedTimeEquals(string left, string right)
    {
        if (left == null || right == null)
        {
            return false;
        }

        return FixedTimeEquals(Encoding.UTF8.GetBytes(left), Encoding.UTF8.GetBytes(right));
    }

    /// <summary>
    /// 以固定时间比较两个字节数组。
    /// </summary>
    /// <param name="left">字节数组一。</param>
    /// <param name="right">字节数组二。</param>
    /// <returns>两个数组相等时返回 true。</returns>
    public static bool FixedTimeEquals(byte[] left, byte[] right)
    {
        if (left == null || right == null || left.Length != right.Length)
        {
            return false;
        }

        int difference = 0;
        for (int i = 0; i < left.Length; i++)
        {
            difference |= left[i] ^ right[i];
        }

        return difference == 0;
    }

    /// <summary>
    /// 计算字节数组的 SHA-256。
    /// </summary>
    /// <param name="value">待摘要的字节数组。</param>
    /// <returns>摘要字节数组。</returns>
    private static byte[] ComputeSha256(byte[] value)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(value);
        }
    }

    /// <summary>
    /// 转为 BASE64URL 文本（去掉填充，'+'→'-'、'/'→'_'）。
    /// </summary>
    /// <param name="bytes">字节数组。</param>
    /// <returns>BASE64URL 文本。</returns>
    private static string ToBase64Url(byte[] bytes)
    {
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }
}
