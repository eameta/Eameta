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
using Ea.Data.Listening;
using Ea.Authentication.Configuration;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPasswordEncryptionTrigger : AbstractDataTrigger
    {
        private readonly PasswordBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dataStatus"></param>
        /// <param name="bfield"></param>
        protected AbstractPasswordEncryptionTrigger(Comb id, PasswordBfield bfield, DataStatus dataStatus)
            : base(id, bfield.Parent.EntityName, dataStatus, bfield.EntityFieldBits, DataTriggerStage.Before)
        {
            this.bfield = bfield;
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            string password = data.GetString(bfield.EntityFieldName);

            // 如果是登录密码，则验证登录密码的规则
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (loginableBentitySpec.PasswordBfield == bfield)
            {
                PasswordStrength passwordStrength = AuthenticationConfiguration.GetCurrent(runningContext.Kernel).PasswordStrength;
                if (!passwordStrength.Check(password, out string errorMsg))
                {
                    throw new ValidatingException(errorMsg);
                }
            }

            data[bfield.EntityFieldName] = bfield.EncryptPretreated(runningContext, data, bfield.Pretreat(runningContext, password));
            // 这里必须这样更新数据岛，因为当密码没有修改时，这里用data.Diff()更新数据岛时就不会有密码项，但data中实际存储的密码是明文密码（处理前的），导致执行命令后密码被修改为明文密码
            // 标准处理过程是先清空历史，但这里需要判断密码是否发送过修改来写入密码变更时间，所以采取这种单独更新的方式
            runningContext.NullSafeGetDataIsland()?.Set(data.DataKey, bfield.EntityFieldName, data[bfield.EntityFieldName]);
            if (loginableBentitySpec.PasswordBfield == bfield && data.IsUpdated(bfield.EntityFieldName))
            {
                // 记录密码新增或变更时间
                data[loginableBentitySpec.PasswordTimeBfield.EntityFieldName] = DateTimeUtil.Now();
                runningContext.NullSafeGetDataIsland()?.Set(data.DataKey, loginableBentitySpec.PasswordTimeBfield.EntityFieldName, data[loginableBentitySpec.PasswordTimeBfield.EntityFieldName]);
            }
        }
    }
}
