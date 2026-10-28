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
using System.Data;

namespace Ea.Data.Primitive;

/// <summary>
/// 
/// </summary>
public sealed class DateTimeOffsetType : DataType, ILengthBased
{
    /// <summary>
    /// 
    /// </summary>
    public const int LOW_LENGTH = 6;

    /// <summary>
    /// 
    /// </summary>
    public const int HIGH_LENGTH = 8;

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateTimeOffsetType Low = new DateTimeOffsetType();

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateTimeOffsetType High = new DateTimeOffsetType(HIGH_LENGTH);

    /// <summary>
    /// 
    /// </summary>
    public readonly DateTimeOffset MinValue;

    /// <summary>
    /// 
    /// </summary>
    public readonly DateTimeOffset MaxValue;

    /// <summary>
    /// 
    /// </summary>
    public DateTimeOffsetType(): this(LOW_LENGTH)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="length"></param>
    public DateTimeOffsetType(int length) : base(DbType.DateTimeOffset, length <= LOW_LENGTH ? LOW_LENGTH : HIGH_LENGTH)
    {
        if (length == LOW_LENGTH)
        {
            MinValue = new DateTimeOffset(DateTimeOffset.MinValue.Year, DateTimeOffset.MinValue.Month, DateTimeOffset.MinValue.Day,
                                          DateTimeOffset.MinValue.Hour, DateTimeOffset.MinValue.Minute, DateTimeOffset.MinValue.Second, TimeSpan.Zero);
            MaxValue = new DateTimeOffset(DateTimeOffset.MaxValue.Year, DateTimeOffset.MaxValue.Month, DateTimeOffset.MaxValue.Day,
                                          DateTimeOffset.MaxValue.Hour, DateTimeOffset.MaxValue.Minute, DateTimeOffset.MaxValue.Second, TimeSpan.Zero);
        }
        else
        {
            MinValue = new DateTimeOffset(DateTimeOffset.MinValue.Year, DateTimeOffset.MinValue.Month, DateTimeOffset.MinValue.Day,
                                          DateTimeOffset.MinValue.Hour, DateTimeOffset.MinValue.Minute, DateTimeOffset.MinValue.Second, TimeSpan.Zero);
            MaxValue = new DateTimeOffset(DateTimeOffset.MaxValue.Year, DateTimeOffset.MaxValue.Month, DateTimeOffset.MaxValue.Day,
                                          DateTimeOffset.MaxValue.Hour, DateTimeOffset.MaxValue.Minute, DateTimeOffset.MaxValue.Second, 999, TimeSpan.Zero).AddTicks(9990);
        }
    }

    /// <summary>
    /// 数据类型名称
    /// </summary>
    public override string Name
    {
        get { return "DateTimeOffset"; }
    }

    /// <summary>
    /// 数据类型的默认值
    /// </summary>
    public override object DefaultValue
    {
        get { return MinValue; }
    }

    /// <summary>
    /// 
    /// </summary>
    public override object EmptyValue
    {
        get { return MinValue; }
    }

    /// <summary>
    /// .NET数据类型
    /// </summary>
    public override Type NetType
    {
        get { return BaseTypeUtil.TypeDateTimeOffset; }
    }

    #region ILengthBased 成员

    DataType ILengthBased.Create(int length)
    {
        return length == LOW_LENGTH ? Low : High;
    }

    #endregion

    #region 规范处理数据

    /// <summary>
    /// 规范处理数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    protected override object RegularImpl(object value)
    {
        // 兼容底层仍为 DateTime 的值（字段定义/数据尚未迁移为 DateTimeOffset）
        if (value is DateTime dateTime)
        {
            return Regular(DateTimeUtil.ToDateTimeOffset(dateTime));
        }
        return Regular((DateTimeOffset)value);
    }

    /// <summary>
    /// 规范处理数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public DateTimeOffset Regular(DateTimeOffset value)
    {
        if (Length == LOW_LENGTH)
        {
            // 低精度仅截断到秒，必须保留时区偏移（不能归零，否则会改变绝对时间）
            long ticks = value.Ticks - (value.Ticks % TimeSpan.TicksPerSecond);
            return new DateTimeOffset(ticks, value.Offset);
        }
        else
        {
            long ticks = value.Ticks - (value.Ticks % 10);
            return new DateTimeOffset(ticks, value.Offset);
        }
    }

    #endregion

    #region 是否实际值（即非边缘值）

    /// <summary>
    /// 是否实际值（即非边缘值）
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    protected override bool IsActualImpl(object value)
    {
        return IsActual((DateTimeOffset)value);
    }

    /// <summary>
    /// 是否实际值（即非边缘值）
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool IsActual(DateTimeOffset value)
    {
        return value > MinValue && value < MaxValue;
    }

    #endregion
}