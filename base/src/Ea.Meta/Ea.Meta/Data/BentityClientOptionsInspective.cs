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
