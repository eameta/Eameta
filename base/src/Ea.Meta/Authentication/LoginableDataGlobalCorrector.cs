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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 修正登录账号
    /// </summary>
    [GuidAttribute("c10a7503-cc9b-4f0c-a505-4843736e83c5")] //03750ac19bcc0c4fa5054843736e83c5
    sealed class LoginableDataGlobalCorrector : IDataGlobalCorrector
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        public void Correct(IRunningContext runningContext, string entityName)
        {
            LoginableBentitySpec bentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (bentitySpec.EntityName != entityName)
            {
                return;
            }
            bentitySpec.CreateFirstDesigner(runningContext, "designer", String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, string entityName)
        {
            LoginableBentitySpec bentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (bentitySpec.EntityName != entityName)
            {
                return false;
            }
            return runningContext.Actuator<IDao>().Count(entityName) == 0;
        }
    }
}
