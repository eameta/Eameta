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
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting;

/// <summary>
/// 异步动作
/// </summary>
public abstract class AsyncAction : Action
{
    /// <summary>
    /// 
    /// </summary>
    public override sealed bool IsAsync => true;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    protected override sealed void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        throw new NotSupportedException(Resources.Ex_Ea_Acting_AsyncAction_CannotExecuteSync);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    /// <returns></returns>
    protected override Task ExecuteAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {
        throw new NotImplementedException(Resources.Ex_Ea_Acting_AsyncAction_MustOverrideExecuteAsyncImpl);
    }
}
