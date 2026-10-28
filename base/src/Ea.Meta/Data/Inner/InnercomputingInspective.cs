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
