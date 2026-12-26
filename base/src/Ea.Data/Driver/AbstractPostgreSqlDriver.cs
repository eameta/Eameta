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
using Quartz.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Ea.Data.Driver
{
    /// <summary>
    /// PostgreSQL系列数据库基类
    /// </summary>
    abstract class AbstractPostgreSqlDriver : AbstractReflectionBasedDriver, Ea.Data.IDatabaseLockDriver
    {
        /// <summary>
        /// 使用 PostgreSQL/OpenGauss advisory lock 获取数据库级排他锁
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public Ea.Data.IDatabaseLockHandle TryAcquireDatabaseLock(IRunningContext runningContext, IDao dao, string resourceName, TimeSpan timeout)
        {
            return Ea.Data.DatabaseLockService.TryAcquirePostgreSql(runningContext, dao, resourceName, timeout);
        }

        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="driverAssemblyName"></param>
        /// <param name="connectionTypeName"></param>
        /// <param name="commandTypeName"></param>
        protected AbstractPostgreSqlDriver(string driverAssemblyName, string connectionTypeName, string commandTypeName)
            : base(driverAssemblyName, connectionTypeName, commandTypeName)
        {
            RegisterType();
        }

        /// <summary>
        /// 
        /// </summary>
        private void RegisterType()
        {
            DbTypeRegistry.Register(DbType.Guid, new DriverDbType("uuid"));

            DbTypeRegistry.Register(DbType.Boolean, new DriverDbType("boolean"));

            DbTypeRegistry.Register(DbType.Int16, new DriverDbType("smallint"));
            DbTypeRegistry.Register(DbType.Int32, new DriverDbType("integer"));
            DbTypeRegistry.Register(DbType.Int64, new DriverDbType("bigint"));

            DbTypeRegistry.Register(DbType.Single, new DriverDbType("real"));
            DbTypeRegistry.Register(DbType.Double, new DriverDbType("double precision"));
            DbTypeRegistry.RegisterPrecisionBased(DbType.Decimal, new DriverDbType("decimal", 64, 29), 64);
            DbTypeRegistry.RegisterPrecisionBased(DbType.Currency, new DriverDbType("decimal", 64, 9), 64);

            // 
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("varchar", StringType.UNDER_LOB_MAX), StringType.UNDER_LOB_MAX);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("character varying", StringType.UNDER_LOB_MAX), StringType.UNDER_LOB_MAX);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("text", true), Int32.MaxValue);

            // 
            DbTypeRegistry.Register(DbType.Date, new DriverDbType("date"));
            DbTypeRegistry.Register(DbType.DateTime, new DriverDbType("timestamp without time zone"));
            DbTypeRegistry.Register(DbType.DateTime2, new DriverDbType("timestamp without time zone"));
            DbTypeRegistry.Register(DbType.DateTimeOffset, new DriverDbType("timestamp with time zone"));
            DbTypeRegistry.Register(DbType.Time, new DriverDbType("time without time zone"));

            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("bytea", true), Int32.MaxValue);
        }

        /// <summary>
        /// 
        /// </summary>
        public override DatabaseType DatabaseType
        {
            get { return DatabaseType.PostgreSql; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        protected override bool InnerIsLossless(DriverDbType from, DriverDbType to)
        {
            if (from.Name == "smallint")
            {
                // 2字节
                if (to.Name == "smallint" || to.Name == "integer" || to.Name == "bigint" || to.Name == "real" || to.Name == "double precision")
                {
                    return true;
                }
                if (to.Name == "decimal" || to.Name == "numeric")
                {
                    // 最大值65536，共5位
                    return to.Precision - to.Scale >= 5;
                }
            }
            else if (from.Name == "integer")
            {
                if (to.Name == "integer" || to.Name == "bigint" || to.Name == "real" || to.Name == "double precision")
                {
                    return true;
                }
                if (to.Name == "decimal" || to.Name == "numeric")
                {
                    // 最大值4294967296，共10位
                    return to.Precision - to.Scale >= 10;
                }
            }
            else if (from.Name == "bigint")
            {
                if (to.Name == "bigint" || to.Name == "real" || to.Name == "double precision")
                {
                    return true;
                }
                if (to.Name == "decimal" || to.Name == "numeric")
                {
                    // 最大值18446744073709551616，共20位
                    return to.Precision - to.Scale >= 20;
                }
            }
            else if (from.Name == "real")
            {
                if (to.Name == "real" || to.Name == "double precision")
                {
                    return true;
                }
            }
            else if (from.Name == "double precision")
            {
                if (to.Name == "double precision")
                {
                    return true;
                }
            }
            else if (from.Name == "decimal" || from.Name == "numeric")
            {
                if (to.Name == "real" || to.Name == "double precision")
                {
                    return true;
                }
                if (to.Name == "decimal" || to.Name == "numeric")
                {
                    return to.Precision >= @from.Precision && to.Scale >= @from.Scale && (to.Precision - to.Scale) >= (@from.Precision - @from.Scale);
                }
                if (@from.Scale == 0)
                {
                    // 处理退化为整数的特殊情况
                    switch (to.Name)
                    {
                        case "smallint":
                            return @from.Precision < 5;
                        case "integer":
                            return @from.Precision < 10;
                        case "bigint":
                            return @from.Precision < 20;
                    }
                }
            }
            else if (from.Name == "varchar" || from.Name == "character varying")
            {
                if (to.Name == "text")
                {
                    return true;
                }
                if (to.Name == "varchar" || to.Name == "character varying")
                {
                    return @from.Length <= to.Length;
                }
            }
            else
            {
                return from.Name == to.Name;
            }

            return false;
        }

        #region Comb特殊处理（主要是作为主键的排序问题）

        /// <summary>
        /// 转换运行值为数据库存储用值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override object ToDbValue(Comb value)
        {
            byte[] bytes = value.ToByteArray();
            byte temp;
            // 0 - 3交换
            temp = bytes[0];
            bytes[0] = bytes[3];
            bytes[3] = temp;
            // 1 - 2交换
            temp = bytes[1];
            bytes[1] = bytes[2];
            bytes[2] = temp;
            // 4 - 5交换
            temp = bytes[4];
            bytes[4] = bytes[5];
            bytes[5] = temp;
            // 6 - 7交换
            temp = bytes[6];
            bytes[6] = bytes[7];
            bytes[7] = temp;
            return new Guid(bytes);
        }

        /// <summary>
        /// 转换数据库存储用值为运行值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override Comb FromDbValue(object value)
        {
            byte[] bytes = ((Guid)value).ToByteArray();
            byte temp;
            // 0 - 3交换
            temp = bytes[0];
            bytes[0] = bytes[3];
            bytes[3] = temp;
            // 1 - 2交换
            temp = bytes[1];
            bytes[1] = bytes[2];
            bytes[2] = temp;
            // 4 - 5交换
            temp = bytes[4];
            bytes[4] = bytes[5];
            bytes[5] = temp;
            // 6 - 7交换
            temp = bytes[6];
            bytes[6] = bytes[7];
            bytes[7] = temp;
            return Comb.NewComb(bytes);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string GetBooleanSql(bool value)
        {
            return value ? "True": "False";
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

        #region 获取随机排序语句

        /// <summary>
        /// 获取随机排序语句
        /// </summary>
        /// <returns></returns>
        public override SqlString GetRandomOrderSqlString()
        {
            return new SqlStringBuilder().Add("RANDOM()").ToSqlString();
        }

        #endregion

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

        /// <summary>
        /// 是否是死锁异常（40P01 表示 deadlock_detected）
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public override bool IsDeadlock(DbException ex)
        {
            // 驱动偶尔会把 PostgresException 包在外层异常里，因此沿异常链查找
            for (DbException current = ex; current != null; current = current.InnerException as DbException)
            {
                if (current.SqlState == "40P01")
                {
                    return true;
                }
            }
            return false;
        }

        #region 架构类

        /// <summary>
        /// 字符类型的长度是否指字节长度（否则是字符个数）
        /// </summary>
        /// <remarks>特殊处理部分postgresql对字符型字段的特殊处理，比如：openGauss的字符类型的长度是字节，而标准postgresql的长度是字符数。</remarks>
        protected virtual bool CharacterLengthIsByte
        {
            get => false;
        }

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

            const string template = "SELECT table_name, column_name, data_type, character_maximum_length, numeric_precision, numeric_scale, is_nullable FROM information_schema.columns WHERE table_schema = 'public' AND table_catalog = '{0}' ORDER BY table_name, ordinal_position";

            IDbCommand command = batcher.PrepareCommand(String.Format(template, dao.Connection.Database));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string tableName = reader.GetString(reader.GetOrdinal("table_name"));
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

                    string columnName = reader.GetString(reader.GetOrdinal("column_name"));
                    string dataType = reader.GetString(reader.GetOrdinal("data_type")).ToLower();

                    ulong lengthLong = Convert.ToUInt64(DataTypes.NullSafeGet(Int64Type.Default, reader, "character_maximum_length"));
                    int length = Convert.ToInt32(Math.Min(lengthLong, Convert.ToUInt64(Int32.MaxValue)));
                    byte precision = Convert.ToByte(DataTypes.NullSafeGet(Int64Type.Default, reader, "numeric_precision"));
                    byte scale = Convert.ToByte(DataTypes.NullSafeGet(Int64Type.Default, reader, "numeric_scale"));

                    bool nullable = string.Equals(reader.GetString(reader.GetOrdinal("is_nullable")), "YES", StringComparison.InvariantCultureIgnoreCase);

                    // 处理bigint、int、smallint、tinyint，去掉不必要的精度描述
                    if (dataType.EndsWith("int")
                         || dataType == "integer"
                         || dataType == "real"
                         || dataType == "float"
                         || dataType == "datetime"
                         || dataType == "bit")
                    {
                        precision = 0;
                        scale = 0;
                    }

                    bool isBlob = DbTypeRegistry.IsBlob(dataType);

                    DriverDbType driverDbType;
                    if (dataType == "tinyint(1)")
                    {
                        driverDbType = new DriverDbType(dataType, 1);
                    }
                    else
                    {
                        // 处理别名
                        if ("numeric".Equals(dataType, StringComparison.OrdinalIgnoreCase))
                        {
                            dataType = "decimal";
                        }
                        else if ("character varying".Equals(dataType, StringComparison.OrdinalIgnoreCase))
                        {
                            dataType = "varchar";
                        }
                        else if ("int".Equals(dataType, StringComparison.OrdinalIgnoreCase))
                        {
                            dataType = "integer";
                        }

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

            FillPrimaryKeysOrUniques(dao, dictionary);
            return dictionary.Values;
        }

        /// <summary>
        /// 从数据库中获取主键信息，并设置到表定义中
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dictionary"></param>
        private void FillPrimaryKeysOrUniques(IDao dao, Dictionary<string, SchemaTable> dictionary)
        {
            // 查询主键
            const string primaryKeySql = "SELECT table_name, column_name from information_schema.key_column_usage WHERE table_schema = 'public' AND table_catalog = '{0}' AND constraint_name LIKE '%\\_pkey'";

            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand(String.Format(primaryKeySql, dao.Connection.Database));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string tableName = reader.GetString(reader.GetOrdinal("table_name"));
                    SchemaTable table;
                    if (IsSystemTable(tableName) || !dictionary.TryGetValue(tableName, out table))
                    {
                        // 忽略系统表或非平台定义表
                        continue;
                    }

                    string columnName = reader.GetString(reader.GetOrdinal("column_name"));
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

            // 查询索引
            command = batcher.PrepareCommand("select * from pg_indexes");
            reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string tableName = reader.GetString(reader.GetOrdinal("tablename"));
                    SchemaTable table;
                    if (IsSystemTable(tableName) || !dictionary.TryGetValue(tableName, out table))
                    {
                        // 忽略系统表或非平台定义表
                        continue;
                    }

                    // 索引名
                    string indexName = reader.GetString(reader.GetOrdinal("indexname"));
                    if(string.IsNullOrEmpty(indexName) || indexName.EndsWith("_pkey", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // 索引内容
                    string indexDef = reader.GetString(reader.GetOrdinal("indexdef"));
                    if (indexDef.StartsWith("CREATE UNIQUE INDEX ", StringComparison.OrdinalIgnoreCase))
                    {
                        // 唯一索引
                        string memberColumnNamesString = indexDef.Substring(indexDef.IndexOf('(') + 1);
                        memberColumnNamesString = memberColumnNamesString.Substring(0, memberColumnNamesString.IndexOf(")"));
                        string[] memberColumnNames = CsvUtil.Split(memberColumnNamesString);
                        foreach(string columnName in memberColumnNames)
                        {
                            table.AddUniqueColumn(indexName, columnName);
                        }
                    }
                    else
                    {
                        // 普通索引
                    }
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public override SqlString BuildCreateDefaultSqlString(string tableName, string columnName, string defaultValue)
        {
            return new SqlString($" DEFAULT {defaultValue}");
        }

        #region 删除默认值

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
                .Add(@$"DO $$
BEGIN
  IF EXISTS (SELECT 1 FROM pg_attrdef 
             WHERE adrelid = '{BuildTableNameSqlString(defaultSchema, tableName)}'::regclass 
               AND adnum = (SELECT attnum FROM pg_attribute 
                            WHERE attname = '{new DbObjectName(this, column.Name)}' AND attrelid = '{BuildTableNameSqlString(defaultSchema, tableName)}'::regclass)) THEN
    ALTER TABLE {BuildTableNameSqlString(defaultSchema, tableName)} ALTER COLUMN {new DbObjectName(this, column.Name)} DROP DEFAULT;
  END IF;
END $$;")
                .ToSqlString();
        }

        #endregion

        #region 删除列

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        protected override SqlString BuildDropAllIndexWithColumnSqlString(string table, SchemaColumn column, string defaultSchema)
        {
            string sql = $@"DO $$
DECLARE
    v_table_name TEXT := '{table.Replace("'", "''")}';
    v_column_name TEXT := '{column.Name.Replace("'", "''")}';
    rec RECORD;
BEGIN
    -- 删除引用该列的索引
    FOR rec IN
        SELECT indexname
        FROM pg_indexes
        WHERE tablename = v_table_name
          AND schemaname = current_schema()
          AND indexdef LIKE '%' || v_column_name || '%';
    LOOP
        EXECUTE 'DROP INDEX IF EXISTS ' || quote_ident(rec.indexname) || ' CASCADE';
    END LOOP;

    -- 删除包含该列的唯一约束或主键
    FOR rec IN
        SELECT con.conname AS constraint_name
        FROM pg_constraint con
        JOIN pg_attribute att ON att.attrelid = con.conrelid
        JOIN pg_class cls ON cls.oid = con.conrelid
        JOIN pg_namespace nsp ON nsp.oid = cls.relnamespace
        WHERE cls.relname = v_table_name
          AND nsp.nspname = current_schema()
          AND con.contype IN ('u', 'p')
          AND att.attname = v_column_name
          AND att.attnum = ANY(con.conkey);
    LOOP
        EXECUTE 'ALTER TABLE ' || quote_ident(v_table_name) ||
                ' DROP CONSTRAINT IF EXISTS ' || quote_ident(rec.constraint_name) || ' CASCADE';
    END LOOP;
END $$;";
            return new SqlStringBuilder().Add(sql).ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropColumnSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            // 删除列（会自动删除默认值）
            builder.Add(@$"ALTER TABLE {BuildTableNameSqlString(defaultSchema, tableName)} DROP COLUMN IF EXISTS {new DbObjectName(this, column.Name)}");

            return builder.ToSqlString();
        }

        #endregion

        #region 变更列数据类型

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="columnType"></param>
        /// <returns></returns>
        public override SqlString BuildAlterColumnTypeSqlString(string tableName, string columnName, DriverDbType columnType, SchemaColumn actualColumn = null)
        {
            // PostgreSQL 的 ALTER COLUMN ... TYPE 只变更类型、自动保留 NOT NULL 与默认值，故无需使用 actualColumn。
            return new SqlStringBuilder()
                // ALTER TABLE 表名
                .Add("ALTER TABLE ").Add(BuildTableNameSqlString(null, tableName)).Add(SqlString.WHITESPACE)
                // ALTER COLUMN 列名
                .Add("ALTER COLUMN ").Add(new DbObjectName(this, columnName)).Add(SqlString.WHITESPACE)
                // TYPE 数据类型
                .Add("TYPE ").Add(columnType.ToString())
                .ToSqlString();
        }

        #endregion

        #region 新增列

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString[] BuildAddColumnSqlStrings(string tableName, SchemaColumn column, string defaultSchema)
        {
            List<SqlString> sqlStrings = new List<SqlString>();

            // ALTER TABLE 表名
            // ADD COLUMN 列名 数据类型
            SqlStringBuilder builder = new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(BuildTableNameSqlString(defaultSchema, tableName)).Add(SqlString.WHITESPACE)
                .Add(SqlStringOfAddColumn).Add(SqlString.WHITESPACE)
                .Add(new DbObjectName(this, column.Name)).Add(SqlString.WHITESPACE).Add(column.DriverDbType.ToString());

            bool isNullable = column.CheckNullable(this);

            if (isNullable)
            {
                builder.Add(SqlString.WHITESPACE).Add(SqlStringOfNullColumn);
                sqlStrings.Add(builder.ToSqlString());
            }
            else
            {
                // 带默认值的非空列
                builder.Add(BuildCreateDefaultSqlString(tableName, column.Name, DataTypes.ObjectToSql(column.DataType, column.DefaultValue)))
                    .Add(SqlString.WHITESPACE).Add(" NOT NULL");
                sqlStrings.Add(builder.ToSqlString());
            }

            return sqlStrings.ToArray();
        }

        #endregion

        #region 唯一约束

        /// <summary>
        /// 删除唯一约束
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="uniqueName"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropUniqueSqlString(string tableName, string uniqueName, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            builder.Add("DROP INDEX ")
                .Add(new DbObjectName(this, uniqueName));
            return builder.ToSqlString();
        }

        /// <summary>
        /// 增加唯一约束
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

            IDbCommand command = batcher.PrepareCommand($"SELECT indexname, indexdef FROM pg_indexes WHERE tablename = '{entityName}'");
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                List<string> results = new List<string>();

                while (reader.Read())
                {
                    string indexName = reader.GetString(reader.GetOrdinal("indexname")),
                           indexDescription = reader.GetString(reader.GetOrdinal("indexdef"));

                    if (indexDescription.Contains(" unique key ", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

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
            bool supportInclude = IsSupportIndexInclude(dao);

            StringBuilder sqlBuilder = new StringBuilder("CREATE INDEX").Append(" ")
               .Append(QuoteName(entityIndex.PhysicalName))
               .Append(" ON ").Append(QuoteName(entityIndex.EntityName)).Append(" USING btree (");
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
                if (IsSupportIndexColumnDirection)
                {
                    sqlBuilder.Append(SqlString.WHITESPACE)
                        .Append(indexField.IsDesc ? "DESC" : "ASC");
                }
            }
            if (supportInclude)
            {
                sqlBuilder.Append(")");

                // INCLUDE
                if (entityIndex.Includes != null && entityIndex.Includes.Length > 0)
                {
                    sqlBuilder.Append(" INCLUDE (");
                    first = true;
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
                    sqlBuilder.Append(")");
                }
            }
            else
            {
                // 不支持则把include子句一并加入到索引中
                if (entityIndex.Includes != null && entityIndex.Includes.Length > 0)
                {
                    // INCLUDE
                    foreach (string include in entityIndex.Includes)
                    {
                        sqlBuilder.Append(SqlString.CommaSpace)
                            .Append(QuoteName(include));
                    }
                }
                sqlBuilder.Append(")");
            }

            return sqlBuilder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual bool IsSupportIndexColumnDirection
        {
            get => false;
        }

        private static readonly Version version11 = new Version(11, 0);

        /// <summary>
        /// 索引是否支持Include子句
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected virtual bool IsSupportIndexInclude(IDao dao)
        {
            return GetDbVersion(dao) >= version11;
        }

        #endregion

        #endregion

        /// <summary>
        /// 引用标识开始符号
        /// </summary>
        /// <value></value>
        public override char OpenQuote
        {
            get { return '"'; }
        }

        /// <summary>
        /// 引用标识结束符号
        /// </summary>
        /// <value></value>
        public override char CloseQuote
        {
            get { return '"'; }
        }

        #region 分页 - Limit语句

        /// <summary>
        /// 是否支持 <c>LIMIT</c> 语法。
        /// </summary>
        /// <returns></returns>
        public override bool GetIsSupportLimit(IDao dao)
        { return true; }

        /// <summary>
        /// 是否支持 <c>OFFSET</c> 语法。
        /// </summary>
        public override bool GetIsSupportLimitOffset(IDao dao)
        {
            return true;
        }

        /// <summary>
        /// 在绑定 <c>LIMIT</c> 参数时是否使用 '相反' 的顺序
        /// </summary>
        /// <value></value>
        public override bool BindLimitParametersInReverseOrder
        {
            get { return true; }
        }

        /// <summary>
        /// </summary>
        /// <param name="querySqlString"></param>
        /// <param name="hasOffset"></param>
        /// <returns></returns>
        /// <remarks>拷贝自MySql</remarks>
        public override SqlString GetLimitSqlString(SqlString querySqlString, bool hasOffset)
        {
            SqlStringBuilder pagingBuilder = new SqlStringBuilder();
            pagingBuilder.Add(querySqlString);
            pagingBuilder.Add(" limit ");
            pagingBuilder.Add(new SqlParameter("p1", Int32Type.Default));

            if (hasOffset)
            {
                pagingBuilder.Add(" offset ");
                pagingBuilder.Add(new SqlParameter("p2", Int32Type.Default));
            }

            return pagingBuilder.ToSqlString();
        }

        #endregion

        /// <summary>
        /// 是否支持UPDATE...FROM...语法（PostgreSQL 不支持 UPDATE 后的目标表在 FROM 中重复）
        /// </summary>
        public override bool IsSupportUpdateFrom
        {
            get { return false; }
        }

        /// <summary>
        /// PostgreSQL 用 CTE 表达"带关联的批量更新"，语义与 SQL Server 的 UPDATE...FROM 等价
        /// </summary>
        public override bool IsSupportJoinedBatchUpdate
        {
            get { return true; }
        }

        /// <summary>
        /// CTE 内部需要显式的表别名引用（主键表达式要写成 alias.pk），因此不省略别名
        /// </summary>
        public override bool UpdateFromExpressionWithoutTableAlias
        {
            get { return false; }
        }

        /// <summary>
        /// 带关联的批量更新：把来源查询整体提成 CTE，再按主键关联更新。
        /// 目标表在外层只出现一次，避开 "table name specified more than once"。
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override SqlString BuildUpdateFromSqlString(UpdateFromContext context)
        {
            ArgumentValidation.CheckNull(nameof(context), context);

            if (context.FromPart == null)
            {
                // 无关联的简化更新，与改造前完全一致
                return base.BuildUpdateFromSqlString(context);
            }

            if (string.IsNullOrEmpty(context.KeyColumnName))
            {
                throw new QueryException(
                    "PostgreSQL 下带关联的批量更新要求目标表有主键（CTE 需要按主键把结果行映射回目标行）。"
                    + "表：" + context.TableName);
            }

            string tableAlias = string.IsNullOrEmpty(context.TableAlias) ? context.TableName : context.TableAlias;
            const string cteName = "__upd";

            SqlStringBuilder builder = new SqlStringBuilder();

            // WITH "__upd" ("c1", "c2", ..., "pk") AS (
            builder.Add("WITH ").Add(new DbObjectName(this, cteName)).Add(SqlString.WHITESPACE).Add(SqlString.OpenParen);
            foreach (UpdateFromColumn column in context.Columns)
            {
                builder.Add(new DbObjectName(this, column.ColumnName)).Add(SqlString.CommaSpace);
            }
            builder.Add(new DbObjectName(this, context.KeyColumnName));
            builder.Add(SqlString.ClosedParen).Add(" AS ").Add(SqlString.OpenParen);

            // SELECT <expr1>, <expr2>, "alias"."pk" <FROM/JOIN/WHERE>
            // 不能用 SELECT *：JOIN 下列名会重复，CTE 的列清单无法对齐
            builder.Add("SELECT ");
            foreach (UpdateFromColumn column in context.Columns)
            {
                builder.Add(column.Expression).Add(SqlString.CommaSpace);
            }
            builder.Add(new DbObjectName(this, tableAlias))
                .Add(SqlString.DOT)
                .Add(new DbObjectName(this, context.KeyColumnName));
            builder.Add(context.FromPart);
            builder.Add(SqlString.ClosedParen).Add(SqlString.WHITESPACE);

            // UPDATE "t" SET "c1" = "__upd"."c1", ... FROM "__upd" WHERE "t"."pk" = "__upd"."pk"
            builder.Add("UPDATE ").Add(new DbObjectName(this, context.TableName)).Add(" SET ");
            bool first = true;
            foreach (UpdateFromColumn column in context.Columns)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }

                builder.Add(new DbObjectName(this, column.ColumnName))
                    .Add(" = ")
                    .Add(new DbObjectName(this, cteName))
                    .Add(SqlString.DOT)
                    .Add(new DbObjectName(this, column.ColumnName));
            }

            builder.Add(" FROM ").Add(new DbObjectName(this, cteName))
                .Add(" WHERE ")
                .Add(new DbObjectName(this, context.TableName))
                .Add(SqlString.DOT)
                .Add(new DbObjectName(this, context.KeyColumnName))
                .Add(" = ")
                .Add(new DbObjectName(this, cteName))
                .Add(SqlString.DOT)
                .Add(new DbObjectName(this, context.KeyColumnName));

            if (context.ReturnFieldNames != null && context.ReturnFieldNames.Length > 0)
            {
                if (this.ReturningType != ReturningType.Returning)
                {
                    throw new NotSupportedException(
                        "PostgreSQL 的带关联批量更新只支持 RETURNING 形式的返回值。");
                }

                builder.Add(SqlString.WHITESPACE).Add("RETURNING ");
                first = true;
                foreach (string returnFieldName in context.ReturnFieldNames)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(SqlString.CommaSpace);
                    }

                    // 必须限定表名：UPDATE ... FROM "__upd" 时目标表与 CTE 都有同名列，
                    // 裸列名会触发 PG 的 42702（字段关联是不明确的）
                    builder.Add(new DbObjectName(this, context.TableName))
                        .Add(SqlString.DOT)
                        .Add(new DbObjectName(this, returnFieldName));
                }
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 临时表使用 CREATE TEMPORARY TABLE 关键字
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        protected override string GetCreateTableKeyword(SchemaTable table)
        {
            return table.IsTemporary ? "CREATE TEMPORARY TABLE" : base.GetCreateTableKeyword(table);
        }

        /// <summary>
        /// 临时表必须在事务结束时自动释放：ON COMMIT DROP 让表活到事务边界，
        /// 因此临时表的创建/写入/读取必须落在同一个事务内。
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        protected override SqlString BuildCreateTableSuffix(SchemaTable table)
        {
            return table.IsTemporary ? new SqlString(" ON COMMIT DROP") : null;
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool DeleteAliasIsSupport => false;
        /*
DELETE FROM tv_episodes
USING tv_episodes AS ed
LEFT OUTER JOIN DATA AS nd ON
   ed.file_name = nd.file_name AND
   ed.path = nd.path
WHERE
   tv_episodes.id = ed.id AND
   ed.cd_name = 'MediaLibraryDrive' AND nd.cd_name IS NULL;
         */

        #region 数据库维护

        #region 获取数据库版本

        /// <summary>
        /// 获取数据库版本
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected override string QueryDbVersionStringImpl(IDao dao)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand("show server_version");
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
            try
            {
                if (versionString.Contains('('))
                {
                    string[] parts = versionString.Split('(');
                    if (parts.Length == 2)
                    {
                        return Version.Parse(parts[0].Trim());
                    }
                }
                else
                {
                    return Version.Parse(versionString);
                }
            }
            catch
            {
                // 忽略解析异常错误，最后直接报错
            }
            throw new QueryException($"Fail to parse database version: {versionString}.");
        }

        #endregion

        /// <summary>
        /// 获取数据库名称
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override string GetDbName(IDao dao)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;
            return GetDbName(batcher);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batcher"></param>
        /// <returns></returns>
        private string GetDbName(Batcher batcher)
        {
            IDbCommand command = batcher.PrepareCommand("SELECT current_database()");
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
            Batcher batcher = ((DaoImpl)dao).Batcher;
            string dbName = GetDbName(batcher);

            IDbCommand command = batcher.PrepareCommand($"SELECT pg_database_size('{dbName}');");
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public override TableInfo GetTableInfo(IDao dao, string tableName)
        {
            string sql1 = @"
                SELECT 
                    schemaname,
                    tablename,
                    pg_size_pretty(pg_total_relation_size(schemaname || '.' || tablename)) AS total_size,
                    pg_size_pretty(pg_relation_size(schemaname || '.' || tablename)) AS table_size,
                    pg_size_pretty(pg_total_relation_size(schemaname || '.' || tablename) - pg_relation_size(schemaname || '.' || tablename)) AS index_size,
                    n_live_tup AS estimated_row_count,
                    n_dead_tup AS dead_tuples,
                    last_vacuum,
                    last_autovacuum,
                    last_analyze,
                    last_autoanalyze,
                    pg_total_relation_size(schemaname || '.' || tablename) as total_bytes,
                    pg_relation_size(schemaname || '.' || tablename) as table_bytes,
                    (pg_total_relation_size(schemaname || '.' || tablename) - pg_relation_size(schemaname || '.' || tablename)) as index_bytes
                FROM pg_stat_user_tables
                WHERE tablename = ";

            SqlString sql = new SqlStringBuilder()
                .Add(sql1).Add(SqlParameter.GenerateParameter("TableName", new StringType(200))).ToSqlString();

            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand(sql);
            ((IDbDataParameter)command.Parameters[0]).Value = tableName;
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    return new TableInfo
                    {
                        Name = reader["tablename"].ToString(),
                        RowCount = reader["estimated_row_count"] as long? ?? 0L,
                        TotalSpace = reader["total_bytes"] as long? ?? 0L,
                        UsedSpace = reader["table_bytes"] as long? ?? 0L,
                        UnusedSpace = reader["UnusedSpace"] as long? ?? 0L
                    };
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            return null;
        }

        #endregion
    }
}