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

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPrimaryCredential: AbstractCredential, IPrimaryCredential
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        AuthenticatingResult IPrimaryCredential.Authenticate(IRunningContext runningContext)
        {
            return Authenticate(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract AuthenticatingResult Authenticate(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        protected override AuthenticatingResult Authenticate(IRunningContext runningContext, Comb loginableId)
        {
            AuthenticatingResult result = Authenticate(runningContext);
            return result.LoginableId == loginableId ? AuthenticatingResult.CreateSuccess(loginableId, result.LoginName, DataKey.Empty, result.ClientKey) : AuthenticatingResult.CreateFailure("Identity id not equals!");
        }
    }
}
