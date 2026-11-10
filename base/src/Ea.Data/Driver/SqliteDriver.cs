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
using System.Data.SQLite;
using System.Text;

namespace Ea.Data.Driver
{
    /// <summary>
    /// SQLite 数据库支持
    /// </summary>
    internal sealed class SqliteDriver : AbstractDriver
    {
        /// <summary>
        /// 
        /// </summary>
        public SqliteDriver()
        {
            DbTypeRegistry.Register(DbType.Binary, new DriverDbType("BLOB", true));
            DbTypeRegistry.Register(DbType.Int64, new DriverDbType("INTEGER"));
            DbTypeRegistry.Register(DbType.Int32, new DriverDbType("INT"));
            DbTypeRegistry.RegisterPrecisionBased(DbType.Decimal, new DriverDbType("DECIMAL", 38, 6), 38);
            DbTypeRegistry.Register(DbType.Guid, new DriverDbType("GUID"));
            DbTypeRegistry.Register(DbType.Single, new DriverDbType("SINGLE"));
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("NVARCHAR", StringType.UNDER_LOB_MAX), StringType.UNDER_LOB_MAX);
            DbTypeRegistry.RegisterLengthBased(DbType.String, new DriverDbType("TEXT", true), Int32.MaxValue);
            DbTypeRegistry.Register(DbType.Date, new DriverDbType("DATETIME"));
            DbTypeRegistry.Register(DbType.DateTime, new DriverDbType("DATETIME"));
            DbTypeRegistry.Register(DbType.DateTime2, new DriverDbType("DATETIME"));
            DbTypeRegistry.Register(DbType.Time, new DriverDbType("DATETIME"));
            // SQLite 没有时区类型，DateTimeOffset 与 DateTime 同列型，统一按 UTC 墙钟时间存放
            DbTypeRegistry.Register(DbType.DateTimeOffset, new DriverDbType("DATETIME"));
            DbTypeRegistry.Register(DbType.Boolean, new DriverDbType("BOOLEAN"));
        }

        /// <summary>
        /// 处理数据参数。System.Data.SQLite 不认识 DbType.DateTime2 / Date / Time / DateTimeOffset，会退化为按区域格式字符串绑定，
        /// 导致读回时无法按 DATETIME 列解析；故统一映射为 DbType.DateTime（列声明为 DATETIME），由适配器负责 CLR 类型转换。
        /// </summary>
        /// <param name="dbDataParameter"></param>
        /// <param name="dataType"></param>
        protected override void ProcessDbDataParameter(IDbDataParameter dbDataParameter, DataType dataType)
        {
            base.ProcessDbDataParameter(dbDataParameter, dataType);

            switch (dbDataParameter.DbType)
            {
                case DbType.DateTime2:
                case DbType.Date:
                case DbType.Time:
                case DbType.DateTimeOffset:
                    dbDataParameter.DbType = DbType.DateTime;
                    break;
            }
        }

        #region Comb特殊处理（主要是作为主键的排序问题）

        /// <summary>
        /// 转换为数据库存储用值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override object ToDbValue(Comb value)
        {
            return value.ToGuid();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override Comb FromDbValue(object value)
        {
            return Comb.NewComb((Guid)value);
        }

        #endregion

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
        public override bool IsUniqueConstraintViolation(DbException dbEx)
        {
            if (dbEx is SQLiteException ex)
            {
                // SQLite 底层错误码 19 代表 SQLITE_CONSTRAINT
                if (ex.ErrorCode == (int)SQLiteErrorCode.Constraint)
                {
                    // 进一步确认是唯一约束冲突 (因为 Constraint 也包含外键、非空等冲突)
                    // SQLite 的 Constraint 错误消息通常包含 "UNIQUE constraint failed" 或 "column ... is not unique"
                    if (ex.Message.Contains("UNIQUE constraint failed") || ex.Message.Contains("is not unique"))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 是否是死锁异常（SQLite 无真正死锁，数据库被占用等同于并发冲突）
        /// </summary>
        /// <param name="dbEx"></param>
        /// <returns></returns>
        public override bool IsDeadlock(DbException dbEx)
        {
            for (DbException current = dbEx; current != null; current = current.InnerException as DbException)
            {
                if (current is SQLiteException ex)
                {
                    // 5 = SQLITE_BUSY，6 = SQLITE_LOCKED
                    if (ex.ErrorCode == (int)SQLiteErrorCode.Busy || ex.ErrorCode == (int)SQLiteErrorCode.Locked)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// 不支持新增列
        /// </summary>
        /// <value></value>
        public override bool IsSupportAddColumn => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        protected override bool InnerIsLossless(DriverDbType @from, DriverDbType to)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string GetValueSql(DataType dataType, object value)
        {
            if (dataType.NetType == typeof(Byte[]))
            {
                var bytes = (Byte[])value;
                if (bytes == null || bytes.Length < 1)
                {
                    return "0x0";
                }

                return "X'" + BitConverter.ToString(bytes).Replace("-", null) + "'";
            }
            return base.GetValueSql(dataType, value);
        }

        /// <summary>
        /// 数据库类型
        /// </summary>
        public override DatabaseType DatabaseType
        {
            get { return DatabaseType.Sqlite; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IDbConnection CreateConnection()
        {
            return SQLiteFactory.Instance.CreateConnection();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override IDbCommand CreateCommand()
        {
            return new SQLiteCommand();
        }

        /// <summary>
        /// 是否支持UPDATE...FROM...语法（SQLite不支持这种语法）
        /// </summary>
        public override bool IsSupportUpdateFrom
        {
            get { return false; }
        }

        /// <summary>
        /// 是否支持对DELETE...FROM...语法（SQLite不支持这种语法）
        /// </summary>
        public override bool DeleteFromIsSupport
        {
            get { return false; }
        }

        #region LIMIT子句

        /// <summary>
        /// 
        /// </summary>
        public override bool GetIsSupportLimit(IDao dao)
        { return false; }

        /// <summary>
        /// 
        /// </summary>
        public override bool GetIsSupportParameterLimit(IDao dao)
        { return false; }

        /// <summary>
        /// 
        /// </summary>
        public override bool GetIsSupportLimitOffset(IDao dao)
        { return true; }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsLimitByMax
        {
            get { return true; }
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
            return sqlString.Append(" LIMIT ").Append(Plain.Serialize(limit)).Append(" OFFSET ").Append(Plain.Serialize(offset));
        }

        #endregion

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

            DaoImpl daoImpl = (DaoImpl)dao;
            EntityPersister entityPersister = dao.EntityConfigurator.DaoFactoryImpl.GetPersister(dt.EntityName);

            StringBuilder sql = new StringBuilder().AppendFormat("INSERT INTO {0} (", QuoteName(entityPersister.TableName));

            foreach(string columnName in entityPersister.ColumnNames)
            {
                sql.Append(QuoteName(columnName)).Append(",");
            }
            sql.Length--;
            sql.Append(") VALUES");

            // 装填数据
            foreach (Edata data in dt)
            {
                sql.Append(" (");
                foreach (EntityField field in entityPersister.Fields)
                {
                    sql.Append(GetValueSql(field.DataType, data[field.Index])).Append(", ");
                }
                sql.Length--;
                sql.Append("),");
            }
            sql.Length--;

            Batcher batcher = ((DaoImpl)dao).Batcher;
            IDbCommand command = batcher.PrepareCommand(sql.ToString());
            batcher.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsSupportSpecialClearUp => false;

        #region 数据架构

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public override SqlString BuildDropDefaultSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="newTableName"></param>
        /// <returns></returns>
        public override SqlString BuildRenameTableSqlString(string tableName, string newTableName)
        {
            return new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(new DbObjectName(this, tableName)).Add(" RENAME TO ").Add(new DbObjectName(this, newTableName))
                .ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool IsSupportAlterColumnType => false;

        /// <summary>
        /// 
        /// </summary>
        public override bool IsSupportDropColumn => false;

        /// <summary>
        /// 生成删除列语句。
        /// SQLite 不支持删除列（<see cref="IsSupportDropColumn"/> 为 false）：架构同步会改用
        /// 「新建表 + 复制数据 + 删除旧表」的方式（见 SchemaTableDifference），不应走到这里。
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public override SqlString BuildDropColumnSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        protected override SqlString BuildDropAllIndexWithColumnSqlString(string table, SchemaColumn column, string defaultSchema)
        {
            throw new NotSupportedException();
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
            IDbCommand command = batcher.PrepareCommand("SELECT sqlite_version()");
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
        /// <exception cref="NotImplementedException"></exception>
        protected override Version ParseDbVersionString(string versionString)
        {
            return Version.Parse(versionString);
        }

        #endregion

        #region 获取数据库架构

        /// <summary>
        /// 获取判断表是否存在的语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public override string GetExistsTableString(string tableName)
        {
            return String.Format("SELECT COUNT(1) FROM [sqlite_master] WHERE type = 'table' AND name = '{0}'", tableName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public override ICollection<SchemaTable> GetSchemaTables(IDao dao)
        {
            Dictionary<string, SchemaTable> dictionary = new Dictionary<string, SchemaTable>();

            Batcher batcher = ((DaoImpl) dao).Batcher;

            string sql = "SELECT type, name FROM [sqlite_master] WHERE type = 'table'";

            IDbCommand command = batcher.PrepareCommand(sql);
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string tableName = reader.GetString(reader.GetOrdinal("name"));
                    if (IsSystemTable(tableName))
                    {
                        continue;
                    }

                    SchemaTable table = new SchemaTable(tableName);
                    dictionary.Add(tableName, table);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }

            // 
            foreach (SchemaTable table in dictionary.Values)
            {
                FillSchemaFields(dao, table);
            }

            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="name"></param>
        /// <param name="length"></param>
        /// <param name="precision"></param>
        /// <param name="scale"></param>
        private static void ParseDbTypeExpression(string value, out string name, out int length, out byte precision, out byte scale)
        {
            int firstBracket = value.IndexOf('(');
            if (firstBracket < 0)
            {
                name = value;
                length = (name == "TEXT") ? Int32.MaxValue : 0;
                precision = 0;
                scale = 0;
                return;
            }

            name = value.Substring(0, firstBracket);
            string[] args = value.Substring(firstBracket + 1, value.Length - firstBracket - 2).Split(',');
            if (args.Length == 1)
            {
                length = Convert.ToInt32(args[0]);
                precision = 0;
                scale = 0;
            }
            else if (args.Length == 2)
            {
                length = 0;
                precision = (byte) Convert.ToInt32(args[0]);
                scale = (byte) Convert.ToInt32(args[1]);
            }
            else
            {
                throw new QueryException(String.Format("数据类型表达式“{0}”格式异常。", value));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="schemaTable"></param>
        private void FillSchemaFields(IDao dao, SchemaTable schemaTable)
        {
            Batcher batcher = ((DaoImpl) dao).Batcher;

            string template = "PRAGMA table_info('{0}')";

            IDbCommand command = batcher.PrepareCommand(String.Format(template, schemaTable.Name));
            IDataReader reader = batcher.ExecuteReader(command);
            try
            {
                while (reader.Read())
                {
                    string fieldName = reader.GetString(1);
                    string dataTypeExpression = reader.GetString(2);
                    bool nullable = reader.GetInt32(3) == 1;

                    string dbTypeName;
                    int dataLength;
                    byte precision, scale;
                    ParseDbTypeExpression(dataTypeExpression, out dbTypeName, out dataLength, out precision, out scale);

                    SchemaColumn column = new SchemaColumn(this, fieldName, new DriverDbType(dbTypeName, DbTypeRegistry.IsBlob(dbTypeName), dataLength, precision, scale));

                    column.IsNullable = nullable;
                    schemaTable.Columns.Add(column);
                }
            }
            finally
            {
                batcher.CloseCommand(command, reader);
            }
        }

        #endregion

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
            IDbCommand command = batcher.PrepareCommand("PRAGMA database_list");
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
            IDbCommand command = batcher.PrepareCommand("PRAGMA database_size");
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