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

using Ea.Authentication.Configuration;
using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Graphic;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Json;
using Ea.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.AccessControl;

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
        private IdentityCache cache;

        #region 获取已有会话

        /// <summary>
        /// 获取已有会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, Comb id, out Identity identity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            if (cache.TryGet(id, out var identityAndSavingTime))
            {
                // 记录最近活动时间
                identity = identityAndSavingTime.Value.Identity;
                identity.ActiveAt = runningContext.StartingTime;
                cache.Save(identity, true, identityAndSavingTime.Value.SavingTime);
                return true;
            }

            // 从数据库加载
            Edata data;
            if (Inquiry.TryGet(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, id), out data))
            {
                identity = bentitySpec.Create(data);
                // 记录最近活动时间
                identity.ActiveAt = runningContext.StartingTime;
                cache.Save(identity, true, GetCurrentSavingTime(runningContext));
                return true;
            }
            else
            {
                // 找不到时设置空数据，避免频繁查询增加数据库压力
                // 空数据的特征是Loginable和User皆为空
                data = bentitySpec.Bentity.CreateNew(runningContext, id);
                identity = bentitySpec.Create(data);
                // 记录最近活动时间
                identity.ActiveAt = runningContext.StartingTime;
                cache.Save(identity, false, DateTimeOffsetType.High.MaxValue);
            }

            return false;
        }

        #endregion

        #region 根据登录账号登录，如果已登录（直接返回已有会话 或 先注销旧会话再登录）

        /// <summary>
        /// 根据登录账号登录，如果已登录（直接返回已有会话 或 先注销旧会话再登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <param name="client"></param>
        /// <param name="appendixKey"></param>
        /// <param name="forceNew">强制新登录（冲突时删除旧登录；若登录账号/用户配置了允许多会话则不删除）</param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        public Identity Login(IRunningContext runningContext, Comb loginableId, IClient client, string appendixKey, bool isAuthenticated, bool forceNew, IPAddress ip, bool isLocal)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(loginableId), loginableId);
            ArgumentValidation.CheckNull(nameof(client), client);

            appendixKey ??= string.Empty;

            Edata loginableData;
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (!loginableBentitySpec.TryGet(runningContext, loginableId, out loginableData))
            {
                throw new EaException("无登录账号，无法登录！");
            }
            DataKey userKey = loginableData.GetDataKey(loginableBentitySpec.UserBfield.EntityBicite);

            Identity identity;

            if (!forceNew)
            {
                // 不强制新登录时，尝试获取已有会话

                // 尝试从缓存中获取
                if (cache.TryGet(loginableData.DataKey, userKey, client.Key, appendixKey, out var identityAndSavingTime))
                {
                    identity = identityAndSavingTime.Value.Item1;
                    identity.ActiveAt = runningContext.StartingTime;
                    cache.Save(identity, true, identityAndSavingTime.Value.SavingTime);
                    return identity;
                }

                // 尝试从数据库获取已有会话
                List<Edata> exists = ListAll(runningContext, loginableId, userKey, client, appendixKey);
                if (exists.Count > 0)
                {
                    identity = bentitySpec.Create(exists[0]);
                    identity.ActiveAt = runningContext.StartingTime;
                    cache.Save(identity, true, GetCurrentSavingTime(runningContext));
                    return identity;
                }
            }
            else
            {
                if (AuthenticationConfiguration.GetCurrent(runningContext.Kernel).LoginableSpecialization.GetSessionSharing(loginableId, userKey))
                {
                    // 允许会话共享（即同一用户同时多次登录）：保留已有会话，不删除旧会话。
                    // 会话表对（登录账号、用户、客户端、补充键）有唯一约束，故为新会话生成唯一的补充键以避免与旧会话冲突；
                    // 旧的网页会话本来就不依赖补充键恢复（按会话标识查找），不受影响。
                    appendixKey = Comb.NewComb().ToString();
                }
                else
                {
                    // 强制新登录前删除已有重复会话
                    LogoutExistedIdentities(runningContext, loginableId, userKey, client, appendixKey);
                }
            }

            // 登录
            identity = new Identity(
                new DataKey(bentitySpec.Bentity.Entity.Sn, Comb.NewComb()),
                new DataKey(BentitySpec.Get<LoginableBentitySpec>(runningContext).Bentity.Entity.Sn, loginableId),
                userKey,
                client,
                appendixKey,
                isAuthenticated);
            identity.ActiveAt = runningContext.StartingTime;
            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            identity.ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout);

            Edata identityData = bentitySpec.Create(runningContext,
                identity,
                loginableData.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName),
                ip,
                isLocal);
            EdataAddCommand.Execute(runningContext, identityData);

            cache.Save(identity, false, GetCurrentSavingTime(runningContext));
            WriteLoginAudit(runningContext, identity, true, null);

            return identity;
        }

        /// <summary>
        /// 记录登录审核日志
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identity"></param>
        /// <param name="success"></param>
        /// <param name="reason"></param>
        private static void WriteLoginAudit(IRunningContext runningContext, Identity identity, bool success, string reason)
        {
            try
            {
                string clientKey = identity == null ? String.Empty : identity.Client.Key;
                if (identity != null)
                {
                    LogContext.Current.UserKey = identity.UserKey.ToString();
                }
                Dictionary<string, object> detail = new Dictionary<string, object>
                {
                    { "LoginableId", identity == null ? Comb.Empty.ToString() : identity.LoginableId.ToString() },
                    { "UserKey", identity == null ? DataKey.Empty.ToString() : identity.UserKey.ToString() },
                    { "ClientKey", clientKey },
                    { "IsAuthenticated", identity != null && identity.IsAuthenticated },
                    { "Success", success },
                    { "Reason", reason ?? String.Empty }
                };
                Log.GetLogger(typeof(IdentityService)).Audit(AuditEntry.ForEvent(AuditCategory.Login, AuditAction.Login,
                    success ? AuditResult.Success : AuditResult.Failure, ToAuditClient(clientKey), clientKey, 0,
                    JsonUtil.Serialize(runningContext.Kernel, detail).ToString(),
                    "Session", identity == null ? String.Empty : identity.Id.ToString()));
            }
            catch
            {
                // 审核日志写入失败不影响登录
            }
        }

        /// <summary>
        /// 记录登出审核日志
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="reason"></param>
        private void WriteLogoutAudit(IRunningContext runningContext, Edata data, string reason)
        {
            try
            {
                string clientKey = data.GetString(bentitySpec.ClientKeyBfield.EntityFieldName);
                Dictionary<string, object> detail = new Dictionary<string, object>
                {
                    { "Reason", reason ?? String.Empty },
                    { "ClientKey", clientKey },
                    { "LoginName", data.GetString(bentitySpec.LoginNameBfield.EntityFieldName) },
                    { "SessionId", data.Id.ToString() }
                };
                Log.GetLogger(typeof(IdentityService)).Audit(AuditEntry.ForEvent(AuditCategory.Logout, AuditAction.Logout,
                    AuditResult.Success, ToAuditClient(clientKey), clientKey, 0,
                    JsonUtil.Serialize(runningContext.Kernel, detail).ToString(), "Session", data.Id.ToString()));
            }
            catch
            {
                // 审核日志写入失败不影响登出
            }
        }

        /// <summary>
        /// 客户端标识转审核日志客户端类型
        /// </summary>
        /// <param name="clientKey"></param>
        /// <returns></returns>
        private static AuditClient ToAuditClient(string clientKey)
        {
            if (String.IsNullOrEmpty(clientKey))
            {
                return AuditClient.Other;
            }

            switch (clientKey.ToLowerInvariant())
            {
                case "web":
                    return AuditClient.Web;
                case "oauth":
                case "oauth21":
                    return AuditClient.OAuth;
                case "mcp":
                    return AuditClient.Mcp;
                case "job":
                    return AuditClient.Job;
                default:
                    return AuditClient.Other;
            }
        }

        #endregion

        #region 仅根据用户登录，如果已登录直接返回已有会话（注意本方法无需用户有登录账号，仅用于后台执行时模拟身份）

        /// <summary>
        /// 仅根据用户登录，如果已登录直接返回已有会话（注意本方法无需用户有登录账号，仅用于后台执行时模拟身份）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="client"></param>
        /// <param name="appendixKey"></param>
        /// <returns></returns>
        public Identity LoginByUser(IRunningContext runningContext, DataKey userKey, IClient client, string appendixKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);
            ArgumentValidation.CheckEmpty(nameof(userKey), userKey);

            appendixKey ??= string.Empty;
            Identity identity;

            // 尝试从缓存中获取已有会话
            if (cache.TryGet(DataKey.Empty, userKey, client.Key, appendixKey, out var identityAndSavingTime))
            {
                identity = identityAndSavingTime.Value.Identity;
                identity.ActiveAt = runningContext.StartingTime;
                cache.Save(identity, true, identityAndSavingTime.Value.SavingTime);
                return identity;
            }

            // 尝试从数据库获取已有会话
            List<Edata> exists = ListAll(runningContext, Comb.Empty, userKey, client, appendixKey);
            if (exists.Count > 0)
            {
                identity = bentitySpec.Create(exists[0]);
                cache.Save(identity, true, GetCurrentSavingTime(runningContext));
                return identity;
            }

            identity = new Identity(
                            new DataKey(bentitySpec.Bentity.Entity.Sn, Comb.NewComb()),
                            DataKey.Empty,
                            userKey,
                            client,
                            appendixKey,
                            true);
            identity.ActiveAt = runningContext.StartingTime;
            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            identity.ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout);

            Edata identityData = bentitySpec.Create(runningContext,
                identity,
                string.Empty,
                IPAddress.None,
                false);
            EdataAddCommand.Execute(runningContext, identityData);

            cache.Save(identity, false, GetCurrentSavingTime(runningContext));

            return identity;

        }

        #endregion

        #region 根据客户端接口和API密钥登录

        /// <summary>
        /// 根据客户端接口和API密钥登录
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="apiKey"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        public Identity LoginByApiKey(IRunningContext runningContext, IClient client, Comb apiKey, IPAddress ip, bool isLocal)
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

            Identity identity;

            if (cache.TryGet(loginableData.DataKey, userKey, client.Key, string.Empty, out var identityAndSavingTime))
            {
                identity = identityAndSavingTime.Value.Identity;
                identity.ActiveAt = runningContext.StartingTime;
                cache.Save(identity, true, identityAndSavingTime.Value.SavingTime);
                return identity;
            }

            // 从数据库加载已有会话
            Edata identityData;
            List<Edata> identityDataList = ListAll(runningContext, loginableData.Id, userKey, client, string.Empty);
            if (identityDataList.Count > 0)
            {
                identityData = identityDataList[0];
                identity = bentitySpec.Create(identityData);
                identity.ActiveAt = runningContext.StartingTime;
                cache.Save(identity, true, GetCurrentSavingTime(runningContext));
                return identity;
            }

            // 创建新会话
            identity = new Identity(
                                new DataKey(bentitySpec.Bentity.Entity.Sn, Comb.NewComb()),
                                loginableData.DataKey,
                                userKey,
                                client,
                                string.Empty,
                                true);
            identity.ActiveAt = runningContext.StartingTime;
            AuthenticationConfiguration ac = AuthenticationConfiguration.GetCurrent(runningContext.Kernel);
            identity.ValidTime = runningContext.StartingTime.AddMinutes(ac.SessionTimeout);

            identityData = bentitySpec.Create(runningContext,
                identity,
                loginableData.GetString(bentitySpec.LoginNameBfield.EntityFieldName),
                ip,
                isLocal);
            EdataAddCommand.Execute(runningContext, identityData);

            cache.Save(identity, false, GetCurrentSavingTime(runningContext));
            return identity;
        }

        #endregion

        #region 从数据库中获取已有会话

        /// <summary>
        /// 从数据库中获取已有会话（最多只有1个）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <param name="userKey"></param>
        /// <param name="client"></param>
        /// <param name="appendixKey"></param>
        /// <returns></returns>
        private List<Edata> ListAll(IRunningContext runningContext, Comb loginableId, DataKey userKey, IClient client, string appendixKey)
        {
            return runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName)
                .Add(VariableExpression.Eq(bentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName, loginableId))
                .Add(bentitySpec.UserBfield.CreateEqCondition(null, null, userKey))
                .Add(VariableExpression.Eq(bentitySpec.ClientKeyBfield.EntityFieldName, client.Key))
                .Add(VariableExpression.Eq(bentitySpec.AppendixKeyBfield.EntityFieldName, appendixKey ?? string.Empty))
                .List();
        }

        #endregion

        /// <summary>
        /// 注销已有重复会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <param name="userKey"></param>
        /// <param name="client"></param>
        /// <param name="appendixKey"></param>
        private void LogoutExistedIdentities(IRunningContext runningContext, Comb loginableId, DataKey userKey, IClient client, string appendixKey)
        {
            foreach(Edata identityData in ListAll(runningContext, loginableId, userKey, client, appendixKey))
            {
                // 注销已有会话
                AddHistoryAndDeleteImpl(runningContext, identityData, LogoutReason.SessionConflict, identityData.GetString(bentitySpec.IpBfield.EntityFieldName));
                cache.Delete(identityData.Id);
            }
        }

        /// <summary>
        /// 保存最近活动时间
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="activeAt"></param>
        internal void SaveActiveAt(IRunningContext runningContext, Comb id, DateTimeOffset activeAt)
        {
            Edata data;
            if (!Inquiry.TryGet(runningContext, bentitySpec.EntityName, id, out data))
            {
                // 会话数据不存在
                return;
            }

            data[bentitySpec.IsOfflineBfield.EntityFieldName] = false;
            data[bentitySpec.ActiveAtBfield.EntityFieldName] = activeAt;
            EdataModifyCommand.Execute(runningContext, data);
        }

        /// <summary>
        /// 保存离线状态
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        internal void SaveInactive(IRunningContext runningContext, Comb id)
        {
            Edata data;
            if (!Inquiry.TryGet(runningContext, bentitySpec.EntityName, id, out data))
            {
                // 会话数据不存在
                return;
            }

            data[bentitySpec.IsOfflineBfield.EntityFieldName] = true;
            EdataModifyCommand.Execute(runningContext, data);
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
                AddHistoryAndDeleteImpl(runningContext, data, reason, reasonDetail);
                cache.Delete(data.Id);
            }
            else
            {
                cache.Delete(id);
            }
        }

        /// <summary>
        /// 删除会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="reason"></param>
        /// <param name="reasonDetail"></param>
        internal void AddHistoryAndDeleteImpl(IRunningContext runningContext, Edata data, LogoutReason reason, String reasonDetail)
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

            historyData[historyBentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName] = data[bentitySpec.LoginableBfield.EntitySicite.LocalIdFieldName];
            historyData[historyBentitySpec.UserBfield.EntityBicite.LocalIdFieldName] = data[bentitySpec.UserBfield.EntityBicite.LocalIdFieldName];
            historyData[historyBentitySpec.UserBfield.EntityBicite.LocalTargetFieldName] = data[bentitySpec.UserBfield.EntityBicite.LocalTargetFieldName];
            historyData[historyBentitySpec.ClientKeyBfield.EntityFieldName] = data[bentitySpec.ClientKeyBfield.EntityFieldName];
            historyData[historyBentitySpec.AppendixKeyBfield.EntityFieldName] = data[bentitySpec.AppendixKeyBfield.EntityFieldName];

            historyData[historyBentitySpec.IsAuthenticatedBfield.EntityFieldName] = data[bentitySpec.IsAuthenticatedBfield.EntityFieldName];

            historyData[historyBentitySpec.LoginNameBfield.EntityFieldName] = data[bentitySpec.LoginNameBfield.EntityFieldName];
            historyData[historyBentitySpec.ReasonBfield.EntityFieldName] = reasonString;
            historyData[historyBentitySpec.IpBfield.EntityFieldName] = data[bentitySpec.IpBfield.EntityFieldName];
            historyData[historyBentitySpec.IsLocalBfield.EntityFieldName] = data[bentitySpec.IsLocalBfield.EntityFieldName];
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

            WriteLogoutAudit(runningContext, data, reasonString);
        }

        #endregion

        /// <summary>
        /// 获取缓存
        /// </summary>
        /// <returns></returns>
        internal IdentityCache GetCache()
        {
            return cache;
        }

        /// <summary>
        /// 获取当前保存限时
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private static DateTime GetCurrentSavingTime(IRunningContext runningContext)
        {
            return runningContext.StartingTime.AddSeconds(AuthenticationConfiguration.GetCurrent(runningContext.Kernel).SessionSaveIntervalSec);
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

            Kernel kernel = runningContext.Kernel;
            ClientManager clientManager = ClientManager.GetInstance(kernel);
            // 设计时缓存
            try
            {
                cache = new IdentityCache(bentitySpec.Bentity.Entity.Sn, clientManager, Path.Combine(kernel.Properties.EraConfigDirectory, "Identity.db"));
            }
            catch (IOException)
            {
                // 文件被锁，改用另一个文件名，避开被锁的文件
                try
                {
                    cache = new IdentityCache(bentitySpec.Bentity.Entity.Sn, clientManager, Path.Combine(kernel.Properties.EraConfigDirectory, $"Identity_{Environment.ProcessId}.db"));
                }
                catch (IOException)
                {
                    cache = new IdentityCache(bentitySpec.Bentity.Entity.Sn, clientManager, Path.Combine(kernel.Properties.EraConfigDirectory, $"Identity_{Environment.ProcessId}_{DateTimeUtil.GetTicksFromBirthday()}.db"));
                }
            }
        }
    }
}