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
