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
/// 锁定选项
/// </summary>
public sealed class LockOptions
{
    /// <summary>
    /// 
    /// </summary>
    public LockOptions()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    /// <param name="conflictSolution"></param>
    public LockOptions(LockType type, LockConflictSolution conflictSolution)
    {
        Type = type;
        ConflictSolution = conflictSolution;
    }

    /// <summary>
    /// 锁类型
    /// </summary>
    public LockType Type
    {
        get;
    }

    /// <summary>
    /// 冲突解决方案
    /// </summary>
    public LockConflictSolution ConflictSolution
    {
        get;
    }

    /// <summary>
    /// 
    /// </summary>
    public static readonly LockOptions None = new LockOptions(LockType.None, LockConflictSolution.None);
}
