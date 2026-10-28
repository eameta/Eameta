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

using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BfieldChildAggregationInnercomputingProvider : AbstractInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach (Bfield bfield in bentity.Fields)
                {
                    AbstractNativeBfield nativeBfield = bfield as AbstractNativeBfield;
                    if (nativeBfield == null || nativeBfield.ChildAggregation == null || nativeBfield.ChildAggregation.IsEmpty)
                    {
                        continue;
                    }

                    JoinFieldBits joinFieldBits = nativeBfield.ChildAggregation.GetDependentFields(runningContext);
                    foreach (JoinEntityFieldBits joinEntityFieldBits in joinFieldBits)
                    {
                        intercomputings.Add(new BfieldChildAggregationInnercomputing(nativeBfield.ChildAggregation, joinEntityFieldBits));
                    }
                }
            }
        }
    }
}
