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
public sealed class DateTimeType : DataType, ILengthBased
{
    /// <summary>
    /// 
    /// </summary>
    public static readonly DateTime OldMinValue = new DateTime(1900, 1, 1);

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateTime OldMaxValue = new DateTime(2999, 1, 1);

    /// <summary>
    /// 
    /// </summary>
    public const int DEFAULT_LENGTH = 6;

    /// <summary>
    /// 
    /// </summary>
    public const int HIGH_LENGTH = 8;

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateTimeType Default = new DateTimeType();

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateTimeType High = new DateTimeType(HIGH_LENGTH);

    /// <summary>
    /// 最小值
    /// </summary>
    public readonly DateTime MinValue;

    /// <summary>
    /// 最大值
    /// </summary>
    public readonly DateTime MaxValue;

    /// <summary>
    /// 
    /// </summary>
    public DateTimeType()
        : this(DEFAULT_LENGTH)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    public DateTimeType(int length)
        : base(DbType.DateTime2, length <= DEFAULT_LENGTH ? DEFAULT_LENGTH: HIGH_LENGTH)
    {
        if (length <= DEFAULT_LENGTH)
        {
            MinValue = new DateTime(DateTime.MinValue.Year, DateTime.MinValue.Month, DateTime.MinValue.Day,
                                    DateTime.MinValue.Hour, DateTime.MinValue.Minute, DateTime.MinValue.Second, DateTimeKind.Unspecified);

            MaxValue = new DateTime(DateTime.MaxValue.Year, DateTime.MaxValue.Month, DateTime.MaxValue.Day,
                                    DateTime.MaxValue.Hour, DateTime.MaxValue.Minute, DateTime.MaxValue.Second, DateTimeKind.Unspecified);
        }
        else
        {
            MinValue = new DateTime(DateTime.MinValue.Year, DateTime.MinValue.Month, DateTime.MinValue.Day,
                                    DateTime.MinValue.Hour, DateTime.MinValue.Minute, DateTime.MinValue.Second,
                                    DateTime.MinValue.Millisecond, DateTimeKind.Unspecified);

            MaxValue = new DateTime(DateTime.MaxValue.Year, DateTime.MaxValue.Month, DateTime.MaxValue.Day,
                                    DateTime.MaxValue.Hour, DateTime.MaxValue.Minute, DateTime.MaxValue.Second,
                                    DateTime.MaxValue.Millisecond, DateTimeKind.Unspecified).AddTicks(9990);
        }
    }

    /// <summary>
    /// 数据类型名称
    /// </summary>
    public override string Name
    {
        get { return "DateTime"; }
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
        get { return BaseTypeUtil.TypeDateTime; }
    }

    #region ILengthBased 成员

    DataType ILengthBased.Create(int length)
    {
        return length == DEFAULT_LENGTH ? Default : High;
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
        return Regular((DateTime)value);
    }

    /// <summary>
    /// 规范处理数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public DateTime Regular(DateTime value)
    {
        if (value <= OldMinValue)
        {
            value = MinValue;
        }
        else if (value >= OldMaxValue)
        {
            value = MaxValue;
        }

        if (Length == DEFAULT_LENGTH)
        {
            return new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second);
        }
        else
        {
            long ticks = value.Ticks - (value.Ticks % 10);
            return new DateTime(ticks);
        }
    }

    #endregion

    /// <summary>
    /// 是否实际值（即非边缘值）
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    protected override bool IsActualImpl(object value)
    {
        return IsActual((DateTime)value);
    }

    /// <summary>
    /// 是否实际值（即非边缘值）
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public bool IsActual(DateTime dateTime)
    {
        return dateTime > MinValue && dateTime < MaxValue;
    }
}