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
using System.Linq;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户角色膨胀表计算：基础复制 UserRole 行，再按直接角色的膨胀关系补充角色并补角色继承闭包。
    /// </summary>
    public sealed class UserRoleExpansionCalculator
    {
        /// <summary>
        /// 计算单个用户的全部膨胀表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        public void Calculate(IRunningContext runningContext, DataKey userKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            if (!userRoleSpec.Expansions.Any())
            {
                return;
            }

            RoleInheritBentitySpec roleInheritSpec = runningContext.Service<IBentitySpecService>().GetValid<RoleInheritBentitySpec>();
            IDao dao = runningContext.Actuator<IDao>();
            foreach (UserRoleExpansion expansion in userRoleSpec.Expansions)
            {
                CalculateExpansion(runningContext, userRoleSpec, roleInheritSpec, dao, expansion, userKey);
            }
        }

        /// <summary>
        /// 计算全部用户的全部膨胀表
        /// </summary>
        /// <param name="runningContext"></param>
        public void Calculate(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            if (!userRoleSpec.Expansions.Any())
            {
                return;
            }

            RoleInheritBentitySpec roleInheritSpec = runningContext.Service<IBentitySpecService>().GetValid<RoleInheritBentitySpec>();
            IDao dao = runningContext.Actuator<IDao>();
            foreach (UserRoleExpansion expansion in userRoleSpec.Expansions)
            {
                CalculateExpansion(runningContext, userRoleSpec, roleInheritSpec, dao, expansion, DataKey.Empty);
            }
        }

        /// <summary>
        /// 释放单个用户在全部膨胀表中的数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        public void ReleaseByUser(IRunningContext runningContext, DataKey userKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (userKey.IsEmpty)
            {
                return;
            }

            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            IDao dao = runningContext.Actuator<IDao>();
            foreach (UserRoleExpansion expansion in userRoleSpec.Expansions)
            {
                ICriteria criteria = dao.CreateCriteria(expansion.EntityName);
                criteria.Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey));
                dao.Delete(criteria);
            }
        }

        /// <summary>
        /// 释放多个用户在全部膨胀表中的数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKeys"></param>
        public void ReleaseByUsers(IRunningContext runningContext, IEnumerable<DataKey> userKeys)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (userKeys == null)
            {
                return;
            }

            foreach (DataKey userKey in userKeys.Where(item => !item.IsEmpty).Distinct())
            {
                ReleaseByUser(runningContext, userKey);
            }
        }

        /// <summary>
        /// 清空全部膨胀表
        /// </summary>
        /// <param name="runningContext"></param>
        public void ReleaseAll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            IDao dao = runningContext.Actuator<IDao>();
            foreach (UserRoleExpansion expansion in userRoleSpec.Expansions)
            {
                dao.ClearUp(expansion.EntityName);
            }
        }

        /// <summary>
        /// 计算单张膨胀表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="roleInheritSpec"></param>
        /// <param name="dao"></param>
        /// <param name="expansion"></param>
        /// <param name="userKey"></param>
        private static void CalculateExpansion(IRunningContext runningContext, UserRoleBentitySpec userRoleSpec, RoleInheritBentitySpec roleInheritSpec, IDao dao, UserRoleExpansion expansion, DataKey userKey)
        {
            Entity targetEntity = runningContext.Service<IEntityService>().Configurator.Get(expansion.EntityName);
            if (targetEntity == null)
            {
                return;
            }

            string userLocalIdName = userRoleSpec.UserBfield.EntityBicite.LocalIdFieldName;
            string userTargetName = userRoleSpec.UserBfield.EntityBicite.LocalTargetFieldName;
            string roleLocalIdName = userRoleSpec.RoleBfield.EntityBicite.LocalIdFieldName;
            string roleTargetName = userRoleSpec.RoleBfield.EntityBicite.LocalTargetFieldName;
            string[] targetFields = new string[] { userLocalIdName, userTargetName, roleLocalIdName, roleTargetName };

            // 清除目标范围内旧数据
            ICriteria deleteCriteria = dao.CreateCriteria(expansion.EntityName);
            if (!userKey.IsEmpty)
            {
                deleteCriteria.Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey));
            }
            dao.Delete(deleteCriteria);

            Dictionary<string, Edata> rows = new Dictionary<string, Edata>();
            AddBaseRows(dao, userRoleSpec, targetEntity, targetFields, userKey, rows);
            AddExpandedRows(runningContext, dao, userRoleSpec, roleInheritSpec, expansion, targetEntity, targetFields, userKey, rows);
            if (rows.Count == 0)
            {
                return;
            }

            EdataTable table = new EdataTable(targetEntity, rows.Count);
            foreach (Edata row in rows.Values)
            {
                table.Add(row);
            }
            dao.Insert(table);
        }

        /// <summary>
        /// 基础复制：UserRole 当前范围内的全部行
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="targetEntity"></param>
        /// <param name="targetFields"></param>
        /// <param name="userKey"></param>
        /// <param name="rows"></param>
        private static void AddBaseRows(IDao dao, UserRoleBentitySpec userRoleSpec, Entity targetEntity, string[] targetFields, DataKey userKey, Dictionary<string, Edata> rows)
        {
            ICriteria criteria = dao.CreateCriteria(userRoleSpec.EntityName)
                .AddSelect(new VariableExpression(targetFields[0]))
                .AddSelect(new VariableExpression(targetFields[1]))
                .AddSelect(new VariableExpression(targetFields[2]))
                .AddSelect(new VariableExpression(targetFields[3]));
            if (!userKey.IsEmpty)
            {
                criteria.Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey));
            }

            foreach (Edata data in criteria.List())
            {
                DataKey roleKey = data.GetDataKey(userRoleSpec.RoleBfield.EntityBicite);
                DataKey userDataKey = data.GetDataKey(userRoleSpec.UserBfield.EntityBicite);
                AddRow(rows, targetEntity, targetFields, userDataKey, roleKey);
            }
        }

        /// <summary>
        /// 直接角色膨胀并补角色继承闭包
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="roleInheritSpec"></param>
        /// <param name="expansion"></param>
        /// <param name="targetEntity"></param>
        /// <param name="targetFields"></param>
        /// <param name="userKey"></param>
        /// <param name="rows"></param>
        private static void AddExpandedRows(IRunningContext runningContext, IDao dao, UserRoleBentitySpec userRoleSpec, RoleInheritBentitySpec roleInheritSpec, UserRoleExpansion expansion, Entity targetEntity, string[] targetFields, DataKey userKey, Dictionary<string, Edata> rows)
        {
            ICriteria criteria = dao.CreateCriteria(userRoleSpec.EntityName)
                .Add(userRoleSpec.IsDirectBfield.EntityField.BuildEq(true));
            if (!userKey.IsEmpty)
            {
                criteria.Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey));
            }

            foreach (Edata source in criteria.List())
            {
                DataKey userDataKey = source.GetDataKey(userRoleSpec.UserBfield.EntityBicite);
                List<Edata> expandedRoles = FollowSequence(runningContext, expansion.RoleJoinSequence, source);
                foreach (Edata expandedRole in expandedRoles)
                {
                    DataKey expandedRoleKey = expandedRole.DataKey;
                    if (expandedRoleKey.IsEmpty)
                    {
                        continue;
                    }

                    AddRow(rows, targetEntity, targetFields, userDataKey, expandedRoleKey);
                    AddInheritedRows(dao, roleInheritSpec, targetEntity, targetFields, userDataKey, expandedRoleKey, rows);
                }
            }
        }

        /// <summary>
        /// 逐段执行关系序列。JoinSequence.Inquiry 的多段反向实现会在某些“从关系表出发”的序列上按错误起点解析关系前缀，
        /// 这里改为逐段查询，每段只使用单个 JoinSegment 的 Inquiry。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sequence"></param>
        /// <param name="start"></param>
        /// <returns></returns>
        private static List<Edata> FollowSequence(IRunningContext runningContext, JoinSequence sequence, Edata start)
        {
            List<Edata> current = new List<Edata> { start };
            for (int i = 0; i < sequence.Count; i++)
            {
                JoinSequence step = sequence.Subsequence(i, 1);
                List<Edata> next = new List<Edata>();
                foreach (Edata data in current)
                {
                    next.AddRange(step.Inquiry(runningContext, data, null));
                }
                current = next;
                if (current.Count == 0)
                {
                    break;
                }
            }
            return current;
        }

        /// <summary>
        /// 按 RoleInherit 闭包补全膨胀角色的继承角色
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="roleInheritSpec"></param>
        /// <param name="targetEntity"></param>
        /// <param name="targetFields"></param>
        /// <param name="userDataKey"></param>
        /// <param name="roleKey"></param>
        /// <param name="rows"></param>
        private static void AddInheritedRows(IDao dao, RoleInheritBentitySpec roleInheritSpec, Entity targetEntity, string[] targetFields, DataKey userDataKey, DataKey roleKey, Dictionary<string, Edata> rows)
        {
            ICriteria criteria = dao.CreateCriteria(roleInheritSpec.EntityName)
                .AddSelect(new VariableExpression(roleInheritSpec.ToBfield.EntityBicite.LocalIdFieldName))
                .AddSelect(new VariableExpression(roleInheritSpec.ToBfield.EntityBicite.LocalTargetFieldName))
                .Add(roleInheritSpec.FromBfield.EntityBicite.BuildEq(roleKey));
            foreach (Edata inherited in criteria.List())
            {
                DataKey inheritedRoleKey = inherited.GetDataKey(roleInheritSpec.ToBfield.EntityBicite);
                AddRow(rows, targetEntity, targetFields, userDataKey, inheritedRoleKey);
            }
        }

        /// <summary>
        /// 添加一行膨胀结果，按用户+角色去重
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="targetEntity"></param>
        /// <param name="targetFields"></param>
        /// <param name="userKey"></param>
        /// <param name="roleKey"></param>
        private static void AddRow(Dictionary<string, Edata> rows, Entity targetEntity, string[] targetFields, DataKey userKey, DataKey roleKey)
        {
            if (userKey.IsEmpty || roleKey.IsEmpty)
            {
                return;
            }

            string key = String.Format("{0}:{1}|{2}:{3}", userKey.EntitySn, userKey.Id, roleKey.EntitySn, roleKey.Id);
            if (rows.ContainsKey(key))
            {
                return;
            }

            Edata row = new Edata(targetEntity);
            row[targetFields[0]] = userKey.Id;
            row[targetFields[1]] = userKey.EntitySn;
            row[targetFields[2]] = roleKey.Id;
            row[targetFields[3]] = roleKey.EntitySn;
            rows.Add(key, row);
        }
    }
}
