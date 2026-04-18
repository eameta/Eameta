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
using Ea.Json;
using Ea.Diagnostics;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentityClientOptionsInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            foreach(Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                builder.AppendLine("/**")
                    .AppendLine(bentity.GetDesigningDisplayName(runningContext))
                    .AppendLine("**/");
                JsonDictionary json = bentity.CreateClientOptions(runningContext.Kernel);
                builder.AppendLine(json.ToString()).AppendLine();
            }
            return builder.ToString();
        }
    }
}
