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
using System.Linq;
using Ea.Data.Driver;
using Ea.Data.Engine;
using Ea.Data.Properties;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class SchemaUtil
    {
        /// <summary>
        /// 创建表
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        public static void CreateTable(IRunningContext runningContext, Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entity), entity);

            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            AbstractDriver driver = entityConfigurator.DaoFactory.Driver;
            SchemaTable schemaTable = new SchemaTable(driver, entity);

            using (DaoImpl dao = (DaoImpl)entityConfigurator.DaoFactory.OpenDao(runningContext))
            {
                List<SqlString> sqlStrings = new List<SqlString>();
                sqlStrings.Add(schemaTable.BuildCreateSqlString(driver, null, false));
                ExecuteSqlStrings(dao, sqlStrings);
            }
        }

        /// <summary>
        /// 创建字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="field"></param>
        public static void CreateField(IRunningContext runningContext, string entityName, EntityField field)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckNull(nameof(field), field);

            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            AbstractDriver driver = entityConfigurator.DaoFactory.Driver;
            SchemaTable schemaTable = new SchemaTable(entityConfigurator.DaoFactoryImpl.GetPersister(entityName).TableName);

            SqlString[] sqlStrings = schemaTable.BuildAddColumnSqlStrings(driver, new SchemaColumn(driver, field), null);
            ExecuteSqlStrings(runningContext, entityConfigurator.DaoFactory, sqlStrings);
        }

        /// <summary>
        /// 确保创建字段，已有字段跳过
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="field"></param>
        public static void EnsureField(IRunningContext runningContext, string entityName, EntityField field)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckNull(nameof(field), field);

            DaoImpl daoImpl = (DaoImpl)runningContext.Actuator<IDao>();
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            AbstractDriver driver = daoImpl.Factory.Driver;
            SchemaTable schemaTable = new SchemaTable(entityConfigurator.DaoFactoryImpl.GetPersister(entityName).TableName);
            SchemaTable existedSchemaTable = driver.GetSchemaTable(daoImpl, schemaTable.Name);

            if (existedSchemaTable != null && existedSchemaTable.Columns.ContainsKey(field.Name))
            {
                // 字段已存在时，跳过
                return;
            }

            SqlString[] sqlStrings = schemaTable.BuildAddColumnSqlStrings(driver, new SchemaColumn(driver, field), null);
            ExecuteSqlStrings(runningContext, entityConfigurator.DaoFactory, sqlStrings);
        }


        /// <summary>
        /// 批量创建字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="fields"></param>
        public static void CreateFields(IRunningContext runningContext, string entityName, IEnumerable<EntityField> fields)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            ArgumentValidation.CheckNull(nameof(fields), fields);

            DaoImpl daoImpl = (DaoImpl)runningContext.Actuator<IDao>();
            AbstractDriver driver = daoImpl.Factory.Driver;
            SchemaTable schemaTable = new SchemaTable(daoImpl.GetEntityPersister(entityName).TableName);

            List<SqlString> sqlStrings = new List<SqlString>();
            foreach(EntityField field in fields)
            {
                sqlStrings.AddRange(schemaTable.BuildAddColumnSqlStrings(driver, new SchemaColumn(driver, field), null));
            }

            if (sqlStrings.Count > 0)
            {
                ExecuteSqlStrings(daoImpl, sqlStrings);
            }
        }

        /// <summary>
        /// 批量创建字段（按实体对象取表名，适用于暂存中的新表）
        /// </summary>
        /// <param name="runningContext">运行上下文</param>
        /// <param name="entity">实体（提供物理表名）</param>
        /// <param name="fields">待创建字段</param>
        public static void CreateFields(IRunningContext runningContext, Entity entity, IEnumerable<EntityField> fields)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entity), entity);
            ArgumentValidation.CheckNull(nameof(fields), fields);

            DaoImpl daoImpl = (DaoImpl)runningContext.Actuator<IDao>();
            AbstractDriver driver = daoImpl.Factory.Driver;
            SchemaTable schemaTable = new SchemaTable(entity.Name);
            SchemaTable actualSchemaTable = driver.GetSchemaTable(daoImpl, entity.Name);

            List<SqlString> sqlStrings = new List<SqlString>();
            foreach (EntityField field in fields)
            {
                if (actualSchemaTable != null && actualSchemaTable.Columns.ContainsKey(field.Name))
                {
                    // 列已存在时跳过，保证可对暂存中的新表做幂等补齐
                    continue;
                }
                sqlStrings.AddRange(schemaTable.BuildAddColumnSqlStrings(driver, new SchemaColumn(driver, field), null));
            }

            if (sqlStrings.Count > 0)
            {
                ExecuteSqlStrings(daoImpl, sqlStrings);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        public static void DeleteTable(IRunningContext runningContext, Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entity), entity);

            DaoImpl dao = (DaoImpl)runningContext.Actuator<IDao>();
            DaoFactoryImpl daoFactory = (DaoFactoryImpl)dao.EntityConfigurator.DaoFactory;
            if (daoFactory.TryGetPersister(entity.Name, out var _))
            {
                AbstractDriver driver = daoFactory.Driver;
                ExecuteSqlStrings((DaoImpl)dao, new SqlString[] { driver.BuildDropTableSqlString(entity.Name, null) });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityField"></param>
        public static void DeleteField(IRunningContext runningContext, EntityField entityField)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityField), entityField);

            DaoImpl daoImpl = (DaoImpl)runningContext.Actuator<IDao>();
            AbstractDriver driver = daoImpl.Factory.Driver;

            // 不支持删除列的数据库（如 SQLite）必须明确拒绝：
            // 架构同步路径会改走「重建表」的方式（见 SchemaTableDifference），而删字段命令没有这条退路。
            EnsureSupportDropColumn(driver);

            SchemaTable schemaTable = new SchemaTable(entityField.Parent.Name);

            ExecuteSqlStrings(daoImpl, new SqlString[] { schemaTable.BuildDropColumnSqlString(driver, new SchemaColumn(driver, entityField), null) });
        }

        /// <summary>
        /// 校验数据库驱动是否支持删除列，不支持时抛出语义明确的异常
        /// </summary>
        /// <param name="driver"></param>
        /// <exception cref="NotSupportedException"></exception>
        internal static void EnsureSupportDropColumn(AbstractDriver driver)
        {
            ArgumentValidation.CheckNull(nameof(driver), driver);

            if (!driver.IsSupportDropColumn)
            {
                throw new NotSupportedException(String.Format("当前的数据库（{0}）不支持删除字段。", driver.DatabaseType));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        public static void AddPrimaryKey(IRunningContext runningContext, Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entity), entity);

            DaoImpl daoImpl = (DaoImpl)runningContext.Actuator<IDao>();
            AbstractDriver driver = daoImpl.EntityConfigurator.DaoFactory.Driver;
            ExecuteSqlStrings(daoImpl, new SqlString[] { driver.BuildAddPrimaryKeySqlString(entity.Name, entity.IdFieldName) });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        public static void DeletePrimaryKey(IRunningContext runningContext, Entity entity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entity), entity);

            DaoImpl daoImpl = (DaoImpl)runningContext.Actuator<IDao>();
            AbstractDriver driver = daoImpl.EntityConfigurator.DaoFactory.Driver;
            ExecuteSqlStrings(daoImpl, new SqlString[] { driver.BuildDropPrimaryKeySqlString(entity.Name) });
        }

        #region 私有帮助类 - SQL语句执行

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="daoFactory"></param>
        /// <param name="sqlStrings"></param>
        private static void ExecuteSqlStrings(IRunningContext runningContext, IDaoFactory daoFactory, IEnumerable<SqlString> sqlStrings)
        {
            List<IEnumerable<SqlString>> sqlStringsGroups = new();
            if (sqlStrings.Contains(SqlString.NextDao))
            {
                List<SqlString> buffer = new List<SqlString>();
                foreach(SqlString sqlString in sqlStrings)
                {
                    if (sqlString == SqlString.NextDao)
                    {
                        if (buffer.Count > 0)
                        {
                            sqlStringsGroups.Add(buffer.ToArray());
                            buffer = new List<SqlString>();
                        }
                    }
                    else
                    {
                        buffer.Add(sqlString);
                    }
                }

                if (buffer.Count > 0)
                {
                    sqlStringsGroups.Add(buffer);
                }
            }
            else
            {
                sqlStringsGroups.Add(sqlStrings);
            }

            foreach(IEnumerable<SqlString> group in sqlStringsGroups)
            {
                using (DaoImpl dao = (DaoImpl)daoFactory.OpenDao(runningContext))
                {
                    ExecuteSqlStrings(dao, group);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="sqlStrings"></param>
        private static void ExecuteSqlStrings(DaoImpl dao, IEnumerable<SqlString> sqlStrings)
        {
            foreach (SqlString sqlString in sqlStrings)
            {
                IDbCommand command = null;
                try
                {
                    command = dao.Batcher.PrepareCommand(String.Empty);
                    dao.Driver.PrepareCommand(command, sqlString);
                    command.CommandType = CommandType.Text;
                    dao.Batcher.ExecuteNonQuery(command);
                }
                catch (Exception ex)
                {
                    throw new QueryException(Formatter.String(Resources.Ex_Ea_Data_SchemaUtil_ExecuteSqlStrings_Error, sqlString), ex);
                }
                finally
                {
                    if (command != null)
                    {
                        dao.Batcher.CloseCommand(command);
                    }
                }
            }
        }

        #endregion
    }
}
