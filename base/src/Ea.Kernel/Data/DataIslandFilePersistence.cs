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

using LiteDB;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DataIslandFilePersistence : IDataIslandPersistence, IDisposable
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        readonly LiteDatabase database;
        readonly ILiteCollection<DataIslandEntity> collection;
        // 优化：加“节流”逻辑，1分钟内仅执行一次清理
        private static DateTime _lastCleanTime = DateTime.MinValue;
        private static readonly object _cleanLock = new object();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        public DataIslandFilePersistence(string filePath)
        {
            var connectionString = new ConnectionString
            {
                Filename = filePath, // 数据库路径
                InitialSize = 100 * 1024 * 1024 // 预分配100MB文件，避免频繁扩容
            };

            database = new LiteDatabase(connectionString);

            collection = database.GetCollection<DataIslandEntity>("Items");
            // 创建索引（提升查询/写入性能）
            collection.EnsureIndex(x => x.Id); // 主键索引（必加）
            collection.EnsureIndex(x => x.UpdateTime); // 过期清理索引
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expireDays"></param>
        /// <returns></returns>
        public async Task CleanExpiredDataAsync(int expireDays = 7)
        {
            lock (_cleanLock)
            {
                // 1分钟内已执行过，直接返回
                if (DateTime.Now - _lastCleanTime < TimeSpan.FromMinutes(1))
                {
                    return;
                }
                _lastCleanTime = DateTime.Now;
            }

            DateTime limit = DateTime.UtcNow.AddDays(-expireDays);
            await Task.Run(() =>
            {
                // 删除7天前的过期数据
                collection.DeleteMany(x => x.UpdateTime < limit);
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="days"></param>
        /// <returns></returns>
        public string Inspect(int days)
        {
            StringBuilder builder = new StringBuilder();

            DateTime limit = DateTime.UtcNow.AddDays(-days);
            var entities = collection.Query()
                .Where(x => x.UpdateTime >= limit)
                .OrderByDescending(x => x.UpdateTime)
                .Limit(100)
                .ToList();
            foreach (DataIslandEntity entity in entities)
            {
                builder.AppendLine($"{entity.Id} {entity.UpdateTime}");
            }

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
                // 同步等待异步操作完成（无死锁风险：LiteDB操作无同步上下文依赖）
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
        public async Task<IDataIsland?> TryGetAsync([DisallowNull] IRunningContext runningContext, Comb id, CancellationToken cancellationToken = default)
#pragma warning restore CS8632 // 只能在 "#nullable" 注释上下文内的代码中使用可为 null 的引用类型的注释。
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(id), id);

            string idString = id.ToString();
            var entity = await Task.Run(() => collection.FindById(idString)).ConfigureAwait(false);
            byte[] bytes = entity?.Data;

            if (bytes == null)
            {
                return null;
            }

            IDataIsland dataIsland = (IDataIsland)Util.Deserialize(typeof(DataIsland), bytes);
            return dataIsland;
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
        public async Task SaveAsync([DisallowNull] IRunningContext runningContext, IDataIsland dataIsland)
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
                    await Task.Run(() =>
                    {
                        // Upsert：存在则更新，不存在则插入（原子操作）
                        collection.Upsert(new DataIslandEntity
                        {
                            Id = actualDataIsland.Id.ToString(),
                            Data = bytes,
                            UpdateTime = DateTime.UtcNow
                        });
                    }).ConfigureAwait(false);

                    // 定期清理过期数据
                    _ = CleanExpiredDataAsync();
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
        }

        /// <summary>
        /// 
        /// </summary>
        public class DataIslandEntity
        {
            /// <summary>
            /// 主键
            /// </summary>
            [BsonId]
            public string Id { get; set; }

            /// <summary>
            /// 序列化后的二进制数据
            /// </summary>
            public byte[] Data { get; set; } = Array.Empty<byte>();

            /// <summary>
            /// 更新时间
            /// </summary>
            public DateTime UpdateTime { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            database?.Dispose();
        }
    }
}