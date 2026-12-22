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
using Ea.Data;
using Ea.Data.Command;
using Ea.Expressive;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承状态表初始化：保证固定单行存在
    /// </summary>
    public static class RoleInheritStateInitialization
    {
        /// <summary>
        /// 固定状态键
        /// </summary>
        public const string STATE_KEY = "RoleInherit";

        /// <summary>
        /// 使用已创建的表规格/表实体初始化单行（新应用创建流程使用）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="specification"></param>
        /// <param name="bentity"></param>
        public static void Ensure(IRunningContext runningContext, RoleInheritStateBentitySpec specification, Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(specification), specification);
            ArgumentValidation.CheckNull(nameof(bentity), bentity);

            EnsureImpl(runningContext, specification, bentity);
        }

        /// <summary>
        /// 表规格已存在于运行时服务时初始化单行；表不存在返回 false（存量应用走显式升级）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static bool Ensure(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (!BentitySpec.TryGetValid<RoleInheritStateBentitySpec>(runningContext, out RoleInheritStateBentitySpec specification))
            {
                return false;
            }

            EnsureImpl(runningContext, specification, specification.Bentity);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="specification"></param>
        /// <param name="bentity"></param>
        private static void EnsureImpl(IRunningContext runningContext, RoleInheritStateBentitySpec specification, Bentity bentity)
        {
            IDao dao = runningContext.Actuator<IDao>();
            Edata existed = dao.CreateCriteria(specification.EntityName)
                .Add(VariableExpression.Eq(specification.KeyBfield.EntityFieldName, STATE_KEY))
                .UniqueResult();
            if (existed != null)
            {
                return;
            }

            Edata data = bentity.CreateNew(runningContext);
            data[specification.KeyBfield.EntityFieldName] = STATE_KEY;
            data[specification.VersionBfield.EntityFieldName] = 0L;
            data[specification.LockOwnerBfield.EntityFieldName] = string.Empty;
            data[specification.LockTimeBfield.EntityFieldName] = DateTimeOffset.MinValue;
            data[specification.UpdatedTimeBfield.EntityFieldName] = DateTimeOffset.UtcNow;
            EdataAddCommand.Execute(runningContext, data);
        }
    }
}
