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
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Json;
using Ea.Deployment;
using Ea.Api;

namespace Ea.Web.Deployment
{
    /// <summary>
    /// 获取应用包导入进度
    /// </summary>
    [DesignIgnore]
    [QueryString(DeploymentConst.PARAM_IMPORT, typeof(Comb), true)]
    [GuidAttribute("e6d67403-6b13-4159-a0df-cc967c6af9c4")] //0374d6e6136b5941a0dfcc967c6af9c4
    public sealed class GetApplicationPackageImportProgress: AbstractApiHandler<ApiRawStringReturn, string>
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            Comb importId = QueryString.Get<Comb>(DeploymentConst.PARAM_IMPORT);

            ApplicationPackageImportProgress progress;
            try
            {
                progress = ApplicationPackageImporterManager.GetInstance(Kernel).GetProgress(Kernel, importId);
            }
            catch(Exception ex)
            {
                // 查询进度本身失败（例如内核正在重启、进度文件暂时不可读）时，
                // 不能把异常抛给上层：上层的异常处理会返回 200 + 空 Data，
                // 前端拿到空数据后轮询链会中断，表现为“进度停住不动”。
                // 这里按“导入未完成”处理，由前端继续轮询（重试次数由前端限制）。
                Logger.Warn(String.Format("Get import progress \"{0}\" error.", importId), ex);

                JsonArray retryLogs = new JsonArray();
                retryLogs.Add(String.Format("获取导入进度失败，稍后将重试。（{0}）", ex.Message));
                return new JsonObject().AddValue("isCompleted", false)
                                    .Add("logs", retryLogs)
                                    .ToJsonString();
            }

            if (progress == null)
            {
                // 找不到导入进度，视为导入未完成
                // 因为导入是异步执行的，可能获取进度的时候，导入尚未开始
                return new JsonObject().AddValue("isCompleted", false)
                                    .Add("logs", new JsonArray())
                                    .ToJsonString();
            }

            JsonArray logs = new JsonArray();
            string log;
            while(progress.TryDequeueLog(out log))
            {
                logs.Add(log);
            }

            return new JsonObject().AddValue("isCompleted", progress.IsCompleted)
                                .Add("logs", logs)
                                .ToJsonString();
        }
    }
}
