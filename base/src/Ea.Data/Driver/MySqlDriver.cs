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

using Ea.Data.Engine;
using Ea.Data.Primitive;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Ea.Data.Driver
{
    /// <summary>
    /// MySql 数据库
    /// </summary>
    internal sealed class MySqlDriver : AbstractReflectionBasedDriver
    {
        #region 初始化MySql数据库类型

        /// <summary>
        /// 创建 <see cref="MySqlDriver"/> 对象的新实例。
        /// </summary>
        internal MySqlDriver(): base("MySql.Data", "MySql.Data.MySqlClient.MySqlConnection", "MySql.Data.MySqlClient.MySqlCommand")
        {
            RegisterType();
        }

        /// <summary>
        /// 
        /// </summary>
        private void RegisterType()
        {
            DbTypeRegistry.Register(DbType.Guid, new DriverDbType("binary", 16));

            DbTypeRegistry.Register(DbType.Boolean, new DriverDbType("tinyint", 1));
            DbTypeRegistry.Register(DbType.Byte, new DriverDbType("tinyint unsigned"));

            DbTypeRegistry.Register(DbType.Int16, new DriverDbType("smallint"));
            DbTypeRegistry.Register(DbType.Int32, new DriverDbType("int"));
            DbTypeRegistry.Register(DbType.Int64, new DriverDbType("bigint"));

            DbTypeRegistry.Register(DbType.Single, new DriverDbType("float"));
            DbTypeRegistry.Register(DbType.Double, new DriverDbType("double"));
            DbTypeRegistry.RegisterPrecisionBased(DbType.Decimal, new DriverDbType("decimal", 64, 29), 64);
            DbTypeRegistry.RegisterPrecisionBased(DbType.Currency, new DriverDbType("decimal", 64, 9), 64);

            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("varchar", StringType.UNDER_LOB_MAX), StringType.UNDER_LOB_MAX);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("text", true), 65535);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("mediumtext", true), 16777215);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("longtext", true), Int32.MaxValue);

            DbTypeRegistry.Register(DbType.Date, new DriverDbType("date"));
            DbTypeRegistry.Register(DbType.DateTime, new DriverDbType("datetime"));
            DbTypeRegistry.Register(DbType.Time, new DriverDbType("time"));

            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("tinyblob"), 127);
            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("blob", true), 65535);
            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("mediumblob", true), 16777215);
            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("longblob", true), Int32.MaxValue);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        protected override bool InnerIsLossless(DriverDbType from, DriverDbType to)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public override bool IsUniqueConstraintViolation(DbException ex)
        {
            if (!string.IsNullOrEmpty(ex.SqlState) && ex.SqlState.StartsWith("23"))
            {
                return true;
            }

            return false;
        }

        #region 获取数据库版本

        /// <summary>
        /// 获取数据库版本
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected override string QueryDbVersionStringImpl(IDao dao)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand("select version()");
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    return reader.GetString(0);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            throw new QueryException("Cannot query version.");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="versionString"></param>
        /// <returns></returns>
        protected override Version ParseDbVersionString(string versionString)
        {
            string[] parts = versionString.Split('-', ' ');
            if (parts.Length > 0)
            {
                return Version.Parse(parts[0].Trim());
            }
            throw new QueryException($"Fail to parse database version: {versionString}.");
        }

        #endregion

        #region 获取已有表架构

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override ICollection<SchemaTable> GetSchemaTables(IDao dao)
        {
            Dictionary<string, SchemaTable> dictionary = new Dictionary<string, SchemaTable>();

            Batcher batcher = ((DaoImpl)dao).Batcher;

            const string template = "SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE, COLUMN_TYPE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = '{0}' ORDER BY TABLE_NAME, ORDINAL_POSITION";

            IDbCommand command = batcher.PrepareCommand(String.Format(template, dao.Connection.Database));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string tableName = reader.GetString(reader.GetOrdinal("TABLE_NAME"));
                    if (IsSystemTable(tableName))
                    {
                        continue;
                    }

                    SchemaTable table;
                    if (dictionary.ContainsKey(tableName))
                    {
                        table = dictionary[tableName];
                    }
                    else
                    {
                        table = new SchemaTable(tableName);
                        dictionary.Add(tableName, table);
                    }

                    string columnName = reader.GetString(reader.GetOrdinal("COLUMN_NAME"));
                    string dataType = reader.GetString(reader.GetOrdinal("DATA_TYPE")).ToLower();
                    string columnType = reader.GetString(reader.GetOrdinal("COLUMN_TYPE")).ToLower();

                    ulong lengthLong = Convert.ToUInt64(DataTypes.NullSafeGet(Int64Type.Default, reader, "CHARACTER_MAXIMUM_LENGTH"));
                    int length = Convert.ToInt32(Math.Min(lengthLong, Convert.ToUInt64(Int32.MaxValue)));
                    byte precision = Convert.ToByte(DataTypes.NullSafeGet(Int64Type.Default, reader, "NUMERIC_PRECISION"));
                    byte scale = Convert.ToByte(DataTypes.NullSafeGet(Int64Type.Default, reader, "NUMERIC_SCALE"));

                    bool nullable = string.Equals(reader.GetString(reader.GetOrdinal("IS_NULLABLE")), "YES", StringComparison.InvariantCultureIgnoreCase);

                    // 处理bigint、int、smallint、tinyint，去掉不必要的精度描述
                    if (dataType.EndsWith("int")
                         || dataType == "real"
                         || dataType == "float"
                         || dataType == "datetime"
                         || dataType == "bit")
                    {
                        precision = 0;
                        scale = 0;
                    }

                    bool isBlob = DbTypeRegistry.IsBlob(dataType) || DbTypeRegistry.IsBlob(columnType);

                    DriverDbType driverDbType;
                    if (columnType == "tinyint(1)")
                    {
                        driverDbType = new DriverDbType(dataType, 1);
                    }
                    else
                    {
                        driverDbType = new DriverDbType(dataType, isBlob, length, precision, scale);
                    }

                    SchemaColumn column = new SchemaColumn(this, columnName, driverDbType);

                    column.IsNullable = nullable;
                    table.Columns.Add(column);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            FillPrimaryKeys(dao, dictionary);
            return dictionary.Values;
        }

        /// <summary>
        /// 从数据库中获取主键信息，并设置到表定义中
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dictionary"></param>
        private void FillPrimaryKeys(IDao dao, Dictionary<string, SchemaTable> dictionary)
        {
            const string sql = "SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE TABLE_CATALOG = '{0}' AND CONSTRAINT_NAME LIKE 'PK_%'";

            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand(String.Format(sql, dao.Connection.Database));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string tableName = reader.GetString(reader.GetOrdinal("TABLE_NAME"));
                    if (IsSystemTable(tableName))
                    {
                        continue;
                    }

                    SchemaTable table;
                    if (!dictionary.TryGetValue(tableName, out table))
                    {
                        continue;
                    }

                    string columnName = reader.GetString(reader.GetOrdinal("COLUMN_NAME"));
                    if (String.IsNullOrEmpty(table.KeyColumnName))
                    {
                        table.KeyColumnName = columnName;
                    }
                    else
                    {
                        throw new QueryException(String.Format("在数据表“{0}”上设置了多列主键（{1}、{2}）。", tableName, table.KeyColumnName, columnName));
                    }
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }
        }

        #endregion

        #region 数据库语法特征

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override object ToDbValue(Comb value)
        {
            return value.ToByteArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override Comb FromDbValue(object value)
        {
            return Comb.NewComb((byte[])value);
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsSupportUpdateFrom
        {
            get { return false; }
        }

        /// <summary>
        /// 引用标识开始符号
        /// </summary>
        /// <value></value>
        public override char OpenQuote
        {
            get { return '`'; }
        }

        /// <summary>
        /// 引用标识结束符号
        /// </summary>
        /// <value></value>
        public override char CloseQuote
        {
            get { return '`'; }
        }

        /// <summary>
        /// MySql 支持 'drop table if exists NAME' 语法。 
        /// </summary>
        /// <value></value>
        protected override bool SupportsIfExistsBeforeTableName
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsLimitByMax
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override DatabaseType DatabaseType
        {
            get { return DatabaseType.MySql; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pattern"></param>
        /// <returns></returns>
        public override string ProcessLikePattern(string pattern)
        {
            if (String.IsNullOrEmpty(pattern))
            {
                return pattern;
            }
            return pattern.Replace(@"\", @"\\");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="hasOffset"></param>
        /// <returns></returns>
        public override SqlString GetLimitSqlString(SqlString sqlString, bool hasOffset)
        {
            return base.GetLimitSqlString(sqlString, hasOffset);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="offset"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public override SqlString GetLimitSqlString(SqlString sqlString, int offset, int limit)
        {
            SqlStringBuilder pagingBuilder = new SqlStringBuilder();
            pagingBuilder.Add(sqlString);
            pagingBuilder.Add(" LIMIT ");
            pagingBuilder.Add(new SqlParameter("p1", Int32Type.Default));

            pagingBuilder.Add(", ");
            pagingBuilder.Add(new SqlParameter("p2", Int32Type.Default));

            return pagingBuilder.ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbDataParameter"></param>
        /// <param name="dataType"></param>
        protected override void ProcessDbDataParameter(IDbDataParameter dbDataParameter, DataType dataType)
        {
            if (dataType is CombType)
            {
                dbDataParameter.DbType = DbType.Binary;
                dbDataParameter.Size = 16;
                dbDataParameter.Precision = 0;
                dbDataParameter.Scale = 0;
            }
            else
            {
                base.ProcessDbDataParameter(dbDataParameter, dataType);
            }
        }

        #region 架构类

        /// <summary>
        /// 获取判断表是否存在的语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public override string GetExistsTableString(string tableName)
        {
            return String.Format("SELECT count(1) FROM information_schema.tables WHERE TABLE_NAME = '{0}' AND TABLE_TYPE='BASE TABLE';", tableName);
        }

        /// <summary>
        /// 获取判断字段是否存在的语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public override string GetExistsColumnString(string tableName, string columnName)
        {
            return String.Format("SELECT count(1) FROM information_schema.columns WHERE TABLE_NAME = '{0}' AND COLUMN_NAME='{1}'", tableName, columnName);
        }

        /// <summary>
        /// 获取更改表名称的语法
        /// </summary>
        /// <param name="tableName">名称</param>
        /// <param name="newTableName">新的名称</param>
        /// <returns></returns>
        public override SqlString BuildRenameTableSqlString(string tableName, string newTableName)
        {
            return new SqlString(String.Format("RENAME TABLE {0} TO {1}", tableName, newTableName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="destName"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public override string BuildRenameColumnSqlString(string tableName, string columnName, string destName, string dataType)
        {
            return String.Format("ALTER TABLE {0} CHANGE {1} {2} {3}", tableName, columnName, destName, dataType);
        }

        #region 创建表

        /// <summary>
        /// 
        /// </summary>
        protected override bool IsSupportCreateTableInlinePrimaryKey
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyName"></param>
        /// <param name="columns"></param>
        /// <returns></returns>
        protected override SqlString CreateUniqueInCreateTable(string keyName, IList<string> columns)
        {
            SqlStringBuilder builder = new SqlStringBuilder()
                .Add("UNIQUE KEY ").Add(QuoteName(keyName))
                .Add(" (");
            bool first = true;
            foreach(string column in columns)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }
                builder.Add(QuoteName(column));
            }
            return builder.Add(")").ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="defaultSchema"></param>
        /// <param name="includeDefaultConstraint"></param>
        /// <returns></returns>
        protected override SqlString BuildCreateTableSqlStringBeforeClosedParen(SchemaTable table, string defaultSchema, bool includeDefaultConstraint)
        {
            if (!String.IsNullOrEmpty(table.KeyColumnName))
            {
                return new SqlStringBuilder().Add(", PRIMARY KEY (").Add(new DbObjectName(this, table.KeyColumnName)).Add(")").ToSqlString();
            }
            else
            {
                return null;
            }
        }

        #endregion

        /// <summary>
        /// 生成建立默认值约束脚本
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override SqlString BuildCreateDefaultSqlString(string tableName, string columnName, string defaultValue)
        {
            return new SqlString(String.Format(" DEFAULT {0}", defaultValue));
        }

        /// <summary>
        /// 生成删除默认值脚本
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropDefaultSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            return new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(new DbObjectName(this, tableName)).Add(" ALTER COLUMN ").Add(new DbObjectName(this, column.Name)).Add(" DROP DEFAULT")
                .ToSqlString();
        }

        #endregion

        #endregion

        #region 唯一约束

        /// <summary>
        /// 删除约束
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="uniqueName"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropUniqueSqlString(string tableName, string uniqueName, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            builder.Add("ALTER TABLE ")
                .Add(QuoteName(tableName))
                .Add(" DROP INDEX ")
                .Add(new DbObjectName(this, uniqueName));
            return builder.ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="uniqueName"></param>
        /// <param name="columnNames"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildAddUniqueSqlString(string tableName, string uniqueName, IList<string> columnNames, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            builder.Add("CREATE UNIQUE INDEX ")
                .Add(new DbObjectName(this, uniqueName));
            builder.Add(" ON ")
                .Add(new DbObjectName(this, tableName))
                .Add(" (");

            bool first = true;
            foreach (string columnName in columnNames)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }
                builder.Add(new DbObjectName(this, columnName));
            }

            return builder.Add(")").ToSqlString();
        }

        #endregion

        #region 索引

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public override IList<string> GetIndexes(IDao dao, string entityName)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;

            IDbCommand command = batcher.PrepareCommand(string.Format("SHOW INDEX {0}", QuoteName(entityName)));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                List<string> results = new List<string>();

                while (reader.Read())
                {
                    string indexName = reader.GetString(reader.GetOrdinal("Key_name"));
                    results.Add(indexName);
                }

                return results;
            }
            catch (Exception ex)
            {
                throw new QueryException(string.Format("Read database indexes error: \"{0}\".", entityName), ex);
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }
        }

        /// <summary>
        /// 创建索引
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        protected override string BuildCreateIndexSqlString(IDao dao, EntityIndex entityIndex)
        {
            StringBuilder sqlBuilder = new StringBuilder("CREATE INDEX").Append(" ")
               .Append(QuoteName(entityIndex.PhysicalName))
               .Append(" ON ").Append(QuoteName(entityIndex.EntityName)).Append(" (");
            bool first = true;
            foreach (EntityIndexField indexField in entityIndex.Fields)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    sqlBuilder.Append(SqlString.CommaSpace);
                }

                sqlBuilder.Append(QuoteName(indexField.FieldName));
                if (indexField.IsDesc)
                {
                    sqlBuilder.Append(" DESC");
                }
            }

            // INCLUDE
            if (entityIndex.Includes != null && entityIndex.Includes.Length > 0)
            {
                foreach (string include in entityIndex.Includes)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        sqlBuilder.Append(SqlString.CommaSpace);
                    }
                    sqlBuilder.Append(QuoteName(include));
                }
            }

            sqlBuilder.Append(")");


            return sqlBuilder.ToString();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        protected override SqlString BuildDropAllIndexWithColumnSqlString(string table, SchemaColumn column, string defaultSchema)
        {
            throw new NotImplementedException();
        }

        #region 更改列类型

        /// <summary>
        /// 更改列类型
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="columnType"></param>
        /// <returns></returns>
        public override SqlString BuildAlterColumnTypeSqlString(string tableName, string columnName, DriverDbType columnType)
        {
            // ALTER TABLE 表名
            // MODIFY 列名 数据类型
            return new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(BuildTableNameSqlString(null, tableName)).Add(SqlString.WHITESPACE)
                .Add("ALTER COLUMN ").Add(new DbObjectName(this, columnName)).Add(SqlString.WHITESPACE)
                .Add(columnType.ToString())
                .ToSqlString();
        }

        #endregion

        #region 数据库维护

        /// <summary>
        /// 获取数据库名称
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override string GetDbName(IDao dao)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand("SELECT DATABASE()");
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    return reader.GetString(0);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            throw new QueryException("Cannot query version.");
        }

        /// <summary>
        /// 获取数据库大小
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override long GetDbSize(IDao dao)
        {
            string dbName = GetDbName(dao);

            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand($"SELECT SUM(data_length + index_length) FROM information_schema.TABLES WHERE table_schema=`{dbName}`");
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    return reader.GetInt64(0);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            throw new QueryException("Cannot query version.");
        }

        #endregion
    }
}