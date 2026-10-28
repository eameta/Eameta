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
using System.Reflection;
using System.Text;
using Ea.Data.Engine;
using Ea.Data.Properties;
using Ea.Data.SqlCommand;

namespace Ea.Data.Schema
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SchemaDatabaseDifference
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly SchemaTableDifferenceCollection tables;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        internal SchemaDatabaseDifference(IDao dao): this(dao, dao.EntityConfigurator)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityConfigurator"></param>
        public SchemaDatabaseDifference(IDao dao, EntityConfigurator entityConfigurator)
        {
            DaoFactoryImpl daoFactory = entityConfigurator.DaoFactoryImpl;
            tables = new SchemaTableDifferenceCollection();

            // 读取数据库表的架构
            Dictionary<string, SchemaTable> acutalTables = new Dictionary<string, SchemaTable>();
            foreach (SchemaTable actualTable in daoFactory.Driver.GetSchemaTables(dao))
            {
                acutalTables.Add(actualTable.Name.ToLower(), actualTable);
            }

            // 逐一对比实体
            foreach (Entity entity in entityConfigurator.Entities)
            {
                if (entity.Type != EntityType.Table)
                {
                    continue;
                }

                EntityPersister entityPersister;
                if (!daoFactory.TryGetPersister(entity.Name, out entityPersister))
                {
                    // 尚未配置字段的实体，无持久化器
                    continue;
                }

                SchemaTable acutalTable;
                if (acutalTables.TryGetValue(entityPersister.TableName.ToLower(), out acutalTable))
                {
                    tables.Add(new SchemaTableDifference(daoFactory.Driver, acutalTable, entityPersister));
                }
                else
                {
                    tables.Add(new SchemaTableDifference(daoFactory.Driver, null, entityPersister));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public SchemaTableDifferenceCollection Tables
        {
            get { return tables; }
        }

        /// <summary>
        /// 同步架构
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="includeLoss">是否包含有损升级</param>
        internal void SynchronizeSchema(IDao dao, bool includeLoss)
        {
            StringBuilder sqlLogger = new StringBuilder();
            foreach (SchemaTableDifference table in tables)
            {
                if (!includeLoss && table.IsLoss())
                {
                    continue;
                }

                List<SqlString> sqlStrings = new List<SqlString>();

                if (Logger.IsInfoEnabled)
                {
                    sqlLogger.AppendLine(String.Format("## {0}({1}) schema synchronization ##", table.EntityName, table.TableName));
                }

                table.BuildSynchronizeSchemaSqls(dao, sqlStrings, sqlLogger);
                if (sqlStrings.Count <= 0)
                {
                    continue;
                }

                try
                {
                    ExecuteSqlStrings((DaoImpl) dao, sqlStrings, sqlLogger);
                    table.UpdatedSchema(includeLoss);
                }
                catch(Exception ex)
                {
                    Logger.Error(String.Format("Synchronization \"{0}({1})\" schema error.{2}{3}", table.EntityName, table.TableName, Environment.NewLine, sqlLogger), ex);
                    throw;
                }
            }

            // 正常情况记录
            Logger.Info(String.Format("Synchronization schema {0} tables success.{1}{2}", tables.Count, Environment.NewLine, sqlLogger));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="sqlStrings"></param>
        /// <param name="sqlLogger"></param>
        private static void ExecuteSqlStrings(DaoImpl dao, IEnumerable<SqlString> sqlStrings, StringBuilder sqlLogger)
        {
            foreach (SqlString sqlString in sqlStrings)
            {
                IDbCommand command = dao.Batcher.PrepareCommand(String.Empty);
                try
                {
                    ExecuteSqlString(dao, command, sqlString, sqlLogger);
                }
                finally
                {
                    dao.Batcher.CloseCommand(command);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="command"></param>
        /// <param name="sqlString"></param>
        /// <param name="sqlLogger"></param>
        private static void ExecuteSqlString(DaoImpl dao, IDbCommand command, SqlString sqlString, StringBuilder sqlLogger)
        {
            dao.Driver.PrepareCommand(command, sqlString);
            try
            {
                command.CommandType = CommandType.Text;
                sqlLogger.AppendLine(command.CommandText);
                dao.Batcher.ExecuteNonQuery(command);
            }
            catch (Exception ex)
            {
                throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_Schema_SchemaDatabaseDifference_ExecuteSqlStrings_Error, command.CommandText), ex);
            }
        }
    }
}