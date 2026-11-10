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
using Ea.Sqlite;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Authentication;

/// <summary>
/// 会话缓存（基于 SQLite 的键值存储）
/// </summary>
internal sealed class IdentityCache: IDisposable
{
    private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

    /// <summary>
    /// 查询列（顺序与 <see cref="ReadEntity"/> 严格对应）
    /// </summary>
    private const string SelectColumns = @"Id, LoginableKey, UserKey, ClientKey, AppendixKey, IsAuthenticated, LoginName,
    ActiveAt, ActiveAtOffset, IsOffline, ValidTime, ValidTimeOffset, IsChanged, SavingTime, SavingTimeOffset";

    private const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS Data (
    Id               BLOB    NOT NULL PRIMARY KEY,
    LoginableKey     BLOB,
    UserKey          BLOB,
    ClientKey        TEXT,
    AppendixKey      TEXT,
    IsAuthenticated  INTEGER NOT NULL,
    LoginName        TEXT,
    ActiveAt         INTEGER NOT NULL,
    ActiveAtOffset   INTEGER NOT NULL,
    IsOffline        INTEGER NOT NULL,
    ValidTime        INTEGER NOT NULL,
    ValidTimeOffset  INTEGER NOT NULL,
    IsChanged        INTEGER NOT NULL,
    SavingTime       INTEGER NOT NULL,
    SavingTimeOffset INTEGER NOT NULL
);";

    // 组合键索引（与原 LiteDB 一致：非唯一索引，重复键组合仍可写入）
    private const string CreateKeysIndexSql = "CREATE INDEX IF NOT EXISTS IX_Data_Keys ON Data(LoginableKey, UserKey, ClientKey, AppendixKey);";

    private const string CreateActiveAtIndexSql = "CREATE INDEX IF NOT EXISTS IX_Data_ActiveAt ON Data(ActiveAt);";

    private const string CreateValidTimeIndexSql = "CREATE INDEX IF NOT EXISTS IX_Data_ValidTime ON Data(ValidTime);";

    private const string CreateSavingTimeIndexSql = "CREATE INDEX IF NOT EXISTS IX_Data_SavingTime ON Data(SavingTime);";

    readonly int identityEntitySn;
    readonly ClientManager clientManager;
    readonly SqliteCacheDatabase database;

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

        database = new SqliteCacheDatabase(filePath);

        // 建表/建索引只在构造时执行一次（原实现在每次读写前都调用 EnsureIndex）
        database.EnsureSchema(
            CreateTableSql,
            CreateKeysIndexSql,
            CreateActiveAtIndexSql,
            CreateValidTimeIndexSql,
            CreateSavingTimeIndexSql);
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
            IdentityEntity data = FindById(id.ToByteArray());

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

        IdentityEntity data = FindById(id.ToByteArray());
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
            IdentityEntity data = FindByKeys(loginableKey, userKey, clientKey, appendixKey);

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
    /// <param name="loginableKey"></param>
    /// <param name="userKey"></param>
    /// <param name="clientKey"></param>
    /// <param name="appendixKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    public Task<(Identity Identity, bool IsChanged, DateTimeOffset SavingTime)?> TryGetAsync(DataKey loginableKey, DataKey userKey, string clientKey, string appendixKey, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
    {
        IdentityEntity data = FindByKeys(loginableKey, userKey, clientKey, appendixKey);

        if (data == null)
        {
            return Task.FromResult<(Identity, bool, DateTimeOffset)?>(null);
        }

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
        ArgumentValidation.CheckNull(nameof(identity), identity);

        IdentityEntity entity = new IdentityEntity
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
        };

        // Upsert：存在则更新，不存在则插入（单条语句原子完成）
        database.Execute(connection => Upsert(connection, null, entity));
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
        ArgumentValidation.CheckEmpty(nameof(id), id);

        byte[] key = id.ToByteArray();
        database.Execute(connection => Delete(connection, null, key));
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
        return database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Data;";

            List<IdentityEntity> list = new List<IdentityEntity>();
            using SQLiteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(ReadEntity(reader));
            }

            return list;
        });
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

        long activeExpiryTicks = SqliteCacheDatabase.ToTicks(activeExpiryTime);
        long nowTicks = SqliteCacheDatabase.ToTicks(now);

        // 每次拉取一批，不带分页偏移（偏移大性能差，用条件过滤）
        // 原实现是 ActiveAt/ValidTime/SavingTime 三路查询的并集后截断；用 OR + LIMIT 等价，
        // 仅“截断时取到哪 N 条”可能与原来不同，不影响下方按实体自身条件分类的逻辑。
        List<IdentityEntity> batch = database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = $@"SELECT {SelectColumns} FROM Data
WHERE ActiveAt < @activeExpiryTime OR ValidTime < @now OR SavingTime < @now
LIMIT @batchSize;";
            SqliteCacheDatabase.AddParameter(command, "@activeExpiryTime", activeExpiryTicks);
            SqliteCacheDatabase.AddParameter(command, "@now", nowTicks);
            SqliteCacheDatabase.AddParameter(command, "@batchSize", batchSize);

            List<IdentityEntity> list = new List<IdentityEntity>();
            using SQLiteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                list.Add(ReadEntity(reader));
            }

            return list;
        });

        if (batch.Count == 0)
        {
            return;
        }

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

        // SQLite 事务批量变更
        try
        {
            database.ExecuteInTransaction((connection, transaction) =>
            {
                foreach (var item in toLogout)
                {
                    Delete(connection, transaction, item.Id);
                }

                foreach (var item in toInactive)
                {
                    Delete(connection, transaction, item.Id);
                }

                foreach (var item in toUpdate)
                {
                    Upsert(connection, transaction, item);
                }
            });
        }
        catch (Exception ex)
        {
            Logger.Warn("Fail to process identity cache, will retry on next polling.", ex);
            return; // 出错终止本轮轮询，下次定时重试
        }

        // 同步关系库
        SaveToDatabase(toLogout, toInactive, toUpdate);
    }

    /// <summary>
    /// 
    /// </summary>
    public void Dispose()
    {
        database?.Dispose();
    }

    #region 读写实现

    /// <summary>
    /// 按主键读取
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    private IdentityEntity FindById(byte[] id)
    {
        return database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = $"SELECT {SelectColumns} FROM Data WHERE Id = @id;";
            SqliteCacheDatabase.AddParameter(command, "@id", id);

            using SQLiteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadEntity(reader) : null;
        });
    }

    /// <summary>
    /// 按组合键读取（与原实现一致：取第一条）
    /// </summary>
    /// <param name="loginableKey"></param>
    /// <param name="userKey"></param>
    /// <param name="clientKey"></param>
    /// <param name="appendixKey"></param>
    /// <returns></returns>
    private IdentityEntity FindByKeys(DataKey loginableKey, DataKey userKey, string clientKey, string appendixKey)
    {
        byte[] loginableKeyBytes = loginableKey.ToByteArray();
        byte[] userKeyBytes = userKey.ToByteArray();
        clientKey = clientKey ?? string.Empty;
        appendixKey = appendixKey ?? string.Empty;

        return database.Execute(connection =>
        {
            using SQLiteCommand command = connection.CreateCommand();
            command.CommandText = $@"SELECT {SelectColumns} FROM Data
WHERE LoginableKey = @loginableKey AND UserKey = @userKey AND ClientKey = @clientKey AND AppendixKey = @appendixKey
LIMIT 1;";
            SqliteCacheDatabase.AddParameter(command, "@loginableKey", loginableKeyBytes);
            SqliteCacheDatabase.AddParameter(command, "@userKey", userKeyBytes);
            SqliteCacheDatabase.AddParameter(command, "@clientKey", clientKey);
            SqliteCacheDatabase.AddParameter(command, "@appendixKey", appendixKey);

            using SQLiteDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadEntity(reader) : null;
        });
    }

    /// <summary>
    /// 读取一行
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    private static IdentityEntity ReadEntity(SQLiteDataReader reader)
    {
        return new IdentityEntity
        {
            Id = reader.IsDBNull(0) ? null : (byte[]) reader.GetValue(0),
            LoginableKey = reader.IsDBNull(1) ? null : (byte[]) reader.GetValue(1),
            UserKey = reader.IsDBNull(2) ? null : (byte[]) reader.GetValue(2),
            ClientKey = reader.IsDBNull(3) ? null : reader.GetString(3),
            AppendixKey = reader.IsDBNull(4) ? null : reader.GetString(4),
            IsAuthenticated = reader.GetInt64(5) != 0,
            LoginName = reader.IsDBNull(6) ? null : reader.GetString(6),
            ActiveAt = SqliteCacheDatabase.FromAbsoluteTicks(reader.GetInt64(7), (int) reader.GetInt64(8)),
            IsOffline = reader.GetInt64(9) != 0,
            ValidTime = SqliteCacheDatabase.FromAbsoluteTicks(reader.GetInt64(10), (int) reader.GetInt64(11)),
            IsChanged = reader.GetInt64(12) != 0,
            SavingTime = SqliteCacheDatabase.FromAbsoluteTicks(reader.GetInt64(13), (int) reader.GetInt64(14)),
        };
    }

    /// <summary>
    /// 写入一行（存在则全字段更新）
    /// </summary>
    /// <param name="connection"></param>
    /// <param name="transaction"></param>
    /// <param name="entity"></param>
    private static void Upsert(SQLiteConnection connection, SQLiteTransaction transaction, IdentityEntity entity)
    {
        using SQLiteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = $@"INSERT INTO Data ({SelectColumns}) VALUES (
    @id, @loginableKey, @userKey, @clientKey, @appendixKey, @isAuthenticated, @loginName,
    @activeAt, @activeAtOffset, @isOffline, @validTime, @validTimeOffset, @isChanged, @savingTime, @savingTimeOffset)
ON CONFLICT(Id) DO UPDATE SET
    LoginableKey = excluded.LoginableKey,
    UserKey = excluded.UserKey,
    ClientKey = excluded.ClientKey,
    AppendixKey = excluded.AppendixKey,
    IsAuthenticated = excluded.IsAuthenticated,
    LoginName = excluded.LoginName,
    ActiveAt = excluded.ActiveAt,
    ActiveAtOffset = excluded.ActiveAtOffset,
    IsOffline = excluded.IsOffline,
    ValidTime = excluded.ValidTime,
    ValidTimeOffset = excluded.ValidTimeOffset,
    IsChanged = excluded.IsChanged,
    SavingTime = excluded.SavingTime,
    SavingTimeOffset = excluded.SavingTimeOffset;";

        AddEntityParameters(command, entity);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// 删除一行
    /// </summary>
    /// <param name="connection"></param>
    /// <param name="transaction"></param>
    /// <param name="id"></param>
    private static void Delete(SQLiteConnection connection, SQLiteTransaction transaction, byte[] id)
    {
        using SQLiteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "DELETE FROM Data WHERE Id = @id;";
        SqliteCacheDatabase.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// 填充实体参数（顺序与 <see cref="SelectColumns"/> 对应）
    /// </summary>
    /// <param name="command"></param>
    /// <param name="entity"></param>
    private static void AddEntityParameters(SQLiteCommand command, IdentityEntity entity)
    {
        SqliteCacheDatabase.AddParameter(command, "@id", entity.Id);
        SqliteCacheDatabase.AddParameter(command, "@loginableKey", entity.LoginableKey);
        SqliteCacheDatabase.AddParameter(command, "@userKey", entity.UserKey);
        SqliteCacheDatabase.AddParameter(command, "@clientKey", entity.ClientKey);
        SqliteCacheDatabase.AddParameter(command, "@appendixKey", entity.AppendixKey);
        SqliteCacheDatabase.AddParameter(command, "@isAuthenticated", entity.IsAuthenticated ? 1 : 0);
        SqliteCacheDatabase.AddParameter(command, "@loginName", entity.LoginName);
        SqliteCacheDatabase.AddParameter(command, "@activeAt", SqliteCacheDatabase.ToAbsoluteTicks(entity.ActiveAt));
        SqliteCacheDatabase.AddParameter(command, "@activeAtOffset", SqliteCacheDatabase.ToOffsetMinutes(entity.ActiveAt));
        SqliteCacheDatabase.AddParameter(command, "@isOffline", entity.IsOffline ? 1 : 0);
        SqliteCacheDatabase.AddParameter(command, "@validTime", SqliteCacheDatabase.ToAbsoluteTicks(entity.ValidTime));
        SqliteCacheDatabase.AddParameter(command, "@validTimeOffset", SqliteCacheDatabase.ToOffsetMinutes(entity.ValidTime));
        SqliteCacheDatabase.AddParameter(command, "@isChanged", entity.IsChanged ? 1 : 0);
        SqliteCacheDatabase.AddParameter(command, "@savingTime", SqliteCacheDatabase.ToAbsoluteTicks(entity.SavingTime));
        SqliteCacheDatabase.AddParameter(command, "@savingTimeOffset", SqliteCacheDatabase.ToOffsetMinutes(entity.SavingTime));
    }

    #endregion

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

    #region IdentityEntity

    /// <summary>
    /// 单条约占610字节内存，1000条：0.64MB
    /// </summary>
    public class IdentityEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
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
