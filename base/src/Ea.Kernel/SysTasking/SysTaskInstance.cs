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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.SysTasking;

/// <summary>
/// 任务实例，异步执行的工作单元，包括初始数据和动作集
/// </summary>
public sealed class SysTaskInstance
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
    public string Comment
    {
        get;
        set;
    }

    /// <summary>
    /// 预定义行为
    /// </summary>
    public Comb BehaviorId
    {
        get;
        set;
    }

    /// <summary>
    /// 载荷
    /// </summary>
    public PlainDictionary Payload
    {
        get;
        set;
    }

    /// <summary>
    /// 用户
    /// </summary>
    public DataKey UserKey
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public SysTaskStatus Status
    {
        get;
        set;
    }

    /// <summary>
    /// 已重试次数
    /// </summary>
    public int RetryCount
    {
        get;
        set;
    }

    /// <summary>
    /// 最大重试次数
    /// </summary>
    public int MaxRetryCount
    {
        get;
        set;
    }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTimeOffset CreatedTime
    {
        get;
        set;
    }

    /// <summary>
    /// 下次可执行时间
    /// </summary>
    public DateTimeOffset NextRunTime
    {
        get;
        set;
    }

    /// <summary>
    /// 锁定时间（抢占时设置）
    /// </summary>
    public DateTimeOffset LockTime
    {
        get;
        set;
    }

    /// <summary>
    /// 最后心跳时间（长任务续约用）
    /// </summary>
    public DateTimeOffset HeartbeatTime
    {
        get;
        set;
    }

    /// <summary>
    /// 完成时间
    /// </summary>
    public DateTimeOffset FinishTime
    {
        get;
        set;
    }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg
    {
        get;
        set;
    }
}
