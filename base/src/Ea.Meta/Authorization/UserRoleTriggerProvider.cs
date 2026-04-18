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
using System.Reflection;
using System.Text;
using Ea.Data;
using Ea.Data.Triggering;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class UserRoleTriggerProvider : AbstractDataTriggerProvider
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable<IDataTrigger> GetAll(IRunningContext runningContext)
        {
            List<IDataTrigger> triggers = new List<IDataTrigger>();

            UserRoleBentitySpec bentitySpec;
            if (!BentitySpec.TryGetValid<UserRoleBentitySpec>(runningContext, out bentitySpec))
            {
                return triggers;
            }

            try
            {
                foreach (UserRoleTransference transference in bentitySpec.Transferences)
                {
                    triggers.Add(new UserRoleUserAddTrigger(bentitySpec, transference));
                    triggers.Add(new UserRoleUserModifyTrigger(bentitySpec, transference));
                    triggers.Add(new UserRoleUserDeleteTrigger(bentitySpec, transference));
                }
            }
            catch(Exception ex)
            {
                Logger.Error("Fail to create trigger.", ex);
            }

            return triggers;
        }
    }
}
