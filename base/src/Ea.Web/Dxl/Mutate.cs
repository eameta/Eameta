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

using Ea.Dxl;
using Ea.Json;
using Ea.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// Api数据变更接口
    /// </summary>
    [Api(Ea.Net.WebRequestMethod.POST, typeof(Emls), typeof(ApiEmrReturn))]
    [GuidAttribute("280b7603-95e4-44cb-86fb-d1d465eecd6e")] //03760b28e495cb4486fbd1d465eecd6e
    public sealed class Mutate : AbstractApiHandler<ApiEmrReturn, Emrs>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Emrs Process()
        {
            Emls emls = DeserializeInput<Emls>();
            Stopwatch stopwatch = Stopwatch.StartNew();
            try
            {
                Emrs emrs;
                using (ITransactionalRunningContext trc = RunningContext.BeginTransaction($"执行{RunningContext.GetString(GetType())}。"))
                {
                    emrs = emls.Do(trc);
                    trc.CommitTransaction();
                }
                WriteApiAudit("Mutate", emls.Count, stopwatch, null);
                return emrs;
            }
            catch (Exception ex)
            {
                WriteApiAudit("Mutate", emls.Count, stopwatch, ex);
                throw;
            }
        }

        /// <summary>
        /// 写通用数据接口的审核日志
        /// </summary>
        /// <param name="api"></param>
        /// <param name="count"></param>
        /// <param name="stopwatch"></param>
        /// <param name="error"></param>
        private void WriteApiAudit(string api, int count, Stopwatch stopwatch, Exception error)
        {
            try
            {
                stopwatch.Stop();
                string detail = $"Api={api}; Count={count}; DurationMs={stopwatch.ElapsedMilliseconds}; Error={(error == null ? String.Empty : error.Message)}";
                Log.GetLogger(typeof(Mutate)).Audit(AuditEntry.ForEvent(AuditCategory.ApiCall,
                    api == "Query" ? AuditAction.Query : AuditAction.ApiCall,
                    error == null ? AuditResult.Success : AuditResult.Failure, AuditClient.Api, api,
                    stopwatch.ElapsedMilliseconds, detail, "Api", api));
            }
            catch
            {
                // 审核日志写入失败不影响接口调用
            }
        }
    }
}
