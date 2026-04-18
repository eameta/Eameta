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
using System.Data;
using System.Data.SQLite;
using System.IO;
using Ea.Data.Engine;
using Ea.Security;

namespace Ea.Data
{
    /// <summary>
    /// 使用SQLite的数据持久化器基类
    /// </summary>
    public abstract class SqlitePersistence
    {
        private readonly EntityConfigurator configurator;
        private readonly DataConfigurationSection configurationSection;
        // 连接，仅内存数据库方式下有效，因为内存数据库必须确保一直持有连接
        private readonly IDbConnection connection;

        #region 静态帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="binaryGuid"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string BuildConnectionString(bool binaryGuid, string filePath)
        {
            return string.IsNullOrEmpty(filePath)
                ? String.Format("Data Source=:memory:;Cache Size=5000;Synchronous=0;Journal Mode=WAL;BinaryGUID={0}", binaryGuid ? 1 : 0)
                : String.Format("Data Source={0};Cache Size=5000;Synchronous=0;Journal Mode=WAL;BinaryGUID={1}", filePath, binaryGuid ? 1 : 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static IDbConnection CreateConnection()
        {
            return SQLiteFactory.Instance.CreateConnection();
        }

        #endregion

        /// <summary>
        /// 使用Sqlite的数据持久化器
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entities"></param>
        /// <param name="enableCache"></param>
        /// <param name="binaryGuid"></param>
        /// <param name="filePath"></param>
        protected SqlitePersistence(IRunningContext runningContext, ICollection<Entity> entities, bool enableCache, bool binaryGuid, string filePath)
        {
            string connectionString = BuildConnectionString(binaryGuid, filePath);
            if (filePath == null)
            {
                // 按内存数据库方式处理
                // 缺省的自动同步架构方法都是新建连接来进行架构同步，然而内存数据库必须确保一直持有连接，
                // 所以内存数据库不能采用自动同步架构的方式，否则架构仅仅同步到自动新建的连接上。
                configurationSection = new DataConfigurationSection(DatabaseType.Sqlite, DatabaseConnectionString.CreatePlain(connectionString));
                configurator = new EntityConfigurator(runningContext, configurationSection, entities, enableCache, false);
                connection = configurator.DaoFactory.OpenConnection();
                configurator.SynchronizeSchema(runningContext, connection, true);
            }
            else
            {
                configurationSection = new DataConfigurationSection(DatabaseType.Sqlite, DatabaseConnectionString.CreatePlain(connectionString));
                configurator = new EntityConfigurator(runningContext, configurationSection, entities, enableCache, false);
                if (!File.Exists(filePath))
                {
                    // 文件不存在时，需要新创建文件，并同步架构。
                    // 这里采用复制文件的方式处理，更为高效
                    string schemaHash = GetSchemaHash(runningContext.Kernel, entities);
                    CreateFile(runningContext, entities, binaryGuid, filePath, schemaHash);
                }
                configurator.SynchronizeSchema(runningContext, null, true);
            }
        }

        /// <summary>
        /// 计算架构Hash值
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="entities"></param>
        /// <returns></returns>
        private static string GetSchemaHash(Kernel kernel, IEnumerable<Entity> entities)
        {
            Hasher hasher = new Hasher(HashType.Sha1);
            foreach(Entity entity in entities)
            {
                hasher.Write(XmlUtil.Serialize(kernel, entity));
            }
            return hasher.End().GetHash(BinaryFormatType.ZBase32);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entities"></param>
        /// <param name="binaryGuid"></param>
        /// <param name="filePath"></param>
        /// <param name="schemaHash"></param>
        private static void CreateFile(IRunningContext runningContext, IEnumerable<Entity> entities, bool binaryGuid, string filePath, string schemaHash)
        {
            string schemaFile = $"SQLiteTemplate_{schemaHash}";
            Kernel kernel = runningContext.Kernel;

            byte[] templateContent;
            if (!kernel.EraConfigCache.TryGet(schemaFile, out templateContent))
            {
                string tempFilePath = kernel.TempDir.GetFilePath();
                string connectionString = String.Format("Data Source={0};Cache Size=8000;Synchronous=0;BinaryGUID={1}", tempFilePath, binaryGuid ? 1 : 0);
                EntityConfigurator tempConfigurator = new EntityConfigurator(runningContext, new DataConfigurationSection(DatabaseType.Sqlite, DatabaseConnectionString.CreatePlain(connectionString)), entities, false, false);
                tempConfigurator.SynchronizeSchema(runningContext, null, true);
                templateContent = File.ReadAllBytes(tempFilePath);
            }

            File.WriteAllBytes(filePath, templateContent);
        }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="runningContext"></param>
		/// <returns></returns>
		public IDao OpenDao(IRunningContext runningContext)
		{
			ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
			return ((DaoFactoryImpl) configurator.DaoFactory).OpenDao(runningContext, connection);
		}
    }
}