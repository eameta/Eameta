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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Ea.Authorization;
using Ea.Scheduling;

namespace Ea.Confluences.Digestive
{
    /// <summary>
    /// 摘要片段滚动重算任务：定时扫描脏片段并重算。
    /// 间隔的含义是"脏数据最多 30 秒后进摘要"。
    /// </summary>
    [PollingJobDescription(Seconds = 30)]
    [GuidAttribute("d5e8f1b6-6a03-4d72-8e1c-2f3a4b5c6d7e")]
    internal sealed class DigestRollJobExecutor : IPollingJobExecutor
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task Execute()
        {
            // 接口不提供运行上下文，executor 必须自己创建
            using (IRunningContext runningContext = Kernel.CreateRunningContext(nameof(DigestRollJobExecutor)))
            {
                // 服务未启动（例如元数据设计态重启中）时跳过本轮
                IDigestInfoService digestInfoService = runningContext.TryService<IDigestInfoService>();
                if (digestInfoService == null || !digestInfoService.IsAvailable)
                {
                    return Task.CompletedTask;
                }

                List<DigestInfo> digestInfos = new List<DigestInfo>(digestInfoService.GetAll());
                foreach (DigestInfo digestInfo in digestInfos)
                {
                    try
                    {
                        digestInfo.Sections.Check(runningContext);
                        digestInfo.Roll(runningContext);
                    }
                    catch (Exception ex)
                    {
                        // 单表失败不影响其它表
                        Logger.Error("摘要表 " + digestInfo.EntityName + " 滚动重算失败。", ex);
                    }
                }
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Task OnEnd()
        {
            // 轮询任务运行在无登录态的后台线程，必须清理身份
            Principal.Clear();
            return Task.CompletedTask;
        }
    }
}
