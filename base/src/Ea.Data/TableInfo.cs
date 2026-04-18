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
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data;

/// <summary>
/// 表信息
/// </summary>
public sealed class TableInfo
{
    /// <summary>
    /// 
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 记录行数
    /// </summary>
    public long RowCount
    {
        get;
        set;
    }

    /// <summary>
    /// 总空间大小
    /// </summary>
    public long TotalSpace
    {
        get;
        set;
    }

    /// <summary>
    /// 已使用空间大小
    /// </summary>
    public long UsedSpace
    {
        get;
        set;
    }

    /// <summary>
    /// 未使用空间大小
    /// </summary>
    public long UnusedSpace
    {
        get;
        set;
    }
}
