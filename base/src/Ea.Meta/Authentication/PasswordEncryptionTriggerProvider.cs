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
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class PasswordEncryptionTriggerProvider : AbstractDataTriggerProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach(PasswordBfield passwordBfield in bentity.GetFields<PasswordBfield>())
                {
                    triggers.Add(new PasswordEncryptionAddingTrigger(passwordBfield));
                    triggers.Add(new PasswordEncryptionModifyingTrigger(passwordBfield));
                }
            }

            return triggers;
        }
    }
}
