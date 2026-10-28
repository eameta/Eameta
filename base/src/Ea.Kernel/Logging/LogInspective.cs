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

using Ea.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LogInspective : IInspective
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            Exception exception = Log.GetError();
            if (exception != null)
            {
                builder.AppendLine("-------------------------------")
                    .AppendLine("    Exception")
                    .AppendLine("-------------------------------")
                    .AppendLine(EaException.MessageAndStack(exception))
                    .AppendLine().AppendLine();
            }

            builder.AppendLine("-------------------------------")
                .AppendLine("    LogFactory")
                .AppendLine("-------------------------------")
                .AppendLine(Log.Factory.GetType().FullName)
                .AppendLine().AppendLine();

            builder.Append(Log.Factory.Inspect()).AppendLine();

            return builder.ToString();
        }
    }
}
