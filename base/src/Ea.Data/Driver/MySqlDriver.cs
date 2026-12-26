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
    internal sealed class MySqlDriver : AbstractReflectionBasedDriver, Ea.Data.IDatabaseLockDriver
    {
        /// <summary>
        /// 使用 MySQL GET_LOCK/RELEASE_LOCK 获取数据库级排他锁
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dao"></param>
        /// <param name="resourceName"></param>
        /// <param name="timeout"></param>
        /// <returns></returns>
        public Ea.Data.IDatabaseLockHandle TryAcquireDatabaseLock(IRunningContext runningContext, IDao dao, string resourceName, TimeSpan timeout)
        {
            return Ea.Data.DatabaseLockService.TryAcquireMySql(dao, resourceName, timeout);
        }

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
            DbTypeRegistry.Register(DbType.DateTime2, new DriverDbType("datetime"));
            // MySQL 的 datetime 无时区（timestamp 有 1970-2038 范围限制且会随时区转换），
            // 故 DateTimeOffset 统一按 UTC 墙钟时间落入 datetime 列，偏移由适配器归一（见 DateTimeOffsetTypeSqlAdapter）
            DbTypeRegistry.Register(DbType.DateTimeOffset, new DriverDbType("datetime"));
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
            return IsLosslessCore(from, to);
        }

        /// <summary>
        /// MySQL 类型名归一。反向工程读到的 <c>DATA_TYPE</c> 与声明侧存在少量等价写法差异：
        /// 声明侧 <c>Byte</c> 为 <c>tinyint unsigned</c>，而库中只有 <c>tinyint</c>（无符号信息不体现在 DATA_TYPE 里），
        /// 若不归一会导致每次架构同步都误判为有损、进而删列重建。
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private static string NormalizeTypeName(string name)
        {
            switch (name)
            {
                case "tinyint unsigned":
                    return "tinyint";
                case "smallint unsigned":
                    return "smallint";
                case "mediumint unsigned":
                    return "mediumint";
                case "int unsigned":
                    return "int";
                case "bigint unsigned":
                    return "bigint";
                case "integer":
                    return "int";
                case "real":
                    // MySQL 中 REAL 是 DOUBLE 的同义词
                    return "double";
            }

            return name;
        }

        /// <summary>
        /// 是否为字符型类型名（用于判断 COLUMN_DEFAULT 是否需要补 SQL 字面量引号）
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private static bool IsStringTypeName(string name)
        {
            switch (NormalizeTypeName(name))
            {
                case "char":
                case "varchar":
                case "tinytext":
                case "text":
                case "mediumtext":
                case "longtext":
                case "enum":
                case "set":
                    return true;
            }

            return false;
        }

        /// <summary>
        /// 获取 TEXT / BLOB 家族类型的容量上限；非该家族返回 -1
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private static int GetLobCapacity(string name)
        {
            switch (NormalizeTypeName(name))
            {
                case "tinytext":
                case "tinyblob":
                    return 255;
                case "text":
                case "blob":
                    return 65535;
                case "mediumtext":
                case "mediumblob":
                    return 16777215;
                case "longtext":
                case "longblob":
                    return Int32.MaxValue;
            }

            return -1;
        }

        /// <summary>
        /// MySQL 列类型能否无损转换。
        /// 规则与 <see cref="MsSqlDriver"/> 保持一致（数值按范围/精度比较，日期时间与字符串按可容纳范围比较），
        /// 仅类型名为 MySQL 的名称。抽为静态方法是为了可单元测试：构造 <see cref="MySqlDriver"/> 需要 MySql.Data 程序集。
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        internal static bool IsLosslessCore(DriverDbType from, DriverDbType to)
        {
            string fromName = NormalizeTypeName(from.Name);
            string toName = NormalizeTypeName(to.Name);

            if (fromName == "tinyint")
            {
                if (toName == "tinyint" || toName == "smallint" || toName == "mediumint" || toName == "int" || toName == "bigint" || toName == "float" || toName == "double")
                {
                    return true;
                }

                if (toName == "decimal")
                {
                    // 最大值 255，共 3 位
                    return to.Precision - to.Scale >= 3;
                }
            }
            else if (fromName == "smallint")
            {
                if (toName == "smallint" || toName == "mediumint" || toName == "int" || toName == "bigint" || toName == "float" || toName == "double")
                {
                    return true;
                }

                if (toName == "decimal")
                {
                    // 最大值 65535，共 5 位
                    return to.Precision - to.Scale >= 5;
                }
            }
            else if (fromName == "mediumint")
            {
                if (toName == "mediumint" || toName == "int" || toName == "bigint" || toName == "float" || toName == "double")
                {
                    return true;
                }

                if (toName == "decimal")
                {
                    // 最大值 16777215，共 8 位
                    return to.Precision - to.Scale >= 8;
                }
            }
            else if (fromName == "int")
            {
                if (toName == "int" || toName == "bigint" || toName == "float" || toName == "double")
                {
                    return true;
                }

                if (toName == "decimal")
                {
                    // 最大值 4294967295，共 10 位
                    return to.Precision - to.Scale >= 10;
                }
            }
            else if (fromName == "bigint")
            {
                if (toName == "bigint" || toName == "float" || toName == "double")
                {
                    return true;
                }

                if (toName == "decimal")
                {
                    // 最大值 18446744073709551615，共 20 位
                    return to.Precision - to.Scale >= 20;
                }
            }
            else if (fromName == "float")
            {
                if (toName == "float" || toName == "double")
                {
                    return true;
                }
            }
            else if (fromName == "double")
            {
                if (toName == "double")
                {
                    return true;
                }
            }
            else if (fromName == "decimal")
            {
                if (toName == "float" || toName == "double")
                {
                    return true;
                }

                if (toName == "decimal")
                {
                    return to.Precision >= from.Precision && to.Scale >= from.Scale && (to.Precision - to.Scale) >= (from.Precision - from.Scale);
                }

                if (from.Scale == 0)
                {
                    // 处理退化为整数的特殊情况
                    switch (toName)
                    {
                        case "tinyint":
                            return from.Precision < 3;
                        case "smallint":
                            return from.Precision < 5;
                        case "mediumint":
                            return from.Precision < 8;
                        case "int":
                            return from.Precision < 10;
                        case "bigint":
                            return from.Precision < 20;
                    }
                }
            }
            else if (fromName == "date")
            {
                // date 提升为 datetime/timestamp 会补 00:00:00，不丢数据
                if (toName == "date" || toName == "datetime" || toName == "timestamp")
                {
                    return true;
                }
            }
            else if (fromName == "datetime" || fromName == "timestamp")
            {
                // MySQL 的 datetime 与 timestamp 均不带时区（timestamp 范围更小且随会话时区转换）。
                // 平台的 DateTimeOffsetType 列类型即为 datetime，故这里不涉及带时区类型。
                if (toName == "datetime" || toName == "timestamp")
                {
                    return true;
                }
            }
            else if (fromName == "char")
            {
                if (IsStringTypeName(toName) && GetLobCapacity(toName) >= 0)
                {
                    return from.Length <= GetLobCapacity(toName);
                }

                if (toName == "varchar")
                {
                    return from.Length <= to.Length;
                }
            }
            else if (fromName == "varchar")
            {
                if (IsStringTypeName(toName) && GetLobCapacity(toName) >= 0)
                {
                    return from.Length <= GetLobCapacity(toName);
                }

                if (toName == "varchar")
                {
                    return from.Length <= to.Length;
                }
            }
            else if (IsStringTypeName(fromName) && GetLobCapacity(fromName) >= 0)
            {
                // TEXT 家族之间按容量比较（tinytext → text → mediumtext → longtext）
                if (IsStringTypeName(toName) && GetLobCapacity(toName) >= 0)
                {
                    return GetLobCapacity(toName) >= GetLobCapacity(fromName);
                }
            }
            else if (fromName == "binary")
            {
                if (!IsStringTypeName(toName) && GetLobCapacity(toName) >= 0)
                {
                    return true;
                }

                if (toName == "binary" || toName == "varbinary")
                {
                    return from.Length <= to.Length;
                }
            }
            else if (fromName == "varbinary")
            {
                if (!IsStringTypeName(toName) && GetLobCapacity(toName) >= 0)
                {
                    return true;
                }

                if (toName == "varbinary")
                {
                    return from.Length <= to.Length;
                }
            }
            else if (!IsStringTypeName(fromName) && GetLobCapacity(fromName) >= 0)
            {
                // BLOB 家族之间按容量比较
                if (!IsStringTypeName(toName) && GetLobCapacity(toName) >= 0)
                {
                    return GetLobCapacity(toName) >= GetLobCapacity(fromName);
                }
            }
            else
            {
                // 未列举的类型：同名（长度/精度/标度已由调用方的 from == to 先行判定）视为无损
                return fromName == toName;
            }

            return false;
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

        /// <summary>
        /// 是否是死锁异常（InnoDB 死锁会以 40001 状态码上报，底层错误号 1213）
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public override bool IsDeadlock(DbException ex)
        {
            // 驱动通过反射加载，不能直接引用 MySqlException 类型，只能依赖标准 SqlState
            for (DbException current = ex; current != null; current = current.InnerException as DbException)
            {
                if (current.SqlState == "40001")
                {
                    return true;
                }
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

            const string template = "SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE, COLUMN_TYPE, IS_NULLABLE, COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = '{0}' ORDER BY TABLE_NAME, ORDINAL_POSITION";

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

                    // 列默认值定义（用于 MODIFY COLUMN 时重述默认值，以及默认值差异比较）
                    int defaultOrdinal = reader.GetOrdinal("COLUMN_DEFAULT");
                    if (!reader.IsDBNull(defaultOrdinal))
                    {
                        column.DatabaseDefaultValue = reader.GetString(defaultOrdinal);
                    }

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

        #region 删除列

        /// <summary>
        /// 生成删除列语句。
        /// MySQL 的 ALTER TABLE ... DROP COLUMN 会同时把该列从所有索引中移除（索引由全部列构成时索引整体删除），
        /// 并连带清除该列的默认值，因此不需要像 SQL Server 那样先删索引、再删默认约束。
        /// 注意：不能沿用基类旧实现——它用的是 sys.columns / OBJECT_ID / IF...BEGIN...END，属 T-SQL 专用语法。
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropColumnSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            return new SqlString(BuildDropColumnCore(tableName, column.Name));
        }

        /// <summary>
        /// 生成删除列语句的文本。
        /// 抽成静态方法是为了在拿不到 MySql.Data 程序集（无法构造驱动）的环境下也能做单元测试。
        /// 引号与 <see cref="OpenQuote"/> 保持一致（反引号），名称中的反引号转义为两个。
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        internal static string BuildDropColumnCore(string tableName, string columnName)
        {
            return String.Format("ALTER TABLE {0} DROP COLUMN {1}", QuoteIdentifier(tableName), QuoteIdentifier(columnName));
        }

        /// <summary>
        /// 用反引号引用标识符
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        private static string QuoteIdentifier(string name)
        {
            return "`" + name.Replace("`", "``") + "`";
        }

        /// <summary>
        /// 生成「删除指定列上的全部索引」语句。
        /// MySQL 在 DROP COLUMN 时会自动维护索引，无需额外语句，故返回空语句。
        /// </summary>
        /// <param name="table"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        protected override SqlString BuildDropAllIndexWithColumnSqlString(string table, SchemaColumn column, string defaultSchema)
        {
            return SqlString.Empty;
        }

        #endregion

        #region 更改列类型

        /// <summary>
        /// 更改列类型
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="columnType"></param>
        /// <returns></returns>
        public override SqlString BuildAlterColumnTypeSqlString(string tableName, string columnName, DriverDbType columnType, SchemaColumn actualColumn = null)
        {
            // MySQL 的 ALTER COLUMN 仅用于 SET/DROP DEFAULT，变更列类型必须使用 MODIFY COLUMN（原实现生成 ALTER COLUMN，在 MySQL 上是语法错误）。
            // 注意：MODIFY COLUMN 是「整列重定义」，未重述的属性会被重置，因此必须回填 NOT NULL 与默认值。
            SqlStringBuilder builder = new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(BuildTableNameSqlString(null, tableName)).Add(SqlString.WHITESPACE)
                .Add("MODIFY COLUMN ").Add(new DbObjectName(this, columnName)).Add(SqlString.WHITESPACE)
                .Add(columnType.ToString());

            if (actualColumn != null)
            {
                builder.Add(SqlString.WHITESPACE).Add(actualColumn.IsNullable ? "NULL" : "NOT NULL");

                string defaultSql = BuildDefaultValueSql(actualColumn);
                if (defaultSql != null)
                {
                    builder.Add(SqlString.WHITESPACE).Add(defaultSql);
                }
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 生成 MODIFY COLUMN 需要重述的默认值片段。
        /// MySQL 的 COLUMN_DEFAULT 对字符型列返回**不含引号**的裸值（如 abc），而对数字/表达式返回可直接内联的文本，
        /// 因此字符型列需要补回 SQL 字面量引号，否则会生成非法语句。
        /// </summary>
        /// <param name="actualColumn"></param>
        /// <returns></returns>
        private string BuildDefaultValueSql(SchemaColumn actualColumn)
        {
            string defaultValue = actualColumn.DatabaseDefaultValue;

            if (String.IsNullOrEmpty(defaultValue) || String.Equals(defaultValue, "NULL", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (IsStringTypeName(actualColumn.DriverDbType.Name))
            {
                return "DEFAULT " + GetStringSql(defaultValue);
            }

            return "DEFAULT " + defaultValue;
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