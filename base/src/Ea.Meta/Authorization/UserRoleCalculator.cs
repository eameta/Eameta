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
using Ea.Authentication;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Organization;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户角色关系计算
    /// </summary>
    public sealed class UserRoleCalculator : AbstractOrgCalculator
    {
        #region 计算单个用户

        /// <summary>
        /// 计算单个用户
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        public void Calculate(IRunningContext runningContext, DataKey userKey)
        {
            ArgumentValidation.CheckEmpty(nameof(userKey), userKey);

            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            RoleInheritBentitySpec roleInheritSpec = runningContext.Service<IBentitySpecService>().GetValid<RoleInheritBentitySpec>();

            IDao dao = runningContext.Actuator<IDao>();

            // 删除用户关系
            dao.CreateCriteria(userRoleSpec.EntityName)
                .Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey));

            // 写入直接关系
            foreach (UserRoleTransference transference in userRoleSpec.Transferences)
            {
                InsertDirectJoin(dao, userRoleSpec.Bentity.Entity, userRoleSpec.UserBfield.EntityBicite, userRoleSpec.RoleBfield.EntityBicite,
                    transference.Entity, null, transference.UserItem, transference.RoleJoinSequence, transference.RoleCite, userRoleSpec.IsDirectBfield.EntityField,
                    criteria =>
                    {
                        criteria.Add(transference.UserCite != null ? transference.UserCite.BuildEq(null, null, userKey): transference.UserIdField.BuildEq(userKey.Id));
                    });
            }

            // 计算出传递的传递关系
            // 这里是根据角色传递关系，计算出登录账号对应的所有角色
            SpreadRoles(dao, userRoleSpec, roleInheritSpec, userKey);

            // 依次写入用户表对应的系统角色关系
            Entity entity = runningContext.Service<IEntityService>().Get(userKey.EntitySn);
            if (entity.ContainsTag(RoleEntityTag.NAME))
            {
                // 用户本身就是角色时，直接写入
                InsertSelfJoin(dao, userRoleSpec.UserBfield.EntityBicite, userRoleSpec.RoleBfield.EntityBicite, userRoleSpec.IsDirectBfield.EntityField, entity,
                    criteria =>
                    {
                        // 仅写入当前用户
                        criteria.Add(entity.IdField.BuildEq(userKey.Id));
                    });
            }

            SystemRoleAccessObject srao = runningContext.Service<ISystemRoleService>().SystemRoles;
            // 指定系统角色
            //InsertSystemRoleUsers(dao, userRoleSpec, userKey);
            // 系统角色-全体人员
            InsertSystemRoleUsers(dao, userRoleSpec, srao.GetDataKey(SystemRoles.Everyone), entity, userKey);
            // 系统角色-表类角色
            InsertSystemRoleUsers(dao, userRoleSpec, srao.GetDataKey(entity.Sn), entity, userKey);

            new UserRoleExpansionCalculator().Calculate(runningContext, userKey);

            runningContext.Service<IUserRoleService>().ReleaseCache(userKey);
            runningContext.TranscationEnd(new ReleaseUserRoleCacheCommand(new[] { userKey }));
        }

        #endregion

        #region 计算全部可登录用户

        /// <summary>
        /// 计算全部可登录用户
        /// </summary>
        /// <param name="runningContext"></param>
        public void Calculate(IRunningContext runningContext)
        {
            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            RoleInheritBentitySpec roleInheritSpec = runningContext.Service<IBentitySpecService>().GetValid<RoleInheritBentitySpec>();

            IDao dao = runningContext.Actuator<IDao>();

            // 清空关系表
            dao.ClearUp(userRoleSpec.EntityName);

            // 写入直接关系
            foreach (UserRoleTransference transference in userRoleSpec.Transferences)
            {
                InsertDirectJoin(dao, userRoleSpec.Bentity.Entity, userRoleSpec.UserBfield.EntityBicite, userRoleSpec.RoleBfield.EntityBicite,
                    transference.Entity, null, transference.UserItem, transference.RoleJoinSequence, transference.RoleCite, userRoleSpec.IsDirectBfield.EntityField,
                    criteria =>
                    {
                        // 仅写入可登录的用户
                        // 暂时取消这种优化，后面加上全局开关之后再放开
                        /*
                        LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(dao.RunningContext);
                        JoinSequence joinSequence;
                        if (transference.UserCite != null)
                        {
                            joinSequence = JoinSequence.CreateTwins(transference.UserCite, loginableBentitySpec.UserBfield.EntityBicite);
                        }
                        else
                        {
                            joinSequence = JoinSegment.Negative(loginableBentitySpec.UserBfield.EntityBicite.Items[transference.UserItem.Parent.Name]).ToSequence();
                        }
                        Expression isNull = new IsNullExpression(new VariableName(null, joinSequence.ToString(), loginableBentitySpec.Bentity.Entity.IdFieldName).CreateVariable());
                        criteria.Add(new NotExpression(isNull));
                        */
                    });
            }

            // 计算出传递的传递关系
            // 这里是根据角色传递关系，计算出登录账号对应的所有角色
            SpreadRoles(dao, userRoleSpec, roleInheritSpec, DataKey.Empty);

            // 依次写入每类用户表对应的系统角色关系
            foreach(string entityName in runningContext.Service<IEntityService>().Configurator.TagManager.GetEntityNames(UserEntityTag.NAME))
            {
                Entity entity = runningContext.Service<IEntityService>().Get(entityName);
                if (entity.ContainsTag(RoleEntityTag.NAME))
                {
                    // 用户本身就是角色时，直接写入
                    // 因此：对于数据量很大的用户表，不建议作为角色，这样会导致计算工作量很大
                    InsertSelfJoin(dao, userRoleSpec.UserBfield.EntityBicite, userRoleSpec.RoleBfield.EntityBicite, userRoleSpec.IsDirectBfield.EntityField, entity,
                        criteria =>
                        {
                            // 仅写入可登录的用户
                            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(dao.RunningContext);
                            Expression isNull = new IsNullExpression(new VariableName(null, JoinSegment.Negative(loginableBentitySpec.UserBfield.EntityBicite.Items[entityName]).ToString(), loginableBentitySpec.Bentity.Entity.IdFieldName).CreateVariable());
                            criteria.Add(new NotExpression(isNull));
                        });
                }

                SystemRoleAccessObject srao = runningContext.Service<ISystemRoleService>().SystemRoles;
                // 指定系统角色
                //InsertSystemRoleUsers(dao, userRoleSpec, DataKey.Empty);
                // 系统角色-全体人员
                InsertSystemRoleUsers(dao, userRoleSpec, srao.GetDataKey(SystemRoles.Everyone), entity, DataKey.Empty);
                // 系统角色-表类角色
                InsertSystemRoleUsers(dao, userRoleSpec, srao.GetDataKey(entity.Sn), entity, DataKey.Empty);

                runningContext.Service<IUserRoleService>().ReleaseCache();
                runningContext.TranscationEnd(new ReleaseUserRoleCacheCommand());
            }

            new UserRoleExpansionCalculator().Calculate(runningContext);
        }

        #endregion

        #region 重置指定用户的用户角色关系

        /// <summary>
        /// 重置指定用户的用户角色关系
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
            runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName)
                .Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey))
                .Delete();
            new UserRoleExpansionCalculator().ReleaseByUser(runningContext, userKey);
            runningContext.Service<IUserRoleService>().ReleaseCache(userKey);
            runningContext.TranscationEnd(new ReleaseUserRoleCacheCommand(new[] { userKey }));
        }

        #endregion

        #region 按角色重置用户角色关系

        /// <summary>
        /// 按角色重置用户角色关系
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="role1Key"></param>
        /// <param name="role2Key"></param>
        public void ReleaseBy2Role(IRunningContext runningContext, DataKey role1Key, DataKey role2Key)
        {
            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();

            List<Edata> userKeys = runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName)
                .AddSelect(userRoleSpec.UserBfield.EntityBicite.LocalIdField.ToExpression())
                .AddSelect(userRoleSpec.UserBfield.EntityBicite.LocalTargetField.ToExpression())
                .Add(Expression.Or(
                    userRoleSpec.RoleBfield.EntityBicite.BuildEq(role1Key),
                    userRoleSpec.RoleBfield.EntityBicite.BuildEq(role2Key)))
                .Distinct()
                .List();

            if (userKeys.Count == 0)
            {
                return;
            }

            List<DataKey> affectedUsers = new List<DataKey>();
            foreach(Edata userKeyData in userKeys)
            {
                DataKey userKey = userKeyData.GetDataKey(userRoleSpec.UserBfield.EntityBicite);
                runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName)
                    .Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey))
                    .Delete();
                runningContext.Service<IUserRoleService>().ReleaseCache(userKey);
                affectedUsers.Add(userKey);
            }

            new UserRoleExpansionCalculator().ReleaseByUsers(runningContext, affectedUsers);
            runningContext.TranscationEnd(new ReleaseUserRoleCacheCommand(affectedUsers));
        }

        #endregion

        #region 按角色集合重置用户角色关系

        /// <summary>
        /// 统计拥有指定角色的用户数（用户角色表已展开，直接反查即可）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKeys"></param>
        /// <returns></returns>
        public int CountUsersByRoles(IRunningContext runningContext, IEnumerable<DataKey> roleKeys)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            List<DataKey> keys = NormalizeRoleKeys(roleKeys);
            if (keys.Count == 0)
            {
                return 0;
            }

            List<Edata> userKeys = CreateRoleCriteria(runningContext, userRoleSpec, keys)
                .AddSelect(userRoleSpec.UserBfield.EntityBicite.LocalIdField.ToExpression())
                .AddSelect(userRoleSpec.UserBfield.EntityBicite.LocalTargetField.ToExpression())
                .Distinct()
                .List();
            return userKeys.Count;
        }

        /// <summary>
        /// 按角色集合重置用户角色关系：只删除拥有这些角色的用户，并清其缓存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKeys"></param>
        public void ReleaseByRoles(IRunningContext runningContext, IEnumerable<DataKey> roleKeys)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();
            List<DataKey> keys = NormalizeRoleKeys(roleKeys);
            if (keys.Count == 0)
            {
                return;
            }

            List<Edata> userKeys = CreateRoleCriteria(runningContext, userRoleSpec, keys)
                .AddSelect(userRoleSpec.UserBfield.EntityBicite.LocalIdField.ToExpression())
                .AddSelect(userRoleSpec.UserBfield.EntityBicite.LocalTargetField.ToExpression())
                .Distinct()
                .List();
            if (userKeys.Count == 0)
            {
                return;
            }

            List<DataKey> affectedUsers = new List<DataKey>();
            foreach (Edata userKeyData in userKeys)
            {
                DataKey userKey = userKeyData.GetDataKey(userRoleSpec.UserBfield.EntityBicite);
                runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName)
                    .Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey))
                    .Delete();
                runningContext.Service<IUserRoleService>().ReleaseCache(userKey);
                affectedUsers.Add(userKey);
            }

            new UserRoleExpansionCalculator().ReleaseByUsers(runningContext, affectedUsers);
            runningContext.TranscationEnd(new ReleaseUserRoleCacheCommand(affectedUsers));
        }

        /// <summary>
        /// 规范化角色集合：去空、去重
        /// </summary>
        /// <param name="roleKeys"></param>
        /// <returns></returns>
        private static List<DataKey> NormalizeRoleKeys(IEnumerable<DataKey> roleKeys)
        {
            return roleKeys?
                .Where(item => !item.IsEmpty)
                .Distinct()
                .ToList() ?? new List<DataKey>();
        }

        /// <summary>
        /// 构造“角色属于指定集合”的查询条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="roleKeys"></param>
        /// <returns></returns>
        private static ICriteria CreateRoleCriteria(IRunningContext runningContext, UserRoleBentitySpec userRoleSpec, IReadOnlyList<DataKey> roleKeys)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName);
            if (roleKeys.Count == 1)
            {
                criteria.Add(userRoleSpec.RoleBfield.EntityBicite.BuildEq(roleKeys[0]));
            }
            else
            {
                criteria.Add(Expression.Or(roleKeys.Select(item => userRoleSpec.RoleBfield.EntityBicite.BuildEq(item))));
            }
            return criteria;
        }

        #endregion

        #region 重置全部用户角色关系

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void ReleaseAll(IRunningContext runningContext)
        {
            UserRoleBentitySpec userRoleSpec = runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>();

            runningContext.Actuator<IDao>().ClearUp(userRoleSpec.EntityName);
            new UserRoleExpansionCalculator().ReleaseAll(runningContext);
            runningContext.Service<IUserRoleService>().ReleaseCache();
            runningContext.TranscationEnd(new ReleaseUserRoleCacheCommand());
        }

        #endregion

        #region 内部方法 - 系统角色相关

        /// <summary>
        /// 批量插入目标用户的表的系统角色关系
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="systemRoleKey"></param>
        /// <param name="sourceEntity"></param>
        /// <param name="userKey"></param>
        private static void InsertSystemRoleUsers(IDao dao, UserRoleBentitySpec userRoleSpec, DataKey systemRoleKey, Entity sourceEntity, DataKey userKey)
        {
            ICriteria criteria = dao.CreateCriteria(sourceEntity.Name);

            criteria.AddSelect(new CombExpression(systemRoleKey.Id))
                .AddSelect(new Int32Expression(systemRoleKey.EntitySn))
                .AddSelect(sourceEntity.IdField.ToExpression())
                .AddSelect(new Int32Expression(sourceEntity.Sn))
                .AddSelect(ValueExpression.Create(true));

            if (userKey.IsEmpty)
            {
                // 仅插入可登录用户
                LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(dao.RunningContext);
                Expression isNull = new IsNullExpression(new VariableName(null, JoinSegment.Negative(loginableBentitySpec.UserBfield.EntityBicite.Items[sourceEntity.Name]).ToString(), loginableBentitySpec.Bentity.Entity.IdFieldName).CreateVariable());
                criteria.Add(new NotExpression(isNull));
            }
            else
            {
                // 仅插入指定用户
                criteria.Add(sourceEntity.IdField.BuildEq(userKey.Id));
            }

            string[] sourceFields = new string[]
            {
                userRoleSpec.RoleBfield.EntityBicite.LocalIdFieldName,
                userRoleSpec.RoleBfield.EntityBicite.LocalTargetFieldName,
                userRoleSpec.UserBfield.EntityBicite.LocalIdFieldName,
                userRoleSpec.UserBfield.EntityBicite.LocalTargetFieldName,
                userRoleSpec.IsDirectBfield.EntityFieldName
            };

            dao.Insert(userRoleSpec.EntityName, sourceFields, criteria);
        }

        /// <summary>
        /// 批量插入目标用户的表的系统角色关系
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="userKey"></param>
        private static void InsertSystemRoleUsers(IDao dao, UserRoleBentitySpec userRoleSpec, DataKey userKey)
        {
            UserSystemRoleBentitySpec userSystemRoleBentitySpec = BentitySpec.Get<UserSystemRoleBentitySpec>(dao.RunningContext);
            SystemRoleBentitySpec systemRoleBentitySpec = BentitySpec.Get<SystemRoleBentitySpec>(dao.RunningContext);

            ICriteria criteria = dao.CreateCriteria(userSystemRoleBentitySpec.EntityName);

            criteria.AddSelect(userSystemRoleBentitySpec.SystemRoleBfield.EntitySicite.LocalIdField.ToExpression())
                .AddSelect(new Int32Expression(systemRoleBentitySpec.Bentity.Entity.Sn))
                .AddSelect(userSystemRoleBentitySpec.UserBfield.EntityBicite.LocalIdField.ToExpression())
                .AddSelect(userSystemRoleBentitySpec.UserBfield.EntityBicite.LocalTargetField.ToExpression())
                .AddSelect(ValueExpression.Create(true));

            if (userKey.IsEmpty)
            {
                // 仅插入可登录用户
                LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(dao.RunningContext);
                JoinSequence joinSequence = JoinSequence.CreateTwins(userSystemRoleBentitySpec.UserBfield.EntityBicite, loginableBentitySpec.UserBfield.EntityBicite);
                Expression isNull = new IsNullExpression(new VariableName(null, joinSequence.ToString(), loginableBentitySpec.Bentity.Entity.IdFieldName).CreateVariable());
                criteria.Add(new NotExpression(isNull));
            }
            else
            {
                // 仅插入指定用户
                criteria.Add(userSystemRoleBentitySpec.UserBfield.EntityBicite.BuildEq(userKey));
            }

            string[] sourceFields = new string[]
            {
                userRoleSpec.RoleBfield.EntityBicite.LocalIdFieldName,
                userRoleSpec.RoleBfield.EntityBicite.LocalTargetFieldName,
                userRoleSpec.UserBfield.EntityBicite.LocalIdFieldName,
                userRoleSpec.UserBfield.EntityBicite.LocalTargetFieldName,
                userRoleSpec.IsDirectBfield.EntityFieldName
            };

            dao.Insert(userRoleSpec.EntityName, sourceFields, criteria);
        }

        #endregion

        #region 内部方法 - 循环展开计算角色传递关系，直到全部展开为止

        /// <summary>
        /// 循环展开计算角色传递关系，直到全部展开为止
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="roleInheritBentitySpec"></param>
        /// <param name="userKey"></param>
        private static void SpreadRoles(IDao dao, UserRoleBentitySpec userRoleBentitySpec, RoleInheritBentitySpec roleInheritBentitySpec, DataKey userKey)
        {
            JoinSequence joinSequence = JoinSequence.CreateTwins(userRoleBentitySpec.RoleBfield.EntityBicite, roleInheritBentitySpec.ToBfield.EntityBicite);
            string joinPrefix = joinSequence.ToString();

            ICriteria criteria = dao.CreateCriteria(userRoleBentitySpec.EntityName)
                .AddSelect(new VariableExpression(userRoleBentitySpec.UserBfield.EntityBicite.LocalIdFieldName))
                .AddSelect(new VariableExpression(userRoleBentitySpec.UserBfield.EntityBicite.LocalTargetFieldName))
                .AddSelect(new VariableName(null, joinPrefix, roleInheritBentitySpec.FromBfield.EntityBicite.LocalIdFieldName).CreateVariable())
                .AddSelect(new VariableName(null, joinPrefix, roleInheritBentitySpec.FromBfield.EntityBicite.LocalTargetFieldName).CreateVariable())
                .AddSelect(ValueExpression.Create(false))
                .Distinct();

            if (!userKey.IsEmpty)
            {
                criteria.Add(userRoleBentitySpec.UserBfield.EntityBicite.BuildEq(userKey));
            }

            // 排除已有关系
            string exclusiveSourcePrefix = criteria.GenerateSourcePrefix();

            ICriteria joinCriteria;
            criteria.Join(JoinType.LeftOuterJoin,
                              userRoleBentitySpec.EntityName,
                              exclusiveSourcePrefix,
                              CreateExclusiveJoinCondition(exclusiveSourcePrefix, joinPrefix, userRoleBentitySpec, roleInheritBentitySpec),
                              out joinCriteria);

            criteria.Add(new IsNullExpression(new VariableName(exclusiveSourcePrefix, null, userRoleBentitySpec.RoleBfield.EntityBicite.LocalTargetFieldName).CreateVariable()));

            string[] sourceFileNames = new string[]
                                                    {
                                                        userRoleBentitySpec.UserBfield.EntityBicite.LocalIdFieldName,
                                                        userRoleBentitySpec.UserBfield.EntityBicite.LocalTargetFieldName,
                                                        userRoleBentitySpec.RoleBfield.EntityBicite.LocalIdFieldName,
                                                        userRoleBentitySpec.RoleBfield.EntityBicite.LocalTargetFieldName,
                                                        userRoleBentitySpec.IsDirectBfield.EntityFieldName
                                                    };

            dao.Insert(userRoleBentitySpec.EntityName, sourceFileNames, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exclusiveSourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="roleInheritBentitySpec"></param>
        /// <returns></returns>
        private static Expression CreateExclusiveJoinCondition(string exclusiveSourcePrefix, string joinPrefix, UserRoleBentitySpec userRoleBentitySpec, RoleInheritBentitySpec roleInheritBentitySpec)
        {
            EqExpression eq1 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, userRoleBentitySpec.UserBfield.EntityBicite.LocalIdFieldName).CreateVariable(),
                new VariableName(null, null, userRoleBentitySpec.UserBfield.EntityBicite.LocalIdFieldName).CreateVariable());

            EqExpression eq2 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, userRoleBentitySpec.UserBfield.EntityBicite.LocalTargetFieldName).CreateVariable(),
                new VariableName(null, null, userRoleBentitySpec.UserBfield.EntityBicite.LocalTargetFieldName).CreateVariable());

            EqExpression eq3 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, userRoleBentitySpec.RoleBfield.EntityBicite.LocalIdFieldName).CreateVariable(),
                new VariableName(null, joinPrefix, roleInheritBentitySpec.FromBfield.EntityBicite.LocalIdFieldName).CreateVariable());

            EqExpression eq4 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, userRoleBentitySpec.RoleBfield.EntityBicite.LocalTargetFieldName).CreateVariable(),
                new VariableName(null, joinPrefix, roleInheritBentitySpec.FromBfield.EntityBicite.LocalTargetFieldName).CreateVariable());

            return Expression.And(eq1, eq2, eq3, eq4);
        }

        #endregion
    }
}
