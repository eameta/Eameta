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
public sealed class DateType : DataType
{
    /// <summary>
    /// 
    /// </summary>
    public static readonly DateType Default = new DateType();

    /// <summary>
    /// 
    /// </summary>
    public DateType()
        : base(DbType.Date)
    {
    }

    /// <summary>
    /// 数据类型名称
    /// </summary>
    public override string Name
    {
        get { return "Date"; }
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
        get { return BaseTypeUtil.TypeDate; }
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateOnly MinValue = new DateOnly(DateOnly.MinValue.Year, DateOnly.MinValue.Month, DateOnly.MinValue.Day);

    /// <summary>
    /// 
    /// </summary>
    public static readonly DateOnly MaxValue = new DateOnly(DateOnly.MaxValue.Year, DateOnly.MaxValue.Month, DateOnly.MaxValue.Day);

}