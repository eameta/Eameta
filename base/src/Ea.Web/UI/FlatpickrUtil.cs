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

namespace Ea.Web.UI;

/// <summary>
/// 
/// </summary>
public static class FlatpickrUtil
{
    /// <summary>
    /// 根据日期时间的编辑精度获取 .NET 格式字符串
    /// </summary>
    /// <param name="precise"></param>
    /// <returns></returns>
    public static string GetFormat(DateTimePrecise precise)
    {
        switch (precise)
        {
            case DateTimePrecise.Second:
                return "yyyy-MM-dd HH:mm:ss";
            case DateTimePrecise.Minute:
                return "yyyy-MM-dd HH:mm";
            case DateTimePrecise.Hour:
                return "yyyy-MM-dd HH";
            case DateTimePrecise.Month:
                return "yyyy-MM";
            case DateTimePrecise.Year:
                return "yyyy";
            default:
                return "yyyy-MM-dd";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="csharpFormat"></param>
    /// <returns></returns>
    public static string GetaDateFormat(string csharpFormat)
    {
        if (string.IsNullOrEmpty(csharpFormat))
        {
            return csharpFormat;
        }

        return csharpFormat
            // 四位年份
            .Replace("yyyy", "Y")
            // 两位年份
            .Replace("yy", "y")
            // 月份（带前导零）
            .Replace("MM", "m")
            // 月份（不带前导零）
            .Replace("M", "n")
            // 日期
            .Replace("dd", "d")
            // 日期
            .Replace("d", "j")
            // 小时
            .Replace("HH", "H")
            // 分钟
            .Replace("mm", "i")
            // 秒
            .Replace("ss", "s");
    }
}
