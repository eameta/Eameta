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
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using Ea.Data.Engine;
using Ea.Data.Primitive;
using Ea.Data.Schema;
using Ea.Data.SqlCommand;
using SqlParameter = Ea.Data.SqlCommand.SqlParameter;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    public class MsSqlDriver : AbstractDriver
    {
        /// <summary>
        /// 
        /// </summary>
        public MsSqlDriver()
        {
            DbTypeRegistry.Register(DbType.Guid, new DriverDbType("uniqueidentifier"));

            DbTypeRegistry.Register(DbType.Boolean, new DriverDbType("bit"));

            DbTypeRegistry.Register(DbType.Byte, new DriverDbType("tinyint"));
            DbTypeRegistry.Register(DbType.Int16, new DriverDbType("smallint"));
            DbTypeRegistry.Register(DbType.Int32, new DriverDbType("int"));
            DbTypeRegistry.Register(DbType.Int64, new DriverDbType("bigint"));

            DbTypeRegistry.Register(DbType.Single, new DriverDbType("real"));
            DbTypeRegistry.Register(DbType.Double, new DriverDbType("float"));
            DbTypeRegistry.Register(DbType.Double, new DriverDbType("double precision"));
            DbTypeRegistry.RegisterPrecisionBased(DbType.Decimal, new DriverDbType("decimal", 38, 6), 38);
            DbTypeRegistry.Register(DbType.Currency, new DriverDbType("money"));

            DbTypeRegistry.Register(DbType.DateTime, new DriverDbType("datetime"));
            DbTypeRegistry.Register(DbType.Date, new DriverDbType("datetime"));
            DbTypeRegistry.Register(DbType.Time, new DriverDbType("datetime"));

            //DbTypeRegistry.RegisterLengthBased(DbType.AnsiString, new DriverDbType("varchar", 8000), 8000);
            //DbTypeRegistry.RegisterLengthBased(DbType.AnsiString, new DriverDbType("char", 8000), 8000);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("nvarchar", StringType.UNDER_LOB_MAX), StringType.UNDER_LOB_MAX);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("nchar", StringType.UNDER_LOB_MAX), StringType.UNDER_LOB_MAX);

            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("varbinary", 8000), 8000);
            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("varbinary(max)"), 2 ^ 31 - 1);

            //DbTypeRegistry.RegisterLengthBased(DbType.AnsiString, new DriverDbType("text", true), Int32.MaxValue);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("ntext", true), Int32.MaxValue);
            DbTypeRegistry.RegisterLengthBased(DbType.Binary, new DriverDbType("image", true), Int32.MaxValue);
        }

        /// <summary>
        /// 数据库类型
        /// </summary>
        public override DatabaseType DatabaseType
        {
            get { return DatabaseType.MsSql; }
        }

        /// <summary>
        /// 获取一个 <see cref="IDbConnection"/> 对象。
        /// </summary>
        /// <returns></returns>
        public override IDbConnection CreateConnection()
        {
            return new SqlConnection();
        }

        /// <summary>
        /// 建立一个<see cref="IDbCommand"/>对象。
        /// </summary>
        /// <returns></returns>
        public override IDbCommand CreateCommand()
        {
            return new System.Data.SqlClient.SqlCommand();
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxBinaryBlobSize
        {
            get { return 2147483647; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxBinarySize
        {
            get { return 8000; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxStringClobSize
        {
            get { return 1073741823; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxStringSize
        {
            get { return 4000; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string StringConcatOperator => "+";

        #region 是否可以无损转换

        /// <summary>
        /// 是否可以无损转换
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        protected override bool InnerIsLossless(DriverDbType from, DriverDbType to)
        {
            if (from.Name == "tinyint")
            {
                if (from.Name == "tinyint" || to.Name == "smallint" || to.Name == "int" || to.Name == "bigint" || to.Name == "real" || to.Name == "double precision" || to.Name == "money")
                {
                    return true;
                }
                if (to.Name == "decimal")
                {
                    // 最大值255，共3位
                    return to.Precision - to.Scale >= 3;
                }
            }
            else if (from.Name == "smallint")
            {
                if (to.Name == "smallint" || to.Name == "int" || to.Name == "bigint" || to.Name == "real" || to.Name == "double precision" || to.Name == "money")
                {
                    return true;
                }
                if (to.Name == "decimal")
                {
                    // 最大值65536，共5位
                    return to.Precision - to.Scale >= 5;
                }
            }
            else if (from.Name == "int")
            {
                if (to.Name == "int" || to.Name == "bigint" || to.Name == "real" || to.Name == "double precision" || to.Name == "money")
                {
                    return true;
                }
                if (to.Name == "decimal")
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
                if (to.Name == "decimal")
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
            else if (from.Name == "decimal")
            {
                if (to.Name == "real" || to.Name == "double precision")
                {
                    return true;
                }
                if (to.Name == "decimal")
                {
                    return to.Precision >= @from.Precision && to.Scale >= @from.Scale && (to.Precision - to.Scale) >= (@from.Precision - @from.Scale);
                }
                if (@from.Scale == 0)
                {
                    // 处理退化为整数的特殊情况
                    switch (to.Name)
                    {
                        case "tinyint":
                            return @from.Precision < 3;
                        case "smallint":
                            return @from.Precision < 5;
                        case "int":
                            return @from.Precision < 10;
                        case "bigint":
                            return @from.Precision < 20;
                    }
                }
            }
            else if (from.Name == "money")
            {
                if (to.Name == "money")
                {
                    return true;
                }
                if (to.Name == "decimal")
                {
                    // 值的范围是 -922,337,203,685,477.5808 至 +922,337,203,685,477.5807
                    return to.Scale >= 4 && (to.Precision - to.Scale) >= 15;
                }
            }
            else if (from.Name == "char")
            {
                if (to.Name == "text" || to.Name == "ntext")
                {
                    return true;
                }
                if (to.Name == "varchar")
                {
                    return @from.Length <= to.Length;
                }
            }
            else if (from.Name == "varchar")
            {
                if (to.Name == "text" || to.Name == "ntext")
                {
                    return true;
                }
                if (to.Name == "varchar" || to.Name == "nvarchar")
                {
                    return @from.Length <= to.Length;
                }
            }
            else if (from.Name == "nchar")
            {
                if (to.Name == "ntext")
                {
                    return true;
                }
                if (to.Name == "nvarchar")
                {
                    return @from.Length <= to.Length;
                }
            }
            else if (from.Name == "nvarchar")
            {
                if (to.Name == "ntext")
                {
                    return true;
                }
                if (to.Name == "nvarchar")
                {
                    return @from.Length <= to.Length;
                }
            }
            else if (from.Name == "binary")
            {
                if (to.Name == "image")
                {
                    return true;
                }
                if (to.Name == "binary" || to.Name == "varbinary")
                {
                    return @from.Length <= to.Length;
                }
            }
            else if (from.Name == "varbinary")
            {
                if (to.Name == "image")
                {
                    return true;
                }
                if (to.Name == "varbinary")
                {
                    return @from.Length <= to.Length;
                }
            }
            else if (from.Name == "text")
            {
                if (to.Name == "text")
                {
                    return true;
                }
            }
            else if (from.Name == "image")
            {
                if (to.Name == "image")
                {
                    return true;
                }
            }
            else
            {
                return from.Name == to.Name;
            }

            return false;
        }

        #endregion

        #region Comb特殊处理（主要是作为主键的排序问题）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string GetCombDbString(Comb value)
        {
            return ToGuid(value).ToString();
        }

        /// <summary>
        /// 转换为数据库存储用的Guid值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Guid ToGuid(Comb value)
        {
            byte[] guidArray = value.ToByteArray();
            byte[] newGuidArray = new byte[guidArray.Length];
            Array.Copy(guidArray, 0, newGuidArray, 10, 6);
            Array.Copy(guidArray, 6, newGuidArray, 8, 2);
            Array.Copy(guidArray, 8, newGuidArray, 0, 8);
            return new Guid(newGuidArray);
        }

        /// <summary>
        /// 将数据库中获取的Guid值转换为Comb
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Comb ToComb(Guid value)
        {
            byte[] guidArray = value.ToByteArray();
            byte[] newGuidArray = new byte[guidArray.Length];
            Array.Copy(guidArray, 10, newGuidArray, 0, 6);
            Array.Copy(guidArray, 8, newGuidArray, 6, 2);
            Array.Copy(guidArray, 0, newGuidArray, 8, 8);
            return Comb.NewComb(newGuidArray);
        }

        /// <summary>
        /// 转换为数据库存储用值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override object ToDbValue(Comb value)
        {
            return ToGuid(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override Comb FromDbValue(object value)
        {
            return ToComb((Guid)value);
        }

        #endregion

        #region 获取随机排序语句

        /// <summary>
        /// 获取随机排序语句
        /// </summary>
        /// <returns></returns>
        public override SqlString GetRandomOrderSqlString()
        {
            return new SqlStringBuilder().Add("NEWID()").ToSqlString();
        }

        #endregion

        /// <summary>
        /// 生一个数据库参数对象。
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="sqlParameter"></param>
        /// <returns></returns>
        protected override IDbDataParameter CreateDbDataParameter(IDbCommand command, string name, SqlParameter sqlParameter)
        {
            IDbDataParameter dbParam = base.CreateDbDataParameter(command, name, sqlParameter);
            switch (sqlParameter.DataType.DbType)
            {
                case DbType.String:
                    if (sqlParameter.DataType.Length > MaxStringSize)
                    {
                        ((System.Data.SqlClient.SqlParameter) dbParam).SqlDbType = SqlDbType.NText;
                        dbParam.Size = MaxStringClobSize;
                    }
                    else
                    {
                        dbParam.Size = sqlParameter.DataType.Length;
                    }
                    break;

                case DbType.Decimal:
                    dbParam.Precision = sqlParameter.DataType.Precision;
                    dbParam.Scale = sqlParameter.DataType.Scale;
                    break;
            }

            return dbParam;
        }

        #region 批量插入

        /// <summary>
        /// 
        /// </summary>
        public override bool IsSupportBulkCopy
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dt"></param>
        public override void BulkCopy(IDao dao, EdataTable dt)
        {
            if (dt.Count == 0)
            {
                return;
            }

            DaoImpl daoImpl = (DaoImpl) dao;
            EntityPersister entityPersister = dao.EntityConfigurator.DaoFactoryImpl.GetPersister(dt.EntityName);

            // 创建DataTable数据表，并装填数据
            // 创建数据表
            DataTable dataTable = new DataTable();
            foreach (EntityField field in entityPersister.Fields)
            {
                Type netType = field.DataType is CombType ? typeof(Guid) : field.DataType.NetType;
                DataColumn column = new DataColumn(entityPersister.ColumnNames[field.Index], netType);
                dataTable.Columns.Add(column);
            }
            if (entityPersister.HasIdentifier)
            {
                dataTable.PrimaryKey = new DataColumn[] {dataTable.Columns[entityPersister.IdColumnName]};
            }
            // 装填数据
            foreach (Edata data in dt)
            {
                DataRow row = dataTable.NewRow();
                foreach (EntityField field in entityPersister.Fields)
                {
                    if (field.DataType is CombType)
                    {
                        row[field.Index] = ToDbValue(data.GetComb(field));
                    }
                    else
                    {
                        row[field.Index] = data[field.Index];
                    }
                }
                dataTable.Rows.Add(row);
            }
            dataTable.AcceptChanges();

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy((SqlConnection) dao.Connection, SqlBulkCopyOptions.Default, daoImpl.Transaction == null ? null : (SqlTransaction) daoImpl.Transaction.DbTransaction))
            {
                foreach (DataColumn column in dataTable.Columns)
                {
                    bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                }
                bulkCopy.DestinationTableName = entityPersister.Table.Name;
                bulkCopy.WriteToServer(dataTable);
            }
        }

        #endregion

        #region 粗略获取表记录数

        /// <summary>
        /// 是否支持粗略获取表记录数
        /// </summary>
        public override bool IsSupportCursoryTableCount
        {
            get { return true; }
        }

        /// <summary>
        /// 粗略获取表记录数
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public override int CursoryTableCount(IDao dao, string entityName)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;

            string sql = "SELECT rows FROM sysindexes WHERE id=object_id({0}) AND indid IN (0,1)";

            IDbCommand command = batcher.PrepareCommand(String.Format(sql, GetStringSql(entityName)));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    return reader.GetInt32(reader.GetOrdinal("rows"));
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            return 0;
        }

        #endregion

        #region 分页 - Limit语句

        private static readonly Version Version2012 = new Version(11, 0);

        /// <summary>
        /// 2012版本开始支持Offset Fetch子句，而2008 r2之前的版本都不支持
        /// </summary>
        public override bool GetIsSupportLimit(IDao dao)
        {
            return GetDbVersion(dao) >= Version2012;
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsSupportLimitOffsetIgnore => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="hasOffset"></param>
        /// <returns></returns>
        public override SqlString GetLimitSqlString(SqlString sqlString, bool hasOffset)
        {
            SqlStringBuilder pagingBuilder = new SqlStringBuilder();
            pagingBuilder.Add(sqlString);

            pagingBuilder.Add(" OFFSET ")
                .Add(new SqlParameter("p1", Int32Type.Default))
                .Add(" ROWS");

            pagingBuilder.Add(" FETCH NEXT ")
                .Add(new SqlParameter("p2", Int32Type.Default))
                .Add(" ROWS ONLY");

            return pagingBuilder.ToSqlString();
        }

        #endregion

        #region 锁定处理

        /// <summary>
        /// 
        /// </summary>
        public override bool LockIsWith => true;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lockOptions"></param>
        /// <returns></returns>
        public override SqlString BuildLockStatement(LockOptions lockOptions)
        {
            if (lockOptions == null || lockOptions.Type == LockType.None)
            {
                // 不加锁
                return null;
            }

            SqlStringBuilder builder = new();

            switch (lockOptions.Type)
            {
                case LockType.Share:
                    builder.Add(" WITH (HOLDLOCK");
                    break;

                case LockType.Update:
                    builder.Add(" WITH (UPDLOCK");
                    break;
            }

            switch (lockOptions.ConflictSolution)
            {
                case LockConflictSolution.Skip:
                    builder.Add(", READPAST)");
                    break;

                case LockConflictSolution.Nowait:
                    builder.Add(", NOWAIT)");
                    break;

                case LockConflictSolution.None:
                    builder.Add(")");
                    break;
            }

            return builder.ToSqlString();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        public override ReturningType ReturningType => ReturningType.OutputInserted;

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

            return ex switch
            {
                // SQL Server (Microsoft.Data.SqlClient)
                SqlException sqlEx => sqlEx.Number == 2627 || sqlEx.Number == 2601,

                _ => false
            };
        }

        #region 数据库架构类语句

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public override bool IsSystemTable(string tableName)
        {
            return (tableName == "dtproperties"
                      || tableName == "sysconstraints"
                      || tableName == "syssegments");
        }

        /// <summary>
        /// 
        /// </summary>
        public override string SqlStringOfAddColumn
        {
            get { return "ADD"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string SqlStringOfInsertNoColumns
        {
            get { return "DEFAULT VALUES"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override string SqlStringOfNullColumn
        {
            get { return "NULL"; }
        }

        #region 更改表名

        /// <summary>
        /// 获取更改表名称的语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="newTableName"></param>
        /// <returns></returns>
        public override SqlString BuildRenameTableSqlString(string tableName, string newTableName)
        {
            return new SqlString(String.Format("sp_rename @objname={0}, @newname={1}, @objtype='OBJECT'", GetStringSql(tableName), GetStringSql(newTableName)));
        }

        #endregion

        #region 获取数据库版本

        /// <summary>
        /// 获取数据库版本
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected override string QueryDbVersionStringImpl(IDao dao)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand("select @@version");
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
            int dashPos = versionString.IndexOf('-');
            string versionSegment = versionString.Substring(dashPos + 1).Trim();
            string[] parts = versionSegment.Split(' ');
            if (parts.Length > 0)
            {
                return Version.Parse(parts[0].Trim());
            }
            throw new QueryException($"Fail to parse database version: {versionString}.");
        }

        #endregion

        #region 获取数据库架构

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override ICollection<SchemaTable> GetSchemaTables(IDao dao)
        {
            Dictionary<string, SchemaTable> dictionary = new Dictionary<string, SchemaTable>();

            Batcher batcher = ((DaoImpl) dao).Batcher;

            const string template = "SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE, IS_NULLABLE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_CATALOG = '{0}' ORDER BY TABLE_NAME, ORDINAL_POSITION";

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

                    int length = (int) DataTypes.NullSafeGet(Int32Type.Default, reader, "CHARACTER_MAXIMUM_LENGTH");
                    byte precision = (byte) DataTypes.NullSafeGet(ByteType.Default, reader, "NUMERIC_PRECISION");
                    byte scale = Convert.ToByte(DataTypes.NullSafeGet(Int32Type.Default, reader, "NUMERIC_SCALE"));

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

                    SchemaColumn column = new SchemaColumn(this, columnName, new DriverDbType(dataType, DbTypeRegistry.IsBlob(dataType), length, precision, scale));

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
        /// 从数据库中获取主键或唯一约束，并设置到表定义中
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dictionary"></param>
        private void FillPrimaryKeysOrUniques(IDao dao, Dictionary<string, SchemaTable> dictionary)
        {
            const string sql = @"SELECT t0.TABLE_NAME, t0.CONSTRAINT_NAME, t0.COLUMN_NAME, t0.ORDINAL_POSITION, t1.CONSTRAINT_TYPE FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS t0
  INNER JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS t1 ON t1.CONSTRAINT_NAME = t0.CONSTRAINT_NAME
  WHERE t0.TABLE_CATALOG = '{0}' and (t1.CONSTRAINT_TYPE = 'PRIMARY KEY' or t1.CONSTRAINT_TYPE = 'UNIQUE')
  ORDER BY t0.CONSTRAINT_NAME, t0.ORDINAL_POSITION";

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
                    string constraintName = reader.GetString(reader.GetOrdinal("CONSTRAINT_NAME"));
                    string constraintType = reader.GetString(reader.GetOrdinal("CONSTRAINT_TYPE"));
                    switch (constraintType)
                    {
                        case "PRIMARY KEY":
                            if (String.IsNullOrEmpty(table.KeyColumnName))
                            {
                                table.KeyColumnName = columnName;
                            }
                            else
                            {
                                throw new QueryException(String.Format("在数据表“{0}”上设置了多列主键（{1}、{2}）。", tableName, table.KeyColumnName, columnName));
                            }
                            break;

                        case "UNIQUE":
                            table.AddUniqueColumn(constraintName, columnName);
                            break;
                    }
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }
        }


        #endregion

        #region 唯一约束

        /// <summary>
        /// 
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
                .Add(" DROP CONSTRAINT ")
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

            builder.Add("ALTER TABLE ").Add(new DbObjectName(this, tableName));
            builder.Add(" ADD CONSTRAINT ")
                .Add(new DbObjectName(this, uniqueName))
                .Add(" UNIQUE(");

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
        /// 获取指定表的索引
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public override IList<string> GetIndexes(IDao dao, string entityName)
        {
            Batcher batcher = ((DaoImpl)dao).Batcher;

            IDbCommand command = batcher.PrepareCommand(string.Format("sp_helpindex '{0}'", entityName));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                List<string> results = new List<string>();

                while (reader.Read())
                {
                    string indexName = reader.GetString(reader.GetOrdinal("index_name")),
                           indexDescription = reader.GetString(reader.GetOrdinal("index_description")),
                           indexKeys = reader.GetString(reader.GetOrdinal("index_keys"));

                    if (indexDescription.Contains("primary key", StringComparison.OrdinalIgnoreCase) || indexDescription.Contains("unique key", StringComparison.OrdinalIgnoreCase))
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
            StringBuilder sqlBuilder = new StringBuilder("CREATE NONCLUSTERED INDEX").Append(" ")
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

            return sqlBuilder.ToString();
        }

        #endregion

        #region 删除默认值

        /// <summary>
        /// 删除默认值
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropDefaultSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            string constraintVariableName = "v" + Comb.NewComb();
            return new SqlStringBuilder()
            // 获取默认值约束名称
                .Add(String.Format(@"DECLARE @{0} varchar(100)
SELECT @{0} = b.[name] FROM [sysobjects] b JOIN [syscolumns] a ON b.[id] = a.[cdefault]
WHERE a.[id] = object_id({1}) AND a.[name] = {2}", constraintVariableName, GetStringSql(tableName), GetStringSql(column.Name)))
                // 判断有默认值时执行删除
                .Add(Environment.NewLine)
                .Add(String.Format("IF @{0} IS NOT NULL", constraintVariableName))
                .Add(Environment.NewLine)
                .Add("EXEC('ALTER TABLE ").Add(new DbObjectName(this, tableName)).Add(String.Format(" DROP CONSTRAINT ' + @{0})", constraintVariableName))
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
            string sql = $@"DECLARE 
    @SchemaName NVARCHAR(128) = N'dbo',
    @TableName  NVARCHAR(128) = N'{table.Replace("'", "''")}',
    @ColumnName NVARCHAR(128) = N'{column.Name.Replace("'", "''")}';

DECLARE @sql NVARCHAR(MAX) = N'';

-- 1. 删除普通索引（非主键、非唯一约束）
SELECT @sql += N'DROP INDEX ' + QUOTENAME(i.name) + 
               N' ON ' + QUOTENAME(@SchemaName) + '.' + QUOTENAME(@TableName) + ';'
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
JOIN sys.tables t ON i.object_id = t.object_id
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE 
    s.name = @SchemaName
    AND t.name = @TableName
    AND c.name = @ColumnName
    AND i.is_primary_key = 0
    AND i.is_unique_constraint = 0;

-- 2. 删除主键和唯一约束
SELECT @sql += N'ALTER TABLE ' + QUOTENAME(@SchemaName) + '.' + QUOTENAME(@TableName) +
               N' DROP CONSTRAINT ' + QUOTENAME(kc.name) + ';'
FROM sys.key_constraints kc
JOIN sys.tables t ON kc.parent_object_id = t.object_id
JOIN sys.schemas s ON t.schema_id = s.schema_id
JOIN sys.index_columns ic ON kc.unique_index_id = ic.index_id AND t.object_id = ic.object_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE 
    s.name = @SchemaName
    AND t.name = @TableName
    AND c.name = @ColumnName
    AND kc.type IN ('PK', 'UQ');

-- 直接执行（如果存在要删除的对象）
IF LEN(@sql) > 0
    EXEC sp_executesql @sql;";

            return new SqlStringBuilder().Add(sql).ToSqlString();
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
        public override SqlString BuildAlterColumnTypeSqlString(string tableName, string columnName, DriverDbType columnType)
        {
            // ALTER TABLE 表名
            // ALTER COLUMN 列名 数据类型
            return new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(BuildTableNameSqlString(null, tableName)).Add(SqlString.WHITESPACE)
                .Add("ALTER COLUMN ").Add(new DbObjectName(this, columnName)).Add(SqlString.WHITESPACE)
                .Add(columnType.ToString())
                .ToSqlString();
        }

        #endregion

        #endregion

        #region 获取SQL查询使用的表名

        /// <summary>
        /// 获取SQL查询使用的表名
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public override string GetTableNameSql(SchemaTable table)
        {
            // SQL SERVER的临时表以#前缀
            if (table.IsTemporary)
            {
                return "##" + table.Name;
            }
            return base.GetTableNameSql(table);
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
            IDbCommand command = batcher.PrepareCommand("SELECT db_name()");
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
            IDbCommand command = batcher.PrepareCommand("EXEC sp_spaceused");
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                if (reader.Read())
                {
                    string sizeString = reader.GetString(reader.GetOrdinal("database_size"));
                    sizeString = sizeString.Substring(0, sizeString.Length - 3);
                    return Convert.ToInt64(Math.Ceiling(decimal.Parse(sizeString) * 1024 * 1024));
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
                    t.NAME AS [Name],
                    p.rows AS [RowCount],
                    SUM(a.total_pages) * 8 AS TotalSpace,
                    SUM(a.used_pages) * 8 AS UsedSpace,
                    (SUM(a.total_pages) - SUM(a.used_pages)) * 8 AS UnusedSpace
                FROM sys.tables t
                INNER JOIN sys.indexes i ON t.OBJECT_ID = i.object_id
                INNER JOIN sys.partitions p ON i.object_id = p.OBJECT_ID AND i.index_id = p.index_id
                INNER JOIN sys.allocation_units a ON p.partition_id = a.container_id
                WHERE 
                    t.NAME = ";
            string sql2 = @"
                GROUP BY 
                    t.Name, p.Rows";

            SqlString sql = new SqlStringBuilder()
                .Add(sql1).Add(SqlParameter.GenerateParameter("TableName", new StringType(200))).Add(sql2).ToSqlString();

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
                        Name = reader["Name"].ToString(),
                        RowCount = Convert.ToInt64(reader["RowCount"]),
                        TotalSpace = Convert.ToInt64(reader["TotalSpace"]) * 1024,
                        UsedSpace = Convert.ToInt64(reader["UsedSpace"]) * 1024,
                        UnusedSpace = Convert.ToInt64(reader["UnusedSpace"]) * 1024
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