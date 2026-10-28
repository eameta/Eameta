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
using Ea.Json;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCredential : ICredential
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        AuthenticatingResult ICredential.Authenticate(IRunningContext runningContext, Comb identityId)
        {
            return Authenticate(runningContext, identityId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identityId"></param>
        /// <returns></returns>
        protected abstract AuthenticatingResult Authenticate(IRunningContext runningContext, Comb identityId);
    }
}