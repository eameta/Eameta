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
using System.Collections.Concurrent;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.AccessControl;
using Ea.Authentication.Configuration;
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Graphic;
using Ea.Expressive;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof (IIdentityService), typeof(IBentityService), typeof(IBentitySpecService))]
    internal sealed class IdentityService : AbstractService, IIdentityService
    {
        private IdentityBentitySpec bentitySpec;
        private IdentityHistoryBentitySpec historyBentitySpec;
        private ConcurrentDictionary<Comb, ClassNullable<Identity>> identityCachePool;

        /// <summary>
        /// 获取会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, Comb id, out Identity identity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            ClassNullable<Identity> nullableSession = identityCachePool.GetOrAdd(id, delegate { return LoadIdentity(runningContext, id); });
            identity = nullableSession.Value;
            if (identity != null)
            {
                // 记录最近活动时间
                identity.ActiveTime = runningContext.StartingTime;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private ClassNullable<Identity> LoadIdentity(IRunningContext runningContext, Comb id)
        {
            Edata data;
            if (Inquiry.TryGet(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, id), out data))
            {
                DataKey loginableKey = data.GetDataKey(bentitySpec.LoginableBfield.EntitySicite);
                string loginName = data.GetString(bentitySpec.LoginNameBfield.EntityFieldName);
                DataKey userKey = data.GetDataKey(bentitySpec.UserBfield.EntityBicite);
                DateTime loginAt = data.GetDateTime(bentitySpec.LoginAtBfield.EntityFieldName);
                DateTime validTime = data.GetDateTime(bentitySpec.ValidTimeBfield.EntityFieldName);
                return new ClassNullable<Identity>(new Identity(data.DataKey, loginableKey, loginName, userKey)
                {
                    LoginAt = loginAt,
                    SavingAt = runningContext.StartingTime,
                    ValidTime = validTime
                });
            }
            return new ClassNullable<Identity>(null);
        }

        #region 登录 - 根据用户及登录账号

        /// <summary>
        /// 根据用户及登录账号建立会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="loginableId"></param>
        /// <param name="loginName"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public Identity CreateByLoginable(IRunningContext runningContext, IClient client, Comb loginableId, string loginName, DataKey userKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);
            ArgumentValidation.CheckEmpty(nameof(loginableId), loginableId);

            ProcessExistedIdentities(runningContext, client, loginableId);

            Edata identityData = CreateIdentityData(runningContext, bentitySpec, client, userKey, loginableId, loginName);
            EdataAddCommand.Execute(runningContext, identityData);

            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            Identity identity = new Identity(identityData.DataKey, new DataKey(bentitySpec.LoginableBfield.EntitySicite.TargetEntity.Sn, loginableId), loginName, userKey)
            {
                LoginAt = runningContext.StartingTime,
                ActiveTime = runningContext.StartingTime,
                ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout)
            };

            return identityCachePool.GetOrAdd(identityData.Id, new ClassNullable<Identity>(identity)).Value;
        }

        #endregion

        #region 确保已登录 - 根据客户端接口和登录账号标识建立会话

        /// <summary>
        /// 根据指定用户建立会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        public Identity EnsureByLoginable(IRunningContext runningContext, IClient client, Comb loginableId)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);
            ArgumentValidation.CheckEmpty(nameof(loginableId), loginableId);

            Edata loginableData;
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (!loginableBentitySpec.TryGet(runningContext, loginableId, out loginableData))
            {
                throw new EaException("无登录账号，无法登录！");
            }
            DataKey userKey = loginableData.GetDataKey(loginableBentitySpec.UserBfield.EntityBicite);

            Edata identityData;
            if (!TryGetIdentity(runningContext, client, loginableData.Id, out identityData))
            {
                identityData = CreateIdentityData(runningContext, bentitySpec, client, userKey, loginableData.Id, loginableData.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName));
                EdataAddCommand.Execute(runningContext, identityData);
            }

            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            Identity identity = new Identity(identityData.DataKey, identityData.GetDataKey(bentitySpec.LoginableBfield.EntitySicite), identityData.GetString(bentitySpec.LoginNameBfield.EntityFieldName), userKey)
            {
                LoginAt = runningContext.StartingTime,
                ActiveTime = runningContext.StartingTime,
                ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout)
            };

            return identityCachePool.GetOrAdd(identityData.Id, new ClassNullable<Identity>(identity)).Value;
        }

        #endregion

        #region 登录 - 仅根据用户

        /// <summary>
        /// 根据指定用户建立会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        public Identity EnsureByUser(IRunningContext runningContext, IClient client, DataKey userKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);
            ArgumentValidation.CheckEmpty(nameof(userKey), userKey);

            Edata loginableData;
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (!loginableBentitySpec.TryGet(runningContext, userKey, out loginableData))
            {
                throw new EaException("用户无登录账号，无法登录！");
            }

            ProcessExistedIdentities(runningContext, client, loginableData.Id);

            Edata identityData = CreateIdentityData(runningContext, bentitySpec, client, userKey, loginableData.Id, loginableData.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName));
            EdataAddCommand.Execute(runningContext, identityData);

            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            Identity identity = new Identity(identityData.DataKey, identityData.GetDataKey(bentitySpec.LoginableBfield.EntitySicite), identityData.GetString(bentitySpec.LoginNameBfield.EntityFieldName), userKey)
            {
                LoginAt = runningContext.StartingTime,
                ActiveTime = runningContext.StartingTime,
                ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout)
            };

            return identityCachePool.GetOrAdd(identityData.Id, new ClassNullable<Identity>(identity)).Value;
        }

        #endregion

        #region 确保已登录 - 根据客户端接口和API密钥查找已有

        /// <summary>
        /// 根据指定用户建立会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="apiKey"></param>
        /// <returns></returns>
        public Identity EnsureByApiKey(IRunningContext runningContext, IClient client, Comb apiKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);
            ArgumentValidation.CheckEmpty(nameof(apiKey), apiKey);

            Edata loginableData;
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (!loginableBentitySpec.TryGetApiKey(runningContext, apiKey, out loginableData))
            {
                throw new EaException("API密钥无效，无法登录！");
            }
            DataKey userKey = loginableData.GetDataKey(loginableBentitySpec.UserBfield.EntityBicite);

            Edata identityData;
            if (!TryGetIdentity(runningContext, client, loginableData.Id, out identityData))
            {
                identityData = CreateIdentityData(runningContext, bentitySpec, client, userKey, loginableData.Id, loginableData.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName));
                EdataAddCommand.Execute(runningContext, identityData);
            }

            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            Identity identity = new Identity(identityData.DataKey, identityData.GetDataKey(bentitySpec.LoginableBfield.EntitySicite), identityData.GetString(bentitySpec.LoginNameBfield.EntityFieldName), userKey)
            {
                LoginAt = runningContext.StartingTime,
                ActiveTime = runningContext.StartingTime,
                ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout)
            };

            return identityCachePool.GetOrAdd(identityData.Id, new ClassNullable<Identity>(identity)).Value;
        }

        #endregion

        /// <summary>
        /// 获取已有会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="loginableId"></param>
        /// <param name="identityData"></param>
        /// <returns></returns>
        private bool TryGetIdentity(IRunningContext runningContext, IClient client, Comb loginableId, out Edata identityData)
        {
            if (AuthenticationConfiguration.GetCurrent(runningContext.Kernel).LoginableSpecialization.Items.TryGet(loginableId, out LoginableSpecializationItem specializationItem))
            {
                if (specializationItem.SessionSharing)
                {
                    // 允许重复登录时，不返回已有会话（即每次都新建会话）
                    identityData = null;
                    return false;
                }
            }

            // 查询已有会话
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(bentitySpec.EntityName)
                .Add(VariableExpression.Eq(bentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName, loginableId))
                .Add(VariableExpression.Eq(bentitySpec.ClientKeyBfield.EntityFieldName, client.Key));
            identityData = criteria.First();
            return identityData != null;
        }

        /// <summary>
        /// 注销已有会话（允许多次登录时跳过）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="loginableId"></param>
        private void ProcessExistedIdentities(IRunningContext runningContext, IClient client, Comb loginableId)
        {
            if (AuthenticationConfiguration.GetCurrent(runningContext.Kernel).LoginableSpecialization.Items.TryGet(loginableId, out LoginableSpecializationItem specializationItem))
            {
                if (specializationItem.SessionSharing)
                {
                    // 允许多次登录
                    return;
                }
            }

            // 注销已有会话
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(bentitySpec.EntityName)
                .Add(VariableExpression.Eq(bentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName, loginableId))
                .Add(VariableExpression.Eq(bentitySpec.ClientKeyBfield.EntityFieldName, client.Key));
            foreach(Edata identityData in criteria.List())
            {
                DeleteImpl(runningContext, identityData, LogoutReason.SessionConflict, identityData.GetString(bentitySpec.IpBfield.EntityFieldName));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="spec"></param>
        /// <param name="client"></param>
        /// <param name="userKey"></param>
        /// <param name="loginableId"></param>
        /// <param name="loginName"></param>
        /// <returns></returns>
        private Edata CreateIdentityData(IRunningContext runningContext, IdentityBentitySpec spec, IClient client, DataKey userKey, Comb loginableId, string loginName)
        {
            Edata data = spec.Bentity.CreateNew(runningContext);
            data.SetDataKey(spec.UserBfield.EntityBicite, userKey);
            data[spec.LoginableBfield.EntitySicite.LocalIdFieldName] = loginableId;
            data[spec.LoginNameBfield.EntityFieldName] = loginName;
            data[spec.ClientKeyBfield.EntityFieldName] = client.Key;
            data[spec.IpBfield.EntityFieldName] = client.Ip.ToString();
            data[spec.LoginAtBfield.EntityFieldName] = runningContext.StartingTime;
            data[spec.ActiveAtBfield.EntityFieldName] = runningContext.StartingTime;
            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            data[spec.ValidTimeBfield.EntityFieldName] = runningContext.StartingTime.AddMinutes(ac.SessionTimeout);
            return data;
        }

        /// <summary>
        /// 保存最近活动时间
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identity"></param>
        internal void SaveActiveAt(IRunningContext runningContext, Identity identity)
        {
            if (identity.SavingAt >= identity.ActiveTime)
            {
                // 活动时间已保存
                return;
            }

            Edata data;
            if (!Inquiry.TryGet(runningContext, bentitySpec.EntityName, identity.Id, out data))
            {
                // 会话数据不存在
                return;
            }

            data[bentitySpec.ActiveAtBfield.EntityFieldName] = identity.ActiveTime;
            EdataModifyCommand.Execute(runningContext, data);
            identity.SavingAt = identity.ActiveTime;
        }

        #region 注销会话

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="reason"></param>
        /// <param name="reasonDetail"></param>
        public void Delete(IRunningContext runningContext, Comb id, LogoutReason reason, String reasonDetail)
        {
            Edata data;
            if (Inquiry.TryGet(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, id), out data))
            {
                DeleteImpl(runningContext, data, reason, reasonDetail);
            }
            else
            {
                identityCachePool.TryRemove(data.Id, out _);
            }
        }

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="reason"></param>
        /// <param name="reasonDetail"></param>
        private void DeleteImpl(IRunningContext runningContext, Edata data, LogoutReason reason, String reasonDetail)
        {
            string reasonString;
            if (string.IsNullOrEmpty(reasonDetail))
            {
                reasonString = runningContext.Kernel.Resource.GetString(reason);
            }
            else
            {
                reasonString = $"{runningContext.Kernel.Resource.GetString(reason)}:{reasonDetail}";
            }

            Edata historyData = historyBentitySpec.Bentity.CreateNew(runningContext);
            historyData.SetId(data.Id);
            historyData[historyBentitySpec.ClientKeyBfield.EntityFieldName] = data[bentitySpec.ClientKeyBfield.EntityFieldName];
            historyData[historyBentitySpec.UserBfield.EntityBicite.LocalIdFieldName] = data[bentitySpec.UserBfield.EntityBicite.LocalIdFieldName];
            historyData[historyBentitySpec.UserBfield.EntityBicite.LocalTargetFieldName] = data[bentitySpec.UserBfield.EntityBicite.LocalTargetFieldName];
            historyData[historyBentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName] = data[bentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName];
            historyData[historyBentitySpec.LoginNameBfield.EntityFieldName] = data[bentitySpec.LoginNameBfield.EntityFieldName];
            historyData[historyBentitySpec.ReasonBfield.EntityFieldName] = reasonString;
            historyData[historyBentitySpec.IpBfield.EntityFieldName] = data[bentitySpec.IpBfield.EntityFieldName];
            historyData[historyBentitySpec.LoginAtBfield.EntityFieldName] = data[bentitySpec.LoginAtBfield.EntityFieldName];
            historyData[historyBentitySpec.ActiveAtBfield.EntityFieldName] = data[bentitySpec.ActiveAtBfield.EntityFieldName];
            historyData[historyBentitySpec.ValidTimeBfield.EntityFieldName] = data[bentitySpec.ValidTimeBfield.EntityFieldName];
            historyData[historyBentitySpec.LogoutAtBfield.EntityFieldName] = runningContext.StartingTime;

            // 先记录历史，后执行注销，这样可通过获取尚未删除的会话来做更多的处理
            // 采用事务方式
            runningContext.Transact($"记录{historyBentitySpec.Bentity.DisplayName.Get(runningContext)}后删除{bentitySpec.Bentity.DisplayName.Get(runningContext)}：{data.DataKey}。", trc =>
            {
                EdataAddCommand.Execute(trc, historyData);
                EdataDeleteCommand.Execute(trc, data.DataKey);
            });

            identityCachePool.TryRemove(data.Id, out _);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal ConcurrentDictionary<Comb, ClassNullable<Identity>> GetCachePool()
        {
            return identityCachePool;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);
            bentitySpec = BentitySpec.Get<IdentityBentitySpec>(runningContext);
            historyBentitySpec = BentitySpec.Get<IdentityHistoryBentitySpec>(runningContext);
            identityCachePool = new ConcurrentDictionary<Comb, ClassNullable<Identity>>();
        }
    }
}