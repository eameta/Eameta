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
using System.Threading;
using Ea.Data;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IUserRoleService), typeof(IBentitySpecService))]
    sealed class UserRoleService: AbstractService, IUserRoleService
    {
        private Cache cache;

        /// <summary>
        /// 获取用户的所有角色
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public UserRoles GetRoles(IRunningContext runningContext, DataKey userKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (userKey.IsEmpty)
            {
                return new UserRoles(new List<DataKey>(), new List<string>(), SystemRoles.None);
            }
            return cache.Inquire(runningContext, userKey);
        }

        /// <summary>
        /// 
        /// </summary>
        public void ReleaseCache()
        {
            cache.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userKey"></param>
        public void ReleaseCache(DataKey userKey)
        {
            cache.Remove(userKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            try
            {
                cache = new Cache(new UserRolesHelper(runningContext.Service<IBentitySpecService>().GetValid<UserRoleBentitySpec>()).Inquiry);
                return null;
            }
            catch (Exception ex)
            {
                if (runningContext.Kernel.SkipMetaError)
                {
                    cache = new Cache((_, _) => UserRoles.Empty);
                    Logger.Error($"启动{runningContext.GetString(typeof(IUserRoleService))}失败。", ex);
                    return ex.Message;
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        private delegate UserRoles InquireHandler(IRunningContext runningContext, DataKey dataKey);

        #region 内嵌类 - 用户角色查询帮助器

        /// <summary>
        /// 用户角色查询帮助器
        /// </summary>
        private sealed class UserRolesHelper
        {
            private readonly UserRoleBentitySpec userRoleSpec;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userRoleSpec"></param>
            public UserRolesHelper(UserRoleBentitySpec userRoleSpec)
            {
                this.userRoleSpec = userRoleSpec;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="userKey"></param>
            /// <returns></returns>
            public UserRoles Inquiry(IRunningContext runningContext, DataKey userKey)
            {
                List<DataKey> roleKeys = new List<DataKey>();
                List<string> roleNames = new List<string>();
                SystemRoles systemRoles = SystemRoles.None;

                List<Edata> userRoles = runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName)
                    .Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey))
                    .List();

                if (userRoles.Count == 0)
                {
                    // 初始化计算
                    new UserRoleCalculator().Calculate(runningContext, userKey);
                    userRoles = runningContext.Actuator<IDao>().CreateCriteria(userRoleSpec.EntityName)
                        .Add(userRoleSpec.UserBfield.EntityBicite.BuildEq(userKey))
                        .List();
                }

                SystemRoleAccessObject srao = runningContext.Service<ISystemRoleService>().SystemRoles;
                foreach (Edata userRole in userRoles)
                {
                    DataKey roleKey = userRole.GetDataKey(userRoleSpec.RoleBfield.EntityBicite);
                    roleKeys.Add(roleKey);

                    SystemRoles currentSystemRoles;
                    int currentEntitySn;
                    if (srao.TryGet(roleKey, out currentSystemRoles))
                    {
                        systemRoles |= currentSystemRoles;
                    }
                    else if (srao.TryGet(roleKey, out currentEntitySn))
                    {
                        roleNames.Add(runningContext.Service<IEntityService>().Get(currentEntitySn).Name);
                    }
                }

                return new UserRoles(CUtil.Unique<DataKey>(roleKeys), CUtil.Unique(roleNames), systemRoles);
            }
        }

        #endregion

        #region 内嵌类 - 缓存

        /// <summary>
        /// 缓存
        /// </summary>
        private sealed class Cache
        {
            // 多实例部署的兜底：缓存最多保留 30 秒；正式多实例可升级为授权版本号/失效广播。
            private static readonly TimeSpan Ttl = TimeSpan.FromSeconds(30);
            private readonly InquireHandler handler;
            private readonly Dictionary<DataKey, CacheEntry> dictionary = new Dictionary<DataKey, CacheEntry>();
            private readonly ReaderWriterLock locker = new ReaderWriterLock();

            /// <summary>
            /// 缓存
            /// </summary>
            /// <param name="handler"></param>
            public Cache(InquireHandler handler)
            {
                this.handler = handler;
            }

            /// <summary>
            /// 
            /// </summary>
            public void Clear()
            {
                dictionary.Clear();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="userKey"></param>
            public void Remove(DataKey userKey)
            {
                dictionary.Remove(userKey);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="dataKey"></param>
            /// <returns></returns>
            public UserRoles Inquire(IRunningContext runningContext, DataKey dataKey)
            {
                UserRoles results;

                locker.AcquireReaderLock(Timeout.Infinite);
                try
                {
                    if (dictionary.TryGetValue(dataKey, out CacheEntry cached) && !IsExpired(cached.LoadedAt))
                    {
                        return cached.Roles;
                    }
                }
                finally
                {
                    locker.ReleaseReaderLock();
                }

                locker.AcquireWriterLock(Timeout.Infinite);
                try
                {
                    if (dictionary.TryGetValue(dataKey, out CacheEntry existing))
                    {
                        if (!IsExpired(existing.LoadedAt))
                        {
                            return existing.Roles;
                        }
                        dictionary.Remove(dataKey);
                    }

                    results = handler(runningContext, dataKey);
                    dictionary.Add(dataKey, new CacheEntry { Roles = results, LoadedAt = DateTimeOffset.UtcNow });
                    return results;
                }
                finally
                {
                    locker.ReleaseWriterLock();
                }
            }

            /// <summary>
            /// 缓存项是否已过期
            /// </summary>
            /// <param name="loadedAt"></param>
            /// <returns></returns>
            private static bool IsExpired(DateTimeOffset loadedAt)
            {
                return DateTimeOffset.UtcNow - loadedAt >= Ttl;
            }

            /// <summary>
            /// 缓存项
            /// </summary>
            private sealed class CacheEntry
            {
                public UserRoles Roles { get; set; }

                public DateTimeOffset LoadedAt { get; set; }
            }
        }

        #endregion
    }
}
