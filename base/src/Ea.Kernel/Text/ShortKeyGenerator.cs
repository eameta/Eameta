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

namespace Ea.Text;

/// <summary>
/// 
/// </summary>
public static class ShortKeyGenerator
{
    // 去掉了易混淆字符：0、1、O、I、l、o
    // 共 56 个字符，4 位空间约 983 万，足够 100 个字段使用
    private const string DefaultCharset = "23456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz";

    /// <summary>
    /// 生成一个短键，例如 f_9k3a
    /// </summary>
    /// <param name="prefix">前缀</param>
    /// <param name="length">随机部分长度，默认 4</param>
    /// <param name="charset">自定义字符集，默认已去除易混淆字符</param>
    public static string Generate(string prefix, int length = 4, string? charset = null)
    {
        ArgumentValidation.CheckRange(nameof(length), length, 1, 32);

        charset ??= DefaultCharset;
        ArgumentValidation.CheckRange($"{nameof(charset)}.{nameof(length)}", charset.Length, 2, 128);

        var sb = new StringBuilder(prefix.Length + length);
        sb.Append(prefix);

        for (int i = 0; i < length; i++)
        {
            int index = RandomNumberGenerator.GetInt32(charset.Length);
            sb.Append(charset[index]);
        }

        return sb.ToString();
    }

    /// <summary>
    /// 生成唯一短键，若冲突则重试。
    /// </summary>
    /// <param name="exists">检查短键是否已存在的委托，例如查数据库或内存集合</param>
    /// <param name="prefix">前缀</param>
    /// <param name="length">随机部分长度，默认 4</param>
    /// <param name="charset">自定义字符集</param>
    /// <param name="maxAttempts">最大重试次数</param>
    public static string GenerateUnique(Func<string, bool> exists, string prefix, int length = 4, string? charset = null, int maxAttempts = 100)
    {
        ArgumentNullException.ThrowIfNull(exists);

        for (int i = 0; i < maxAttempts; i++)
        {
            string key = Generate(prefix, length, charset);
            if (!exists(key))
                return key;
        }

        throw new InvalidOperationException("无法生成唯一短键，请增加长度或检查冲突检查逻辑。");
    }
}
