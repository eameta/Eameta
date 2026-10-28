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
using System.Diagnostics;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Expressive;
using Ea.Expressive.SystemParameters;

namespace Ea;

/// <summary>
/// 
/// </summary>
public static class DateUtil
{
    /// <summary>
    /// 最小值系统参数名
    /// </summary>
    public static readonly string MinValueParameterName = AbstractSystemParameter.BuildName(typeof(MinDateParameter));

    /// <summary>
    /// 最大值系统参数名
    /// </summary>
    public static readonly string MaxValueParameterName = AbstractSystemParameter.BuildName(typeof(MaxDateParameter));

    /// <summary>
    /// 易元平台的生日（用于系统中的一些计算参考，如：计数器起始点，版本简化计算方法等）
    /// </summary>
    public static readonly DateOnly EametaBirthday = new DateOnly(2012, 5, 7);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="date1"></param>
    /// <param name="date2"></param>
    /// <returns></returns>
    public static DateOnly Max(DateOnly date1, DateOnly date2)
    {
        return date1 > date2 ? date1 : date2;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="date1"></param>
    /// <param name="date2"></param>
    /// <returns></returns>
    public static DateOnly Min(DateOnly date1, DateOnly date2)
    {
        return date1 > date2 ? date2 : date1;
    }

    /// <summary>
    /// 是否为实际值（即不是边缘值）
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static bool IsActual(DateOnly date)
    {
        return date > DateOnly.MinValue && date < DateOnly.MaxValue;
    }

    #region 周计算（与应用设置相关）

    /// <summary>
    /// 获取指定日期在一周中的索引位置
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static int GetIndexOfWeek(IRunningContext runningContext, DateOnly date)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        return runningContext.Service<ICalendarSettingsService>().Model.GetIndexOfWeek(date);
    }

    /// <summary>
    /// 获取指定日期的周初
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static DateOnly GetWeekStart(IRunningContext runningContext, DateOnly date)
    {
        ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
        return runningContext.Service<ICalendarSettingsService>().Model.GetWeekStart(date);
    }

    #endregion
}