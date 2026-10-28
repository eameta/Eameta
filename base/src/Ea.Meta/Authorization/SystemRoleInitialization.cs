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
using Ea.Data.Command;

namespace Ea.Authorization
{
    /// <summary>
    /// 系统角色初始化
    /// </summary>
    sealed class SystemRoleInitialization: IFunctionInitialization
    {
        /// <summary>
        /// 是否需要执行
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsAvailiable(IRunningContext runningContext)
        {
            SystemRoleBentitySpec spec = runningContext.Service<IBentitySpecService>().GetValid<SystemRoleBentitySpec>();
            if (!spec.IsValid())
            {
                return false;
            }

            int currentCount = runningContext.Actuator<IDao>().Count(spec.EntityName);
            if (currentCount == 0)
            {
                return true;
            }

            int systemRolesCount = EnumUtil.GetSingles<SystemRoles>().Count;
            if (currentCount < systemRolesCount)
            {
                return true;
            }

            int userTypesCount = runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(UserEntityTag.NAME).Count;
            if (currentCount < (systemRolesCount + userTypesCount))
            {
                return true;
            }

            // 这种对比效率较低，所以先执行前面的简单比对
            return Diff(runningContext, spec).Count > 0;
        }

        /// <summary>
        /// 执行初始化动作
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            SystemRoleBentitySpec spec = runningContext.Service<IBentitySpecService>().GetValid<SystemRoleBentitySpec>();
            List<Edata> changes = Diff(runningContext, spec);
            if (changes.Count > 0)
            {
                using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"执行{runningContext.GetString(GetType())}。"))
                {
                    foreach(Edata change in changes)
                    {
                        EdataCommand.Execute(runningContext, change);
                    }
                    trc.CommitTransaction();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        private static List<Edata> Diff(IRunningContext runningContext, SystemRoleBentitySpec spec)
        {
            SystemRoles missedSystemRoles = SystemRoles.All;
            HashSet<int> missedMembers = new HashSet<int>();
            foreach (string memberEntityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(UserEntityTag.NAME))
            {
                missedMembers.Add(runningContext.Service<IEntityService>().Get(memberEntityName).Sn);
            }

            List<Edata> changed = new List<Edata>();

            foreach (Edata data in runningContext.Actuator<IDao>().CreateCriteria(spec.EntityName).List())
            {
                int entitySn = data.GetInt32(spec.EntitySnBfield.EntityFieldName);
                if (entitySn > 0)
                {
                    Bentity bentity;
                    if (runningContext.Service<IBentityService>().TryGet(entitySn, out bentity))
                    {
                        // 修改已有表角色
                        missedMembers.Remove(entitySn);
                        data[spec.NameBfield.EntityFieldName] = bentity.DisplayName.Get(runningContext);
                        data[spec.EnumBfield.EntityFieldName] = SystemRoles.None;
                        data[spec.AuthorizableBfield.EntityFieldName] = true;
                        if (data.IsUpdated())
                        {
                            changed.Add(data);
                        }
                    }
                    else
                    {
                        // 暂不实现删除，因为分布式情况下部分更新，可能导致不正确的删除
                    }
                }
                else
                {
                    SystemRoles currentSystemRoles = data.GetEnum<SystemRoles>(spec.EnumBfield.EntityFieldName);
                    if (currentSystemRoles > 0)
                    {
                        // 修改已有系统角色
                        missedSystemRoles ^= currentSystemRoles;
                        data[spec.NameBfield.EntityFieldName] = runningContext.Kernel.Resource.GetString(currentSystemRoles);
                        data[spec.AuthorizableBfield.EntityFieldName] = (currentSystemRoles == SystemRoles.Guests || currentSystemRoles == SystemRoles.Everyone);
                        if (data.IsUpdated())
                        {
                            changed.Add(data);
                        }
                    }
                    else
                    {
                        // 暂不实现删除，因为分布式情况下部分更新，可能导致不正确的删除
                    }
                }
            }

            // 新增缺失的枚举型系统角色
            if (missedSystemRoles > 0)
            {
                foreach (SystemRoles systemRole in EnumUtil.Split(missedSystemRoles))
                {
                    Edata data = new Edata(spec.Bentity.Entity);
                    data.SetId(Comb.NewComb());
                    data[spec.EnumBfield.EntityFieldName] = systemRole;
                    data[spec.NameBfield.EntityFieldName] = runningContext.Kernel.Resource.GetString(systemRole);
                    data[spec.AuthorizableBfield.EntityFieldName] = (systemRole == SystemRoles.Guests || systemRole == SystemRoles.Everyone);
                    changed.Add(data);
                }
            }

            // 新增缺失的表类型系统角色
            if (missedMembers.Count > 0)
            {
                foreach (int missedMemberSn in missedMembers)
                {
                    Edata data = new Edata(spec.Bentity.Entity);
                    data.SetId(Comb.NewComb());
                    data[spec.EntitySnBfieldName] = missedMemberSn;
                    data[spec.NameBfield.EntityFieldName] = runningContext.Service<IBentityService>().Get(missedMemberSn).DisplayName.Get(runningContext);
                    data[spec.AuthorizableBfield.EntityFieldName] = true;
                    changed.Add(data);
                }
            }

            return changed;
        }
    }
}
