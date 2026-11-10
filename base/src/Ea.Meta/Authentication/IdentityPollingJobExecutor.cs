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

using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Data;
using Ea.Scheduling;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话轮询任务，用于超时注销、定期保存状态等
    /// </summary>
    [PollingJobDescription(Seconds = 30)]
    [GuidAttribute("f6257c03-6268-4ab1-9f69-d186e8eaf65d")] //037c25f66862b14a9f69d186e8eaf65d
    sealed class IdentityPollingJobExecutor : IPollingJobExecutor
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task Execute()
        {
            IdentityCache cache;
            DateTime now;
            DateTime activeExpiryTime;
            int saveIntervalSec;
            using(IRunningContext runningContext = Kernel.CreateRunningContext(nameof(IdentityPollingJobExecutor)))
            {
                IdentityService identityService = runningContext.TryService<IIdentityService>() as IdentityService;
                if (identityService == null)
                {
                    // 服务未启动（例如元数据设计态重启中）时跳过本轮
                    return;
                }
                cache = identityService.GetCache();
                AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
                activeExpiryTime = DateTimeUtil.Now().AddMinutes(-ac.SessionInactiveTimeout);
                saveIntervalSec = ac.SessionSaveIntervalSec;
                now = runningContext.StartingTime;
            }

            cache.Process(5000, activeExpiryTime, now, saveIntervalSec);

            await Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task OnEnd()
        {
            Principal.Clear();
            return Task.CompletedTask;
        }
    }
}
