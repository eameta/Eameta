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
using Ea.Data.Interactive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 
    /// </summary>
    sealed class InterInnercomputingProvider : AbstractInnercomputingProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intercomputings"></param>
        protected override void AddAll(IRunningContext runningContext, ICollection<IInnercomputing> intercomputings)
        {
            foreach(BfieldIntercomputation bfieldIntercomputation in runningContext.Service<IBfieldIntercomputationService>().All)
            {
                foreach(JoinEntityFieldBits joinEntityFieldBits in bfieldIntercomputation.DependentFields)
                {
                    intercomputings.Add(new InterInnercomputing(bfieldIntercomputation, joinEntityFieldBits));
                }
            }

            foreach(BentityIntercomputation bentityIntercomputation in runningContext.Service<IBentityIntercomputationService>().Intercomputations)
            {
                foreach (JoinEntityFieldBits joinEntityFieldBits in bentityIntercomputation.DependentFields)
                {
                    intercomputings.Add(new InterInnercomputing(bentityIntercomputation, joinEntityFieldBits));
                }
            }
        }
    }
}
