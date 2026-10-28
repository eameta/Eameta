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

namespace Ea.AI;

/// <summary>
/// 
/// </summary>
public sealed class AiAccount
{
    /// <summary>
    /// 
    /// </summary>
    public Comb Id
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb GroupId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Name
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Url
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string ApiKey
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Model
    {
        get;
        set;
    }

    /// <summary>
    /// 停用
    /// </summary>
    public bool Disabled
    {
        get;
        set;
    }
}
