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
            ConcurrentDictionary<Comb, ClassNullable<Identity>> dictionary;
            DateTime now;
            DateTime activeExpiryTime;
            using(IRunningContext runningContext = Kernel.CreateRunningContext(nameof(IdentityPollingJobExecutor)))
            {
                dictionary = ((IdentityService)runningContext.Service<IIdentityService>()).GetCachePool();
                AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
                activeExpiryTime = DateTimeUtil.Now().AddMinutes(-ac.SessionInactiveTimeout);
                now = runningContext.StartingTime;
            }
            
            foreach(ClassNullable<Identity> item in dictionary.Values)
            {
                Identity identity = item.Value;
                if (identity == null)
                {
                    continue;
                }

                if (identity.ActiveTime < activeExpiryTime || identity.ValidTime < now)
                {
                    // 注销超时会话
                    Delete(identity);
                    continue;
                }

                if (identity.SavingAt < identity.ActiveTime)
                {
                    // 保存最近活动时间
                    Save(identity);
                }
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        private void Delete(Identity identity)
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext($"执行{nameof(IdentityPollingJobExecutor)}.{nameof(Delete)}。"))
            {
                runningContext.Service<IIdentityService>().Delete(runningContext, identity.Id, LogoutReason.SessionTimeout, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="identity"></param>
        private void Save(Identity identity)
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext($"执行{nameof(IdentityPollingJobExecutor)}.{nameof(Save)}。"))
            {
                IdentityService identityService = (IdentityService)runningContext.Service<IIdentityService>();
                IdentityBentitySpec bentitySpec = BentitySpec.Get<IdentityBentitySpec>(runningContext);
                runningContext.Transact($"更新{bentitySpec.Bentity.DisplayName.Get(runningContext)}的{bentitySpec.ActiveAtBfield.DisplayName.Get(runningContext)}：{identity.Id}。", trc => identityService.SaveActiveAt(trc, identity));
            }
        }
    }
}
