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
using System.Text;
using Ea.Data;
using Ea.Expressive;

namespace Ea.Logging
{
    /// <summary>
    /// 日志通用查询接口
    /// </summary>
    public interface ICommonLogInquiry
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        SimpleTable List(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, PagingInfo pagingInfo);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="backupName"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        SimpleTableRow Get(IRunningContext runningContext, string backupName, Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="nextId"></param>
        /// <returns></returns>
        bool TryGetNext(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb nextId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="filtercondition"></param>
        /// <param name="runningNumber"></param>
        /// <param name="previousId"></param>
        /// <returns></returns>
        bool TryGetPrevious(IRunningContext runningContext, AbstractLogFiltercondition filtercondition, long runningNumber, out Comb previousId);
    }
}
