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

using Ea.Authorization;
using Ea.Json;
using Ea.Web.Authorization;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [QueryString(RuntimeUpdateConfirm.PARAM_PROCESS, typeof(int), true)]
    [GuidAttribute("f5a89003-587f-49e3-85ba-b072c86a0244")] //0390a8f57f58e34985bab072c86a0244
    internal sealed class RuntimeUpdatePeep : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            int expectedProcess = QueryString.Get<int>(RuntimeUpdateConfirm.PARAM_PROCESS);
            JsonObject json = new JsonObject();
            try
            {
                RuntimePackageUpdater updater = Program.PeepUpdate();
                if (updater == null)
                {
                    if (expectedProcess == Environment.ProcessId)
                    {
                        // 运行库升级完成
                        json.AddValue("isEnd", true).AddValue("errcode", 0).Add("msgs", new JsonArray());
                    }
                    else
                    {
                        // 升级被打断中止
                        json.AddValue("isEnd", true).AddValue("errcode", 1).Add("msgs", BuildMsgs(new List<(string, bool)>() { ("升级被打断中止", true) }));
                    }
                }
                else
                {
                    json.AddValue("isEnd", updater.IsCompleted)
                        .AddValue("errcode", updater.HasError ? 1 : 0)
                        .Add("msgs", BuildMsgs(updater.GetMessages()));
                }
            }
            catch(Exception ex)
            {
                json.AddValue("isEnd", true)
                    .AddValue("errcode", 1)
                    .Add("msgs", BuildMsgs(new List<(string, bool)>() { (EaException.MessageAndStack(ex), true) }));
            }
            ReturnJson(json);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="msgs"></param>
        /// <returns></returns>
        private static JsonArray BuildMsgs(List<(string, bool)> msgs)
        {
            JsonArray results = new JsonArray();
            foreach(var msg in msgs)
            {
                results.Add(new JsonArray().Add(msg.Item1).Add(msg.Item2));
            }
            return results;
        }
    }
}
