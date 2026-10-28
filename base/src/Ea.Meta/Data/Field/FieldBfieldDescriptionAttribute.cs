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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Field;

/// <summary>
/// 单实体字段描述特征基类
/// </summary>
public class FieldBfieldDescriptionAttribute : BfieldDescriptionAttribute
{
    /// <summary>
    /// 公式
    /// </summary>
    public string Formula
    {
        get;
        set;
    }

    /// <summary>
    /// 初始值表达式
    /// </summary>
    public string InitialValue
    {
        get;
        set;
    }

    /// <summary>
    /// 常用初始值
    /// </summary>
    public FieldUsualValue InitialUsualValue
    {
        get;
        set;
    } = FieldUsualValue.None;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public Expression GetInitialValue(Kernel kernel)
    {
        if (InitialUsualValue != FieldUsualValue.None)
        {
            return GetInitialValue(kernel, InitialUsualValue);
        }

        if (!string.IsNullOrEmpty(InitialValue))
        {
            return ExpressionParser.Parse(kernel, InitialValue);
        }

        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    protected virtual Expression GetInitialValue(Kernel kernel, FieldUsualValue value)
    {
        return null;
    }
}
