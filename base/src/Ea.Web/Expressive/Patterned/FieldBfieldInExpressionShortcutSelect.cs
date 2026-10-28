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
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Ea.Web.Expressive.Patterned;

/// <summary>
/// 
/// </summary>
internal sealed class FieldBfieldInExpressionShortcutSelect: AbstractNativeBfieldExpressionShortcutSelect<AbstractFieldBfield>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parameter"></param>
    /// <returns></returns>
    protected override bool IsMatch(IParameter parameter)
    {
        if (parameter.Type == typeof(object))
        {
            return true;
        }

        if (!parameter.Type.IsArray)
        {
            return false;
        }

        Type itemType = Bfield.EntityField.DataType.NetType;
        var itemConverter = TypeDescriptor.GetConverter(itemType);
        Type parameterItemType = parameter.Type.GetElementType();
        return itemType == parameterItemType || itemConverter.CanConvertTo(parameterItemType) || itemConverter.CanConvertFrom(parameterItemType);
    }
}
