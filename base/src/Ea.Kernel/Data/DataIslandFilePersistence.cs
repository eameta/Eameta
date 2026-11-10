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

using Ea.Sqlite;
using System;
using System.Data.SQLite;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 基于 SQLite 的数据岛文件持久化
    /// </summary>
    internal sealed class DataIslandFilePersistence : IDataIslandPersistence, IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private const int ExpireDays = 7;
        private static readonly TimeSpan CleanInterval = TimeSpan.FromMinutes(30);

        private const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS Items (
    Id         TEXT    NOT NULL PRIMARY KEY,
    Data       BLOB,
    UpdateTime INTEGER NOT NULL
);";

        private const string CreateUpdateTimeIndexSql = "CREATE INDEX IF NOT EXISTS IX_Items_UpdateTime ON Items(UpdateTime);";

        private readonly SqliteCacheDatabase database;
        private readonly Timer cleanTimer;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        public DataIslandFilePersistence(string filePath)
        {
            database = new SqliteCacheDatabase(filePath);

            // 创建表及索引（主键索引由 PRIMARY KEY 覆盖）
            database.EnsureSchema(CreateTableSql, CreateUpdateTimeIndexSql);

            // 后台定时清理过期数据（替代原先每次 Save 触发的 fire-and-forget 清理）
            cleanTimer = new Timer(_ => CleanExpiredData(), null, CleanInterval, CleanInterval);
        }

        /// <summary>
        /// 清理过期数据（同步；由后台定时器触发，也可手动调用）
        /// </summary>
        /// <param name="expireDays"></param>
        public void CleanExpiredData(int expireDays = ExpireDays)
        {
            try
            {
                // 删除过期数据
                long limit = SqliteCacheDatabase.ToTicks(DateTime.UtcNow.AddDays(-expireDays));
                database.Execute(connection =>
                {
                    using SQLiteCommand command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM Items WHERE UpdateTime < @limit;";
                    SqliteCacheDatabase.AddParameter(command, "@limit", limit);
                    command.ExecuteNonQuery();
                });
            }
            catch (Exception)
            {
                // 后台清理失败不影响主流程
            }
        }

        /// <summary>
        /// 清理过期数据
        /// </summary>
        /// <param name="expireDays"></param>
        /// <returns></returns>
        public Task CleanExpiredDataAsync(int expireDays = ExpireDays)
        {
            CleanExpiredData(expireDays);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="days"></param>
        /// <returns></returns>
        public string Inspect(int days)
        {
            StringBuilder builder = new StringBuilder();

            long limit = SqliteCacheDatabase.ToTicks(DateTime.UtcNow.AddDays(-days));
            database.Execute(connection =>
            {
                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = @"SELECT Id, UpdateTime FROM Items
WHERE UpdateTime >= @limit
ORDER BY UpdateTime DESC
LIMIT 100;";
                SqliteCacheDatabase.AddParameter(command, "@limit", limit);

                using SQLiteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string id = reader.GetString(0);
                    DateTime updateTime = SqliteCacheDatabase.FromTicks(reader.GetInt64(1));
                    builder.AppendLine($"{id} {updateTime}");
                }
            });

            return builder.ToString();
        }

        /// <summary>
        /// 尝试获取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="dataIsland"></param>
        /// <returns></returns>
        public bool TryGet([DisallowNull] IRunningContext runningContext, Comb id, out IDataIsland dataIsland)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            try
            {
                // 同步等待异步操作完成（无死锁风险：SQLite 操作走池化短连接，不依赖同步上下文）
                IDataIsland? result = TryGetAsync(runningContext, id, CancellationToken.None).GetAwaiter().GetResult();

                dataIsland = result;
                return dataIsland != null;
            }
            catch (Exception)
            {
                // 兼容原逻辑，返回null+false
                dataIsland = null;
                return false;
            }
        }

        /// <summary>
        /// 尝试获取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
#pragma warning disable CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
        public Task<IDataIsland?> TryGetAsync([DisallowNull] IRunningContext runningContext, Comb id, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            string idString = id.ToString();
            byte[] bytes = FindData(idString);

            if (bytes == null)
            {
                return Task.FromResult((IDataIsland)null);
            }

            IDataIsland dataIsland = (IDataIsland)Util.Deserialize(typeof(DataIsland), bytes);
            return Task.FromResult(dataIsland);
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        public void Save([DisallowNull] IRunningContext runningContext, IDataIsland dataIsland)
        {
            Logger.Start($"Save {nameof(IDataIsland)} {dataIsland.Id}.", "Save DataIsland");
            try
            {
                SaveAsync(runningContext, dataIsland).GetAwaiter().GetResult();
            }
            finally
            {
                Logger.Stop();
            }
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        public Task SaveAsync([DisallowNull] IRunningContext runningContext, IDataIsland dataIsland)
        {
            Logger.Start($"Save {nameof(IDataIsland)} {dataIsland.Id}.", "Save DataIsland");
            try
            {
                IDataIsland actualDataIsland = dataIsland;
                while (actualDataIsland is IDataIslandTransaction)
                {
                    actualDataIsland = ((IDataIslandTransaction)actualDataIsland).Parent;
                }
                if (dataIsland != actualDataIsland)
                {
                    ((IDataIslandTransaction)dataIsland).MergeToRoot();
                }

                byte[] bytes;
                Logger.Start($"Binary Serialize {nameof(IDataIsland)} {actualDataIsland.Id}.", "Save DataIsland");
                try
                {
                    bytes = Util.Serialize(actualDataIsland);
                }
                finally
                {
                    Logger.Stop();
                }

                Logger.Start($"Write to file {nameof(IDataIsland)} {actualDataIsland.Id} {Formatter.MemorySize(bytes.Length)}.", "Save DataIsland");
                try
                {
                    string id = actualDataIsland.Id.ToString();
                    long updateTime = SqliteCacheDatabase.ToTicks(DateTime.UtcNow);
                    database.Execute(connection =>
                    {
                        using SQLiteCommand command = connection.CreateCommand();
                        // Upsert：存在则更新，不存在则插入（单条语句原子完成）
                        command.CommandText = @"INSERT INTO Items (Id, Data, UpdateTime) VALUES (@id, @data, @updateTime)
ON CONFLICT(Id) DO UPDATE SET Data = excluded.Data, UpdateTime = excluded.UpdateTime;";
                        SqliteCacheDatabase.AddParameter(command, "@id", id);
                        SqliteCacheDatabase.AddParameter(command, "@data", bytes);
                        SqliteCacheDatabase.AddParameter(command, "@updateTime", updateTime);
                        command.ExecuteNonQuery();
                    });
                }
                finally
                {
                    Logger.Stop();
                }
            }
            finally
            {
                Logger.Stop();
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 按主键读取序列化后的二进制数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private byte[] FindData(string id)
        {
            return database.Execute(connection =>
            {
                using SQLiteCommand command = connection.CreateCommand();
                command.CommandText = "SELECT Data FROM Items WHERE Id = @id;";
                SqliteCacheDatabase.AddParameter(command, "@id", id);
                return command.ExecuteScalar() as byte[];
            });
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            cleanTimer?.Dispose();
            database?.Dispose();
        }
    }
}
