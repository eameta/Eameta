using System;
using System.Collections.Generic;
using System.Text;
using Ea.Diagnostics;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class InnercomputingInspective : IInspective
    {
        /// <summary>
        /// 获取诊断信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            foreach(BentityInnercomputingBundle bundle in runningContext.Service<IInnercomputingService>().GetAll())
            {
                if (bundle.Intercomputings.Count == 0)
                {
                    continue;
                }

                builder.AppendLine(bundle.Bentity.GetDesigningDisplayName(runningContext));
                foreach(IInnercomputing intercomputing in bundle.Intercomputings)
                {
                    builder.Append("    ").Append(intercomputing.GetType().Name).Append(": ");
                    builder.Append(" 影响->");
                    builder.Append(CUtil.Join(intercomputing.AffectedFields, ",", field => field.Name));
                    builder.Append(" 依赖->");
                    if (!intercomputing.DependentFields.JoinSequence.IsEmpty)
                    {
                        builder.Append("[").Append(intercomputing.DependentFields.JoinSequence.ToString()).Append("]");
                    }
                    builder.Append(CUtil.Join(intercomputing.DependentFields.Bits.GetFieldNames(), ","));
                    builder.AppendLine();
                }
            }
            return builder.ToString();
        }
    }
}
