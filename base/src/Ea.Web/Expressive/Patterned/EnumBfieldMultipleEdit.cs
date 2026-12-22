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

using System.Collections.Generic;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned;

/// <summary>
/// 枚举字段的多选值编辑控件（用于“包含”关系的右表达式）
/// </summary>
sealed class EnumBfieldMultipleEdit: AbstractCheckBoxList<int>
{
    /// <summary>
    /// 
    /// </summary>
    public EnumBfield Bfield
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);

        List<ControlDataItem<int>> dataItems = new List<ControlDataItem<int>>();
        foreach (object value in EnumUtil.GetValuesOrSingleValues(Bfield.EnumType))
        {
            dataItems.Add(new ControlDataItem<int>(GetString(value), (int)value));
        }
        current.SetMulti(dataItems);
    }
}
