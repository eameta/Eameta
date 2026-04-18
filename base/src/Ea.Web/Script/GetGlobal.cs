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

using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Ea.Web.Responsive;

namespace Ea.Web.Script
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("a3d77403-c2c6-4201-9dc6-c70230717103")] //0374d7a3c6c201429dc6c70230717103
    internal sealed class GetGlobal : AbstractAsyncHttpHandler
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <returns></returns>
        internal static string GetUrl(IRunningContext runningContext, HttpRequest httpRequest)
        {
            GlobalScript globalScript = runningContext.Service<IScriptService>().GlobalScript;
            return new UrlBuilder(Responder.Get<GetGlobal>(runningContext))
                .Add(globalScript.Hash, null)
                .ToAbsoluteUrl(runningContext, httpRequest);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            GlobalScript globalScript;

            Logger.Start("Get global script");
            try
            {
                globalScript = Service<IScriptService>().GlobalScript;
            }
            finally
            {
                Logger.Stop();
            }

            Logger.Start("Calc global script hash");
            try
            {
                string hash = globalScript.Hash;
                if (EnableETag(hash))
                {
                    return;
                }
            }
            finally
            {
                Logger.Stop();
            }

            Logger.Start("Write to response");
            try
            {
                await ReturnJavascript(globalScript.GetContent(RunningContext, Request));
            }
            finally
            {
                Logger.Stop();
            }
        }
    }
}