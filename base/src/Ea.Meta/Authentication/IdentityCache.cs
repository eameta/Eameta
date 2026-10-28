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

using Ea.Data;
using Ea.Expressive.SystemParameters;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Authentication;

/// <summary>
/// 
/// </summary>
internal sealed class IdentityCache: IDisposable
{
    readonly int identityEntitySn;
    readonly ClientManager clientManager;
    readonly LiteDatabase database;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="identityEntitySn"></param>
    /// <param name="clientManager"></param>
    /// <param name="filePath"></param>
    internal IdentityCache(int identityEntitySn, ClientManager clientManager, string filePath)
    {
        this.identityEntitySn = identityEntitySn;
        this.clientManager = clientManager;
        var connectionString = new ConnectionString
        {
            Filename = filePath, // 数据库路径
            InitialSize = 5 * 1024 * 1024 // 预分配5MB文件，避免频繁扩容
        };

        database = new LiteDatabase(connectionString);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private ILiteCollection<IdentityEntity> GetCollection()
    {
        var collection = database.GetCollection<IdentityEntity>("Data");

        // 组合唯一索引
        collection.EnsureIndex("luca", x => new
        {
            x.LoginableKey,
            x.UserKey,
            x.ClientKey,
            x.AppendixKey
        });

        // 最近活动时间
        collection.EnsureIndex(x => x.ActiveAt);
        collection.EnsureIndex(x => x.ValidTime);
        collection.EnsureIndex(x => x.SavingTime);

        return collection;
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="id"></param>
    /// <param name="identityAndSavingTime"></param>
    /// <returns></returns>
    public bool TryGet(Comb id, out (Identity Identity, bool IsChanged, DateTimeOffset SavingTime)? identityAndSavingTime)
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        try
        {
            var collection = GetCollection();
            var data = collection.FindById(id.ToByteArray());

            if (data == null)
            {
                identityAndSavingTime = null;
                return false;
            }

            identityAndSavingTime = (ToIdentity(data), data.IsChanged, data.SavingTime);
            return true;
        }
        catch (Exception)
        {
            // 兼容原逻辑，返回null+false
            identityAndSavingTime = null;
            return false;
        }
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    public Task<(Identity Identity, bool IsChanged, DateTimeOffset SavingTime)?> TryGetAsync(Comb id, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        ArgumentValidation.CheckEmpty(nameof(id), id);

        var collection = GetCollection();
        var data = collection.FindById(id.ToByteArray());
        (Identity, bool, DateTimeOffset)? result = data == null ? null : (ToIdentity(data), data.IsChanged, data.SavingTime);
        return Task.FromResult(result);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="identityEntity"></param>
    /// <returns></returns>
    internal Identity ToIdentity(IdentityEntity identityEntity)
    {
        DataKey key = new DataKey(identityEntitySn, Comb.FromByteArray(identityEntity.Id));
        DataKey loginableKey = DataKey.FromByteArray(identityEntity.LoginableKey);
        DataKey userKey = DataKey.FromByteArray(identityEntity.UserKey);
        IClient client = clientManager.Get(identityEntity.ClientKey);
        return new Identity(key, loginableKey, userKey, client, identityEntity.AppendixKey, identityEntity.IsAuthenticated)
        {
            ActiveAt = identityEntity.ActiveAt,
            ValidTime = identityEntity.ValidTime,
        };
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="loginableKey"></param>
    /// <param name="userKey"></param>
    /// <param name="clientKey"></param>
    /// <param name="appendixKey"></param>
    /// <param name="identityAndSavingTime"></param>
    /// <returns></returns>
    public bool TryGet(DataKey loginableKey, DataKey userKey, string clientKey, string appendixKey, out (Identity Identity, bool IsChanged, DateTimeOffset SavingTime)? identityAndSavingTime)
    {
        try
        {
            byte[] loginableKeyBytes = loginableKey.ToByteArray();
            byte[] userKeyBytes = userKey.ToByteArray();
            clientKey = clientKey ?? string.Empty;
            appendixKey = appendixKey ?? string.Empty;

            var collection = GetCollection();
            var list = collection.Query()
                .Where(x => x.LoginableKey == loginableKeyBytes && x.UserKey == userKeyBytes && x.ClientKey == clientKey && x.AppendixKey == appendixKey)
                .ToList();

            if (list == null || list.Count == 0)
            {
                identityAndSavingTime = null;
                return false;
            }

            var data = list[0];
            identityAndSavingTime = (ToIdentity(data), data.IsChanged, data.SavingTime);
            return true;
        }
        catch (Exception)
        {
            // 兼容原逻辑，返回null+false
            identityAndSavingTime = null;
            return false;
        }
    }

    /// <summary>
    /// 尝试获取
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    public Task<(Identity Identity, bool IsChanged, DateTimeOffset SavingTime)?> TryGetAsync(DataKey loginableKey, DataKey userKey, string clientKey, string appendixKey, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        byte[] loginableKeyBytes = loginableKey.ToByteArray();
        byte[] userKeyBytes = userKey.ToByteArray();
        clientKey = clientKey ?? string.Empty;
        appendixKey = appendixKey ?? string.Empty;

        var collection = GetCollection();
        var list = collection.Query()
            .Where(x => x.LoginableKey == loginableKeyBytes && x.UserKey == userKeyBytes && x.ClientKey == clientKey && x.AppendixKey == appendixKey)
            .ToList();

        if (list == null || list.Count == 0)
        {
            return Task.FromResult<(Identity, bool, DateTimeOffset)?>(null);
        }
        var data = list[0];
        return Task.FromResult<(Identity, bool, DateTimeOffset)?>((ToIdentity(data), data.IsChanged, data.SavingTime));
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="identity"></param>
    /// <param name="isChanged"></param>
    /// <param name="savingTime"></param>
    public void Save(Identity identity, bool isChanged, DateTimeOffset savingTime)
    {
        var collection = GetCollection();
        // Upsert：存在则更新，不存在则插入（原子操作）
        collection.Upsert(new IdentityEntity
        {
            Id = identity.Id.ToByteArray(),
            LoginableKey = identity.LoginableKey.ToByteArray(),
            UserKey = identity.UserKey.ToByteArray(),
            ClientKey = identity.Client.Key,
            AppendixKey = identity.AppendixKey,
            IsAuthenticated = identity.IsAuthenticated,
            ActiveAt = identity.ActiveAt,
            ValidTime = identity.ValidTime,
            IsChanged = isChanged,
            SavingTime = savingTime
        });
    }

    /// <summary>
    /// 保存
    /// </summary>
    /// <param name="identity"></param>
    /// <param name="isChanged"></param>
    /// <param name="savingTime"></param>
    public Task SaveAsync(Identity identity, bool isChanged, DateTime savingTime)
    {
        Save(identity, isChanged, savingTime);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="id"></param>
    public void Delete(Comb id)
    {
        var collection = GetCollection();
        // 删除
        collection.Delete(id.ToByteArray());
    }

    /// <summary>
    /// 删除
    /// </summary>
    /// <param name="id"></param>
    public Task DeleteAsync(Comb id)
    {
        Delete(id);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IEnumerable<IdentityEntity> FindAll()
    {
        var collection = GetCollection();
        return collection.FindAll();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="batchSize">批次</param>
    /// <param name="activeExpiryTime">不活动判断时限</param>
    /// <param name="now">当前时间</param>
    /// <param name="savingGapSecends">保存间隔秒数</param>
    public void Process(int batchSize, DateTime activeExpiryTime, DateTime now, int savingGapSecends)
    {
        batchSize = Math.Max(batchSize, 5000);
        savingGapSecends = Math.Max(savingGapSecends, 30);
        DateTime savingTime = now.AddSeconds(savingGapSecends);

        var collection = GetCollection();

        // 每次拉取一批，不带分页偏移（偏移大性能差，用条件过滤）
        var q1 = collection.Query().Where(x => x.ActiveAt < activeExpiryTime).ToEnumerable();
        var q2 = collection.Query().Where(x => x.ValidTime < now).ToEnumerable();
        var q3 = collection.Query().Where(x => x.SavingTime < now).ToEnumerable();
        var batch = q1.Union(q2).Union(q3)
                    .Take(batchSize)
                    .ToList();

        if (!batch.Any()) return;

        // 登出（即从数据库的会话表中删除）
        List<IdentityEntity> toLogout = new();
        // 从在线活动会话中删除
        List<IdentityEntity> toInactive = new();
        // 待更新会话
        List<IdentityEntity> toUpdate = new();

        foreach (var identityEntity in batch)
        {
            if (identityEntity.ValidTime < now)
            {
                // 登出
                toLogout.Add(identityEntity);
                if (identityEntity.ActiveAt < activeExpiryTime)
                {
                    // 同时也从在线活动会话中删除
                    toInactive.Add(identityEntity);
                }
            }
            else if (identityEntity.ActiveAt < activeExpiryTime)
            {
                // 从在线活动会话中删除
                toInactive.Add(identityEntity);
            }
            else if (identityEntity.SavingTime <= now)
            {
                if (!identityEntity.IsChanged || identityEntity.IsEmpty())
                {
                    // 忽略未变化数据和空数据
                    continue;
                }

                // 设置为未发生变化
                identityEntity.IsChanged = false;
                identityEntity.SavingTime = savingTime;
                toUpdate.Add(identityEntity);
            }
        }

        // LiteDB 事务批量变更
        database.BeginTrans();
        try
        {
            if (toLogout.Any())
            {
                foreach (var item in toLogout)
                {
                    collection.Delete(new BsonValue(item.Id));
                }
            }

            if (toInactive.Any())
            {
                foreach (var item in toInactive)
                {
                    collection.Delete(new BsonValue(item.Id));
                }
            }

            if (toUpdate.Any())
            {
                collection.Update(toUpdate);
            }

            database.Commit();
        }
        catch
        {
            database.Rollback();
            return; // 出错终止本轮轮询，下次定时重试
        }

        // 同步关系库
        SaveToDatabase(toLogout, toInactive, toUpdate);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="toLogout"></param>
    /// <param name="toInactive"></param>
    /// <param name="toUpdate"></param>
    /// <returns></returns>
    private void SaveToDatabase(List<IdentityEntity> toLogout, List<IdentityEntity> toInactive, List<IdentityEntity> toUpdate)
    {
        // 注销（从数据库删除）
        if (toLogout.Any())
        {
            foreach(IdentityEntity identityEntity in toLogout)
            {
                if (identityEntity.IsEmpty())
                {
                    continue;
                }

                Comb id = Comb.FromByteArray(identityEntity.Id);
                DeleteToDatabase(id);
            }
        }

        // 更新离线状态（从数据库更新）
        if (toInactive.Any())
        {
            foreach (IdentityEntity identityEntity in toInactive)
            {
                if (identityEntity.IsEmpty())
                {
                    continue;
                }

                Comb id = Comb.FromByteArray(identityEntity.Id);
                UpdateInactiveToDatabase(id);

            }
        }

        // 更新最新活动时间（从数据库更新）
        if (toUpdate.Any())
        {
            foreach(IdentityEntity identityEntity in toUpdate)
            {
                if (identityEntity.IsEmpty())
                {
                    continue;
                }

                Comb id = Comb.FromByteArray(identityEntity.Id);
                DateTimeOffset activeAt = identityEntity.ActiveAt;
                UpdateActiveAtToDatabase(id, activeAt);
                
            }
        }
    }

    #region 从数据库中删除

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private void DeleteToDatabase(Comb id)
    {
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            IdentityService service = (IdentityService)runningContext.Service<IIdentityService>();
            IdentityBentitySpec bentitySpec = BentitySpec.Get<IdentityBentitySpec>(runningContext);
            runningContext.Transact("注销过期会话", trc => DeleteToDatabase(trc, service, bentitySpec, id));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="bentitySpec"></param>
    /// <param name="id"></param>
    private void DeleteToDatabase(IRunningContext runningContext, IdentityService service, IdentityBentitySpec bentitySpec, Comb id)
    {
        Edata data;
        if (Inquiry.TryGet(runningContext, new DataKey(bentitySpec.Bentity.Entity.Sn, id), out data))
        {
            service.AddHistoryAndDeleteImpl(runningContext, data, LogoutReason.SessionTimeout, null);
        }
    }

    #endregion

    #region 从数据库中修改

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="activeAt"></param>
    /// <returns></returns>
    private void UpdateActiveAtToDatabase(Comb id, DateTimeOffset activeAt)
    {
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            IdentityService service = (IdentityService)runningContext.Service<IIdentityService>();
            IdentityBentitySpec bentitySpec = BentitySpec.Get<IdentityBentitySpec>(runningContext);
            runningContext.Transact("更新活动时间", trc => UpdateActiveAtToDatabase(trc, service, id, activeAt));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="service"></param>
    /// <param name="id"></param>
    /// <param name="activeAt"></param>
    private void UpdateActiveAtToDatabase(IRunningContext runningContext, IdentityService service, Comb id, DateTimeOffset activeAt)
    {
        service.SaveActiveAt(runningContext, id, activeAt);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private void UpdateInactiveToDatabase(Comb id)
    {
        using (IRunningContext runningContext = Kernel.CreateRunningContext())
        {
            IdentityService service = (IdentityService)runningContext.Service<IIdentityService>();
            IdentityBentitySpec bentitySpec = BentitySpec.Get<IdentityBentitySpec>(runningContext);
            runningContext.Transact("设置离线", trc => UpdateInactiveToDatabase(trc, service, id));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="service"></param>
    /// <param name="id"></param>
    private void UpdateInactiveToDatabase(IRunningContext runningContext, IdentityService service, Comb id)
    {
        service.SaveInactive(runningContext, id);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        database?.Dispose();
    }

    #region IdentityEntity

    /// <summary>
    /// 单条约占610字节内存，1000条：0.64MB
    /// </summary>
    public class IdentityEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public byte[] Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public byte[] LoginableKey { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public byte[] UserKey { get; set; }

        /// <summary>
        /// 判断是否为空数据（存储空数据是为了避免重复查询数据库）
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty()
        {
            return DataKey.FromByteArray(LoginableKey).IsEmpty
                && DataKey.FromByteArray(UserKey).IsEmpty;
        }

        /// <summary>
        /// 客户端
        /// </summary>
        public string ClientKey { get; set; }

        /// <summary>
        /// 补充键
        /// </summary>
        public string AppendixKey { get; set; }

        /// <summary>
        /// 已身份认证
        /// </summary>
        public bool IsAuthenticated { get; set; }

        /// <summary>
        /// 登录名
        /// </summary>
        public string LoginName { get; set; }

        /// <summary>
        /// 活动时间
        /// </summary>
        public DateTimeOffset ActiveAt { get; set; }

        /// <summary>
        /// 离线
        /// </summary>
        public bool IsOffline { get; set; }

        /// <summary>
        /// 有效时间限（过时失效）
        /// </summary>
        public DateTimeOffset ValidTime { get; set; }

        /// <summary>
        /// 是否已发生变化
        /// </summary>
        public bool IsChanged { get; set; }

        /// <summary>
        /// 持久化保存时间限（过时需要执行持久化保存）
        /// </summary>
        public DateTimeOffset SavingTime { get; set; }
    }

    #endregion
}
