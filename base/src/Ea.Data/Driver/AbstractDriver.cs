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
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Ea.Data.Driver
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDriver
    {
        private readonly DbTypeRegistry dbTypeRegistry = new DbTypeRegistry();
        private DataTypeSqlAdapterManager dataTypes;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal void Initialize(Kernel kernel)
        {
            dataTypes = new DataTypeSqlAdapterManager(kernel, this);
        }

        #region 数据库数据类型注册

        /// <summary>
        /// 
        /// </summary>
        protected internal DbTypeRegistry DbTypeRegistry
        {
            get { return dbTypeRegistry; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        internal bool IsLossless(DriverDbType from, DriverDbType to)
        {
            Debug.Assert(from != null);
            Debug.Assert(to != null);
            return @from == to || InnerIsLossless(@from, to);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        protected abstract bool InnerIsLossless(DriverDbType from, DriverDbType to);

        #endregion

        /// <summary>
        /// 数据库类型
        /// </summary>
        public abstract DatabaseType DatabaseType { get; }

        /// <summary>
        /// 数据类型Sql匹配器
        /// </summary>
        internal DataTypeSqlAdapterManager DataTypes
        {
            get { return dataTypes; }
        }

        /// <summary>
        /// 获取字符类数据库类型的数据长度（如：某些数据库的字符类型的长度为字节长度，而有些为字符个数）
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public virtual int GetCharacterDbTypeLength(DataType dataType)
        {
            return dataType.Length;
        }

        /// <summary>
        /// 根据数据库类型的长度，获取数据类型的长度（如：某些数据库的字符类型的长度为字节长度，而数据类型的字符类型长度为字符数）
        /// </summary>
        /// <param name="dbType"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public virtual int GetDataTypeLength(DbType dbType, int length)
        {
            return length;
        }

        /// <summary>
        /// 建立一个 <see cref="IDbConnection"/> 对象。
        /// </summary>
        /// <returns></returns>
        public abstract IDbConnection CreateConnection();

        /// <summary>
        /// 建立一个<see cref="IDbCommand"/>对象。
        /// </summary>
        /// <returns></returns>
        public abstract IDbCommand CreateCommand();

        /// <summary>
        /// 判断指定的表是否是系统表
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public virtual bool IsSystemTable(string tableName)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string FormatParameterNameForSql(string name)
        {
            return "@" + name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string FormatParameterNameForParameter(string name)
        {
            return "@" + name;
        }

        /// <summary>
        /// 获取支持事务隔离类型
        /// </summary>
        /// <param name="isolationLevel"></param>
        /// <returns></returns>
        public virtual IsolationLevel GetSupportableIsolationLevel(IsolationLevel isolationLevel)
        {
            return isolationLevel;
        }

        #region 准备命令及语句

        /// <summary>
        /// 准备命令
        /// </summary>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public virtual IDbCommand GenerateCommand(SqlString sqlString)
        {
            IDbCommand command = CreateCommand();
            return PrepareCommand(command, sqlString);
        }

        /// <summary>
        /// 准备命令
        /// </summary>
        /// <param name="command"></param>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public virtual IDbCommand PrepareCommand(IDbCommand command, SqlString sqlString)
        {
            string sqlStatement;
            PrepareCommandImpl(command, sqlString, out sqlStatement);
            return command;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public virtual string GetSqlStatmenet(SqlString sqlString)
        {
            string sqlStatement;
            PrepareCommandImpl(null, sqlString, out sqlStatement);
            return sqlStatement;
        }

        /// <summary>
        /// 准备命令及语句
        /// </summary>
        /// <param name="command">需要准备的命令，为空时表示仅准备语句</param>
        /// <param name="sqlString"></param>
        /// <param name="sqlStatement"></param>
        private void PrepareCommandImpl(IDbCommand command, SqlString sqlString, out string sqlStatement)
        {
            int parameterIndex = 0;

            object[] fragments = sqlString.GetFragments();
            StringBuilder builder = new StringBuilder(fragments.Length * 15);
            for (int i = 0; i < fragments.Length; i++)
            {
                object fragment = fragments[i];

                SqlParameter sqlParameter = fragment as SqlParameter;
                if (sqlParameter != null)
                {
                    string parameterName = "p" + parameterIndex;
                    builder.Append(FormatParameterNameForSql(parameterName));

                    if (command != null)
                    {
                        IDbDataParameter dbDataParameter = CreateDbDataParameter(command, parameterName, sqlParameter);
                        command.Parameters.Add(dbDataParameter);
                    }

                    parameterIndex++;
                }
                else
                {
                    DbObjectName dbObjectName = fragment as DbObjectName;
                    if (dbObjectName != null)
                    {
                        builder.Append(QuoteName(dbObjectName.Value));
                    }
                    else
                    {
                        builder.Append((string)fragment);
                    }
                }
            }

            sqlStatement = builder.ToString();
            if (command != null)
            {
                command.CommandText = sqlStatement;
            }
        }

        #endregion

        /// <summary>
        /// 生成命令对象
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public virtual IDbCommand GenerateCommand(string sql)
        {
            IDbCommand command = CreateCommand();
            command.CommandText = sql;
            return command;
        }

        /// <summary>
        /// 创建数据库参数对象
        /// </summary>
        /// <param name="command"></param>
        /// <param name="name"></param>
        /// <param name="sqlParameter"></param>
        /// <returns></returns>
        protected virtual IDbDataParameter CreateDbDataParameter(IDbCommand command, string name, SqlParameter sqlParameter)
        {
#if DEBUG
            Debug.AssertIsNotNull(command);
            Debug.AssertIsNotNull(sqlParameter);
            Debug.AssertIsNotEmpty(name);
#endif

            IDbDataParameter dbDataParameter = command.CreateParameter();
            ProcessDbDataParameter(dbDataParameter, sqlParameter.DataType);
            dbDataParameter.ParameterName = FormatParameterNameForParameter(name);

            return dbDataParameter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbDataParameter"></param>
        /// <param name="dataType"></param>
        protected virtual void ProcessDbDataParameter(IDbDataParameter dbDataParameter, DataType dataType)
        {
            dbDataParameter.DbType = dataType.DbType;
            dbDataParameter.Size = dataType.Length;
            dbDataParameter.Precision = dataType.Precision;
            dbDataParameter.Scale = dataType.Scale;
        }

        /// <summary>
        /// 引用标识开始符号
        /// </summary>
        public virtual char OpenQuote
        {
            get { return '['; }
        }

        /// <summary>
        /// 引用标识结束符号
        /// </summary>
        public virtual char CloseQuote
        {
            get { return ']'; }
        }

        /// <summary>
        /// 字符串连接运算符
        /// </summary>
        public virtual string StringConcatOperator
        {
            get => "||";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string QuoteName(string name)
        {
            string quotedName = name.Replace(OpenQuote.ToString(CultureInfo.InvariantCulture), new String(OpenQuote, 2));
            if (OpenQuote != CloseQuote)
            {
                quotedName = name.Replace(CloseQuote.ToString(CultureInfo.InvariantCulture), new String(CloseQuote, 2));
            }

            return string.Concat(OpenQuote, quotedName, CloseQuote);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual string GetCombDbString(Comb value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual string GetStringSql(string value)
        {
            return String.Concat("'", value.Replace("'", "''"), "'");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual string GetBinarySql(byte[] value)
        {
            StringBuilder builder = new StringBuilder("0x");
            if (value != null)
            {
                foreach (byte _byte in value)
                {
                    builder.Append(_byte.ToString("x2"));
                }
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual string GetBooleanSql(bool value)
        {
            return value ? "1" : "0";
        }
        /// <summary>
        /// 格式化时间为Sql字符串
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public virtual String GetDateTimeSql(DateTime dateTime)
        {
            return "'" + dateTime.ToString(CultureInfo.InvariantCulture) + "'";
        }

        /// <summary>
        /// 格式化数据为Sql文本格式
        /// </summary>
        /// <param name="dataType">数据类型</param>
        /// <param name="value">数值</param>
        /// <returns></returns>
        public virtual String GetValueSql(DataType dataType, object value)
        {
            Type type = null;
            if (dataType != null)
            {
                type = dataType.NetType;
            }
            else if (value != null)
            {
                type = value.GetType();
            }

            if (type == typeof(string))
            {
                if (value == null) return "''";

                return "'" + value.ToString().Replace("'", "''") + "'";
            }
            else if (type == typeof(DateTime))
            {
                if (value == null) return "''";
                var dt = Convert.ToDateTime(value);
                return GetDateTimeSql(dt);
            }
            else if (type == typeof(bool))
            {
                return Convert.ToBoolean(value) ? "1" : "0";
            }
            else if (type == typeof(byte[]))
            {
                var bts = (byte[])value;
                if (bts == null || bts.Length < 1) return "0x0";

                return "0x" + BitConverter.ToString(bts).Replace("-", null);
            }
            else if (type == typeof(Comb))
            {
                if (value == null) return "''";
                return String.Format("'{0}'", ToDbValue((Comb)value));
            }

            if (value == null) return "null";

            // 枚举
            if (type.IsEnum) type = typeof(int);

            // 转为目标类型，比如枚举转为数字
            value = Convert.ChangeType(value, type);
            if (value == null) return "null";

            return value.ToString();
        }

        /// <summary>
        /// 判断指定的数据类型是否必须指定为空
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public virtual bool Nullable(DataType type)
        {
            return false;
        }

        /// <summary>
        /// 是否支持在数据源上创建命令的预准备（或已编译）版本。
        /// </summary>
        public virtual bool IsSupportPreparingCommand
        {
            get { return true; }
        }

        /// <summary>
        /// 是否支持UPDATE...FROM...语法
        /// </summary>
        public virtual bool IsSupportUpdateFrom
        {
            get { return true; }
        }

        /// <summary>
        /// 是否支持"带关联"的批量更新，即 <see cref="BuildUpdateFromSqlString"/> 能否处理含 Join 的来源查询。
        /// 默认等同于 <see cref="IsSupportUpdateFrom"/>；
        /// 语法形态不同但语义支持的数据库（如 PostgreSQL 使用 CTE）应重写为 true。
        /// </summary>
        public virtual bool IsSupportJoinedBatchUpdate
        {
            get { return IsSupportUpdateFrom; }
        }

        /// <summary>
        /// 生成批量更新时，来源列表达式是否省略表别名。
        /// 默认与 <see cref="IsSupportUpdateFrom"/> 相反，用于保持各数据库的既有行为。
        /// </summary>
        public virtual bool UpdateFromExpressionWithoutTableAlias
        {
            get { return !IsSupportUpdateFrom; }
        }

        /// <summary>
        /// 生成"带关联的批量更新"语句。
        /// 默认实现为 SQL Server 风格（UPDATE alias SET ... FROM ...）；
        /// 语法不同的数据库应重写本方法，业务层不感知差异。
        /// </summary>
        /// <param name="context">批量更新所需的全部信息</param>
        /// <returns></returns>
        public virtual SqlString BuildUpdateFromSqlString(UpdateFromContext context)
        {
            ArgumentValidation.CheckNull(nameof(context), context);

            SqlStringOfUpdateBuilder builder = new SqlStringOfUpdateBuilder(context.TableName);

            foreach (UpdateFromColumn column in context.Columns)
            {
                builder.AddColumn(column.ColumnName, column.Expression);
            }

            if (context.ReturnFieldNames != null)
            {
                builder.ReturningType = this.ReturningType;
                foreach (string returnFieldName in context.ReturnFieldNames)
                {
                    builder.AddReturn(returnFieldName);
                }
            }

            if (context.FromPart != null)
            {
                // 带关联的批量更新：把来源查询的 FROM/JOIN/WHERE 直接接在 SET 之后
                return builder.ToSqlString(context.FromPart, context.TableAlias);
            }

            if (context.WherePart != null)
            {
                // 无关联的简化更新：仅拼接 WHERE 片段
                return builder.ToSqlString(context.WherePart, null);
            }

            return builder.ToSqlString();
        }

        #region DELETE语法相关

        /// <summary>
        /// 是否支持对DELETE...FROM...语法
        /// </summary>
        public virtual bool DeleteFromIsSupport
        {
            get { return true; }
        }

        /// <summary>
        /// 是否支持DELETE alias FROM这种语法，即DELETE后面有表别名alias
        /// </summary>
        public virtual bool DeleteAliasIsSupport
        {
            get => true;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pattern"></param>
        /// <returns></returns>
        public virtual string ProcessLikePattern(string pattern)
        {
            return pattern;
        }

        #region 粗略获取表记录数

        /// <summary>
        /// 是否支持粗略获取表记录数
        /// </summary>
        public virtual bool IsSupportCursoryTableCount
        {
            get { return false; }
        }

        /// <summary>
        /// 粗略获取表记录数
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public virtual int CursoryTableCount(IDao dao, string entityName)
        {
            throw new NotSupportedException();
        }

        #endregion

        #region 分页 - Limit语句

        /// <summary>
        /// 是否支持LIMIT语法
        /// </summary>
        /// <param name="dao"></param>
        public virtual bool GetIsSupportLimit(IDao dao)
        {
            return false;
        }

        /// <summary>
        /// 是否支持查询偏移量
        /// </summary>
        /// <param name="dao"></param>
        public virtual bool GetIsSupportLimitOffset(IDao dao)
        {
            return GetIsSupportLimit(dao);
        }

        /// <summary>
        /// 是否支持省略偏移量（比如偏移量为0）
        /// </summary>
        public virtual bool IsSupportLimitOffsetIgnore
        {
            get => true;
        }

        /// <summary>
        /// 是否支持LIMIT语句使用参数
        /// </summary>
        /// <param name="dao"></param>
        public virtual bool GetIsSupportParameterLimit(IDao dao)
        {
            return GetIsSupportLimit(dao);
        }

        /// <summary>
        /// LIMIT语句是否采用最大值方式（否则采用起始和结束索引的方式）
        /// </summary>
        public virtual bool IsLimitByMax
        {
            get { return false; }
        }

        /// <summary>
        /// 是否以相反的顺序绑定LIMIT参数（正常顺序是起始索引数在前，最大条数或结束索引数在后）
        /// </summary>
        public virtual bool BindLimitParametersInReverseOrder
        {
            get { return false; }
        }

        /// <summary>
        /// 获取Limit语句
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="hasOffset"></param>
        /// <returns></returns>
        public virtual SqlString GetLimitSqlString(SqlString sqlString, bool hasOffset)
        {
            throw new NotSupportedException(String.Format("{0}数据库不支持Limit语句。", DatabaseType));
        }

        /// <summary>
        /// 获取Limit语句
        /// </summary>
        /// <param name="sqlString"></param>
        /// <param name="offset"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public virtual SqlString GetLimitSqlString(SqlString sqlString, int offset, int limit)
        {
            return GetLimitSqlString(sqlString, offset > 0);
        }

        #endregion

        #region 清空表

        /// <summary>
        /// 是否支持快速清空表的所有数据
        /// </summary>
        public virtual bool IsSupportSpecialClearUp
        {
            get => false;
        }

        /// <summary>
        /// 组装出快速清空表的SQL语句
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="tableName"></param>
        public virtual SqlString BuildSpecialClearUpSqlString(IDao dao, string tableName)
        {
            return new SqlStringBuilder()
                .Add("TRUNCATE TABLE ")
                .Add(new DbObjectName(this, tableName))
                .ToSqlString();
        }

        #endregion

        #region 大批量插入

        /// <summary>
        /// 是否支持大批量插入
        /// </summary>
        public virtual bool IsSupportBulkCopy
        {
            get { return false; }
        }

        /// <summary>
        /// 大批量插入
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="dt"></param>
        public virtual void BulkCopy(IDao dao, EdataTable dt)
        {
        }

        #endregion

        #region Comb特殊处理（主要是作为主键的排序问题）

        /// <summary>
        /// 转换运行值为数据库存储用值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual object ToDbValue(Comb value)
        {
            return value.ToGuid();
        }

        /// <summary>
        /// 转换数据库存储用值为运行值
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual Comb FromDbValue(object value)
        {
            return Comb.NewComb((Guid)value);
        }

        #endregion

        #region 获取随机排序语句

        /// <summary>
        /// 获取随机排序语句
        /// </summary>
        /// <returns></returns>
        public virtual SqlString GetRandomOrderSqlString()
        {
            return new SqlStringBuilder().Add("RAND()").ToSqlString();
        }

        #endregion

        /// <summary>
        /// 是否是违反唯一约束异常
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public virtual bool IsUniqueConstraintViolation(DbException ex)
        {
            return false;
        }

        /// <summary>
        /// 是否是死锁异常（并发冲突，稍后重试即可解决）
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public virtual bool IsDeadlock(DbException ex)
        {
            return false;
        }

        /// <summary>
        /// 建立外键连接生成器对象
        /// </summary>
        /// <returns></returns>
        public virtual JoinFragment CreateOuterJoinFragment()
        {
            return new AnsiJoinFragment();
        }

        /// <summary>
        /// 获取SQL查询使用的表名（比如某些数据库的临时表需要特殊处理）
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public virtual string GetTableNameSql(SchemaTable table)
        {
            return table.Name;
        }

        /// <summary>
        /// 更新返回语句的支持类型
        /// </summary>
        public virtual ReturningType ReturningType
        {
            get => ReturningType.Returning;
        }

        /// <summary>
        /// 锁定语句是否是FROM表后的WITH，否则用最后的FOR语句
        /// </summary>
        public virtual bool LockIsWith
        {
            get => false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lockOptions"></param>
        /// <returns></returns>
        public virtual SqlString BuildLockStatement(LockOptions lockOptions)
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
                    builder.Add(" FOR SHARE");
                    break;

                case LockType.Update:
                    builder.Add(" FOR UPDATE");
                    break;
            }

            switch (lockOptions.ConflictSolution)
            {
                case LockConflictSolution.Skip:
                    builder.Add(" SKIP LOCKED");
                    break;

                case LockConflictSolution.Nowait:
                    builder.Add(" NOWAIT");
                    break;
            }

            return builder.ToSqlString();
        }

        #region 数据库架构类语句

        #region 获取判断表是否存在的语句

        /// <summary>
        /// 获取判断表是否存在的语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public virtual string GetExistsTableString(string tableName)
        {
            throw new NotSupportedException();
        }

        #endregion

        #region 获取判断字段是否存在的语句

        /// <summary>
        /// 获取判断字段是否存在的语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public virtual string GetExistsColumnString(string tableName, string columnName)
        {
            throw new NotSupportedException();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="defaultSchema"></param>
        /// <param name="name"></param>
        internal SqlString BuildTableNameSqlString(string defaultSchema, string name)
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            if (!string.IsNullOrEmpty(defaultSchema))
            {
                builder.Add(defaultSchema).Add(SqlString.DOT);
            }
            builder.Add(new DbObjectName(this, name));
            return builder.ToSqlString();
        }

        #region 创建表

        /// <summary>
        /// 创建表
        /// </summary>
        /// <param name="table"></param>
        /// <param name="defaultSchema"></param>
        /// <param name="includeDefaultConstraint"></param>
        /// <returns></returns>
        public virtual SqlString BuildCreateTableSqlString(SchemaTable table, string defaultSchema, bool includeDefaultConstraint)
        {
            SqlStringBuilder builder = new SqlStringBuilder().Add(GetCreateTableKeyword(table))
                .Add(SqlString.WHITESPACE).Add(BuildCreateTableNameSqlString(table, defaultSchema))
                .Add(SqlString.WHITESPACE).Add(SqlString.OpenParen);

            bool first = true;
            foreach (SchemaColumn column in table.Columns)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }

                builder.Add(new DbObjectName(this, column.Name))
                    .Add(SqlString.WHITESPACE)
                    .Add(column.DriverDbType.ToString());

                if (column.CheckNullable(this))
                {
                    builder.Add(SqlString.WHITESPACE).Add(this.SqlStringOfNullColumn);
                }
                else
                {
                    builder.Add(" NOT NULL");
                    if (includeDefaultConstraint)
                    {
                        // 列默认值优先使用字段设定的初始值（EntityField.InitialValue），未设定时使用数据类型的空值
                        builder.Add(BuildCreateDefaultSqlString(table.Name, column.Name, DataTypes.ObjectToSql(column.DataType, column.DefaultValue)));
                    }
                }

                if (column.Name == table.KeyColumnName)
                {
                    if (IsSupportCreateTableInlinePrimaryKey)
                    {
                        builder.Add(" PRIMARY KEY");
                    }
                }
            }

            if (table.Uniques.Count > 0)
            {
                foreach(KeyValuePair<string, List<string>> uniqueNameAndColumns in table.Uniques)
                {
                    builder.Add(SqlString.CommaSpace)
                        .Add(CreateUniqueInCreateTable(uniqueNameAndColumns.Key, uniqueNameAndColumns.Value));
                }
            }

            SqlString beforeClosedParenSqlString = BuildCreateTableSqlStringBeforeClosedParen(table, defaultSchema, includeDefaultConstraint);
            if (beforeClosedParenSqlString != null)
            {
                builder.Add(beforeClosedParenSqlString);
            }

            builder.Add(SqlString.ClosedParen);

            SqlString suffix = BuildCreateTableSuffix(table);
            if (suffix != null)
            {
                builder.Add(suffix);
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 建表语句的关键字。临时表在部分数据库上需要不同的关键字。
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        protected virtual string GetCreateTableKeyword(SchemaTable table)
        {
            return "CREATE TABLE";
        }

        /// <summary>
        /// 建表语句右括号之后的后缀（例如 PostgreSQL 临时表的 ON COMMIT DROP）。
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        protected virtual SqlString BuildCreateTableSuffix(SchemaTable table)
        {
            return null;
        }

        /// <summary>
        /// 生成建表语句中的表名。
        /// 临时表的物理名由 <see cref="GetTableNameSql"/> 决定（例如 SQL Server 的 ## 前缀），
        /// 必须与后续 INSERT / 查询使用的名字保持一致，否则会建出普通表而插入临时表。
        /// </summary>
        /// <param name="table"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        protected virtual SqlString BuildCreateTableNameSqlString(SchemaTable table, string defaultSchema)
        {
            if (table.IsTemporary)
            {
                SqlStringBuilder builder = new SqlStringBuilder();
                builder.Add(new DbObjectName(this, GetTableNameSql(table)));
                return builder.ToSqlString();
            }

            return table.BuildNameSqlString(this, defaultSchema);
        }

        /// <summary>
        /// 创建唯一约束
        /// </summary>
        /// <param name="keyName"></param>
        /// <param name="columns"></param>
        /// <returns></returns>
        protected virtual SqlString CreateUniqueInCreateTable(string keyName, IList<string> columns)
        {
            SqlStringBuilder builder = new SqlStringBuilder()
                .Add("CONSTRAINT ").Add(QuoteName(keyName))
                .Add("UNIQUE (");

            bool first = true;
            foreach (string column in columns)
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
        protected virtual bool IsSupportCreateTableInlinePrimaryKey
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="defaultSchema"></param>
        /// <param name="includeDefaultConstraint"></param>
        /// <returns></returns>
        protected virtual SqlString BuildCreateTableSqlStringBeforeClosedParen(SchemaTable table, string defaultSchema, bool includeDefaultConstraint)
        {
            return null;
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
        public virtual SqlString BuildDropUniqueSqlString(string tableName, string uniqueName, string defaultSchema)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 增加唯一约束
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="uniqueName"></param>
        /// <param name="columnNames"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public virtual SqlString BuildAddUniqueSqlString(string tableName, string uniqueName, IList<string> columnNames, string defaultSchema)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region 新增、删除主键

        /// <summary>
        /// 生成删除主键的Sql语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public virtual SqlString BuildDropPrimaryKeySqlString(string tableName)
        {
            string primaryKeyName = GetDefaultPrimaryKeyName(tableName);
            return new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(new DbObjectName(this, tableName)).Add(" DROP CONSTRAINT ").Add(new DbObjectName(this, primaryKeyName))
                .ToSqlString();
        }

        /// <summary>
        /// 生成新增主键的Sql语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public virtual SqlString BuildAddPrimaryKeySqlString(string tableName, string columnName)
        {
            string primaryKeyName = GetDefaultPrimaryKeyName(tableName);
            return new SqlStringBuilder()
                .Add("ALTER TABLE ").Add(new DbObjectName(this, tableName)).Add(" ADD CONSTRAINT ")
                .Add(new DbObjectName(this, primaryKeyName)).Add(" PRIMARY KEY ")
                .Add("(").Add(new DbObjectName(this, columnName)).Add(")")
                .ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        private static string GetDefaultPrimaryKeyName(string tableName)
        {
            return "PK_" + tableName;
        }

        #endregion

        #region 新增、删除默认值

        /// <summary>
        /// 生成创建列默认值的脚本
        /// </summary>
        /// <returns></returns>
        public virtual SqlString BuildCreateDefaultSqlString(string tableName, string columnName, string defaultValue)
        {
            string constraint = GetDefaultConstraintName(tableName, columnName);
            return new SqlString($" CONSTRAINT {constraint} DEFAULT {defaultValue}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        protected static string GetDefaultConstraintName(string tableName, string columnName)
        {
            return tableName + "_" + columnName + "_default";
        }

        /// <summary>
        /// 生成删除默认值脚本
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public virtual SqlString BuildDropDefaultSqlString(string tableName, SchemaColumn column, string defaultSchema)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 是否支持修改已有列的默认值（支持时才会在架构同步中修正默认值差异）
        /// </summary>
        public virtual bool IsSupportAlterDefault
        {
            get { return false; }
        }

        /// <summary>
        /// 生成给已有列添加默认值的脚本（返回 null 表示不支持）
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="defaultValue">默认值 SQL</param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public virtual SqlString BuildAddDefaultSqlString(string tableName, string columnName, string defaultValue, string defaultSchema)
        {
            return null;
        }

        #endregion

        /// <summary>
        /// 未指定任何列时的插入语法
        /// </summary>
        public virtual string SqlStringOfInsertNoColumns
        {
            get { return "values ( )"; }
        }

        #region 获取删除表的语句

        /// <summary>
        /// 获取删除表的语句
        /// </summary>
        /// <param name="tableName">表名称</param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public virtual SqlString BuildDropTableSqlString(string tableName, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder().Add("DROP TABLE ");

            if (SupportsIfExistsBeforeTableName)
            {
                builder.Add("IF EXISTS ");
            }

            builder.Add(new DbObjectName(this, tableName));

            if (SupportsIfExistsAfterTableName)
            {
                builder.Add(" IF EXISTS ");
            }

            return builder.ToSqlString();
        }

        #endregion

        #region 获取更改表名称的语句

        /// <summary>
        /// 获取更改表名称的语句
        /// </summary>
        /// <param name="tableName">名称</param>
        /// <param name="newTableName">新的名称</param>
        /// <returns></returns>
        public virtual SqlString BuildRenameTableSqlString(string tableName, string newTableName)
        {
            throw new NotSupportedException();
        }

        #endregion

        #region 获取更改字段名称的语句

        /// <summary>
        /// 获取更改字段名称的语句
        /// </summary>
        /// <param name="tableName">表名称</param>
        /// <param name="columnName">字段名</param>
        /// <param name="destName">目标字段名</param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public virtual string BuildRenameColumnSqlString(string tableName, string columnName, string destName, string dataType)
        {
            throw new NotSupportedException();
        }

        #endregion

        #region 变更列数据类型

        /// <summary>
        /// 变更列数据类型语句
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="columnName"></param>
        /// <param name="columnType"></param>
        /// <param name="actualColumn">
        /// 数据库中该列的实际定义。多数数据库（SQL Server、PostgreSQL）的变更列类型语句只指定新类型、自动保留其它属性，
        /// 因此可以忽略；但 MySQL 的 MODIFY COLUMN 是「整列重定义」，必须据此重述 NOT NULL 与默认值。
        /// </param>
        /// <returns></returns>
        public virtual SqlString BuildAlterColumnTypeSqlString(string tableName, string columnName, DriverDbType columnType, SchemaColumn actualColumn = null)
        {
            throw new NotSupportedException();
        }

        /// <summary>
        /// 是否支持变更列数据类型
        /// </summary>
        public virtual bool IsSupportAlterColumnType
        {
            get { return true; }
        }

        #endregion

        #region 删除列

        /// <summary>
        /// 是否支持删除列
        /// </summary>
        public virtual bool IsSupportDropColumn
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="table"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        protected abstract SqlString BuildDropAllIndexWithColumnSqlString(string table, SchemaColumn column, string defaultSchema);

        /// <summary>
        /// 生成删除列语句。
        /// 各数据库差异很大：SQL Server 必须先删除索引与默认约束才能删列；PostgreSQL/MySQL 会自行处理索引；
        /// SQLite 不支持删列，只能整表重建；因此由各驱动自行实现，基类不再提供默认实现。
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public abstract SqlString BuildDropColumnSqlString(string tableName, SchemaColumn column, string defaultSchema);

        #endregion

        /// <summary>
        /// 是否支持语法 'drop table if exists NAME'
        /// </summary>
        protected virtual bool SupportsIfExistsBeforeTableName
        {
            get { return false; }
        }

        /// <summary>
        /// 是否支持语法 'drop table NAME if exists'
        /// </summary>
        protected virtual bool SupportsIfExistsAfterTableName
        {
            get { return false; }
        }

        /// <summary>
        /// 是否支持 <c>UNIQUE</c> 语法
        /// </summary>
        public virtual bool SupportsUnique
        {
            get { return true; }
        }

        /// <summary>
        /// 列允许为空时的标识
        /// </summary>
        public virtual string SqlStringOfNullColumn
        {
            get { return String.Empty; }
        }

        #region 变更表（增加列）

        /// <summary>
        /// 
        /// </summary>
        public virtual string SqlStringOfAddColumn
        {
            get { return "ADD COLUMN"; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="column"></param>
        /// <param name="defaultSchema"></param>
        /// <returns></returns>
        public virtual SqlString[] BuildAddColumnSqlStrings(string tableName, SchemaColumn column, string defaultSchema)
        {
            SqlStringBuilder builder = new SqlStringBuilder()
                // ALTER TABLE 表名
                .Add("ALTER TABLE ").Add(BuildTableNameSqlString(defaultSchema, tableName)).Add(SqlString.WHITESPACE)
                // ADD COLUMN 列名 数据类型
                .Add(SqlStringOfAddColumn).Add(SqlString.WHITESPACE)
                .Add(new DbObjectName(this, column.Name)).Add(SqlString.WHITESPACE).Add(column.DriverDbType.ToString());

            bool isNullable = column.CheckNullable(this);

            if (isNullable)
            {
                builder.Add(SqlString.WHITESPACE).Add(SqlStringOfNullColumn);
            }
            else
            {
                // 分布式情况下，必须为字段加默认值，因为各分布系统的表定义并不一定一致，不加入默认值，就可能导致插入失败
                builder.Add(BuildCreateDefaultSqlString(tableName, column.Name, DataTypes.ObjectToSql(column.DataType, column.DefaultValue)))
                    .Add(" NOT NULL");
            }

            return new SqlString[] { builder.ToSqlString() };
        }

        /// <summary>
        /// 是否支持新增列
        /// </summary>
        public virtual bool IsSupportAddColumn
        {
            get => true;
        }

        #endregion

        #region 索引

        /// <summary>
        /// 是否支持索引
        /// </summary>
        public virtual bool IsSupportIndex
        {
            get { return true; }
        }

        /// <summary>
        /// 获取指定表的索引
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public virtual IList<string> GetIndexes(IDao dao, string entityName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 按表清理旧索引
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityName"></param>
        /// <param name="prefix"></param>
        /// <param name="indexes"></param>
        public virtual void ClearIndexes(IDao dao, string entityName, string prefix, ICollection<EntityIndex> indexes)
        {
            HashSet<string> indexInApp = new HashSet<string>();
            foreach (EntityIndex entityIndex in indexes)
            {
                indexInApp.Add(entityIndex.PhysicalName);
            }

            List<string> sqls = new List<string>();

            foreach (string physicalIndexName in GetIndexes(dao, entityName))
            {
                // 避开手动创建的索引
                if (physicalIndexName.StartsWith(prefix) && !indexInApp.Contains(physicalIndexName))
                {
                    // 旧索引需要删除
                    sqls.Add(String.Format("DROP INDEX {0} ON {1}", QuoteName(physicalIndexName), QuoteName(entityName)));
                }
            }

            if (sqls.Count == 0)
            {
                // 没有发生变化
                return;
            }

            DaoImpl daoImpl = (DaoImpl)dao;
            IDbCommand command = daoImpl.Batcher.PrepareCommand(String.Empty);
            try
            {
                foreach (string sql in sqls)
                {
                    command.CommandText = sql;
                    command.CommandType = CommandType.Text;
                    try
                    {
                        daoImpl.Batcher.ExecuteNonQuery(command);
                    }
                    catch (QueryException ex)
                    {
                        throw new QueryException(string.Format("Execute SQL error: \"{0}\".", sql), ex);
                    }
                }
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
            }
        }

        /// <summary>
        /// 确保索引创建（删除旧索引，创建新索引）
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityIndex"></param>
        /// <returns>执行创建</returns>
        public virtual bool EnsureBuildIndex(IDao dao, EntityIndex entityIndex)
        {
            IList<string> physicalIndexNames = GetIndexes(dao, entityIndex.EntityName);

            List<string> sqls = new List<string>();

            bool existed = false;
            foreach(string physicalIndexName in physicalIndexNames)
            {
                if (string.Equals(physicalIndexName, entityIndex.PhysicalName, StringComparison.OrdinalIgnoreCase))
                {
                    // 索引已建立
                    existed = true;
                }
            }

            if (!existed)
            {
                // 索引不存在，则建立
                sqls.Add(BuildCreateIndexSqlString(dao, entityIndex));
            }

            if (sqls.Count == 0)
            {
                // 没有发生变化
                return false;
            }

            DaoImpl daoImpl = (DaoImpl)dao;
            IDbCommand command = daoImpl.Batcher.PrepareCommand(String.Empty);
            try
            {
                foreach (string sql in sqls)
                {
                    command.CommandText = sql;
                    command.CommandType = CommandType.Text;
                    try
                    {
                        daoImpl.Batcher.ExecuteNonQuery(command);
                    }
                    catch (QueryException ex)
                    {
                        throw new QueryException(string.Format("Execute SQL error: \"{0}\".", sql), ex);
                    }
                }
            }
            finally
            {
                daoImpl.Batcher.CloseCommand(command);
            }

            return !existed;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="entityIndex"></param>
        /// <returns></returns>
        protected virtual string BuildCreateIndexSqlString(IDao dao,EntityIndex entityIndex)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region 数据库版本获取（有缓存）

        private string dbVersionString = null;
        private Version dbVersion = null;

        /// <summary>
        /// 获取数据库版本的文本形式
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public string GetDbVersionString(IDao dao)
        {
            if (dbVersionString != null)
            {
                return dbVersionString;
            }
            return (dbVersionString = QueryDbVersionStringImpl(dao));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        protected abstract string QueryDbVersionStringImpl(IDao dao);

        /// <summary>
        /// 获取数据库版本
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public Version GetDbVersion(IDao dao)
        {
            if (dbVersion != null)
            {
                return dbVersion;
            }
            return (dbVersion = ParseDbVersionString(GetDbVersionString(dao)));
        }

        /// <summary>
        /// 分析数据库版本
        /// </summary>
        /// <param name="versionString"></param>
        /// <returns></returns>
        protected abstract Version ParseDbVersionString(string versionString);

        #endregion

        #region 数据架构获取

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public SchemaTable GetSchemaTable(IDao dao, string tableName)
        {
            ICollection<SchemaTable> tables = GetSchemaTables(dao);
            return tables.FirstOrDefault(st => st.Name == tableName, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public abstract ICollection<SchemaTable> GetSchemaTables(IDao dao);

        #endregion

        #endregion

        #region 数据库维护

        /// <summary>
        /// 获取数据库名称
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public abstract string GetDbName(IDao dao);

        /// <summary>
        /// 获取数据库大小
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public abstract long GetDbSize(IDao dao);

        /// <summary>
        /// 获取指定表信息
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public virtual TableInfo GetTableInfo(IDao dao, string tableName)
        {
            return null;
        }

        #endregion

        #region 全局数据库维护（创建库、用户、赋权等）

        /// <summary>
        /// 检查当前用户是否是超级用户
        /// </summary>
        /// <param name="dao"></param>
        /// <returns></returns>
        public virtual bool IsGlobalSuperUser(IDao dao)
        {
            return false;
        }

        /// <summary>
        /// 创建数据库
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="database"></param>
        public virtual void CreateDatabase(IDao dao, string database)
        {
        }

        /// <summary>
        /// 创建指定数据库的超级用户
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="database"></param>
        /// <param name="user"></param>
        /// <param name="password"></param>
        public virtual void CreateSuperUser(IDao dao, string database, string user, string password)
        {
        }

        /// <summary>
        /// 创建指定数据库的普通用户
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="database"></param>
        /// <param name="user"></param>
        /// <param name="password"></param>
        public virtual void CreateUser(IDao dao, string database, string user, string password)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="outputFilePath"></param>
        public virtual void BackupDatabase(IDao dao, string userName, string password, string outputFilePath)
        {
        }

        #endregion

        #region 静态工具方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="databaseType"></param>
        /// <returns></returns>
        internal static AbstractDriver Create(Kernel kernel, DatabaseType databaseType)
        {
            AbstractDriver driver;
            switch (databaseType)
            {
                case DatabaseType.PostgreSql:
                    driver = new PostgreSqlDriver();
                    break;

                case DatabaseType.OpenGauss:
                    driver = new OpenGaussDriver();
                    break;

                case DatabaseType.MsSql:
                    driver = new MsSqlDriver();
                    break;

                case DatabaseType.MySql:
                    driver = new MySqlDriver();
                    break;

                case DatabaseType.Sqlite:
                    driver = new SqliteDriver();
                    break;

                default:
                    throw new NotSupportedException(databaseType.ToString());
            }

            driver.Initialize(kernel);
            return driver;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="databaseType"></param>
        /// <returns></returns>
        public static AbstractConnectionString CreateConnectionString(DatabaseType databaseType)
        {
            switch (databaseType)
            {
                case DatabaseType.PostgreSql:
                    return new PostgreSqlConnectionString();

                case DatabaseType.OpenGauss:
                    return new OpenGaussConnectionString();

                case DatabaseType.MsSql:
                    return new MsSqlConnectionString();

                case DatabaseType.MySql:
                    return new MySqlConnectionString();

                default:
                    throw new NotSupportedException(databaseType.ToString());
            }
        }

        /// <summary>
        /// 获取当前数据库连接
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static AbstractConnectionString GetCurrent(IRunningContext runningContext)
        {
            AbstractConnectionString connectionString = CreateConnectionString(runningContext.Actuator<IDao>().Driver.DatabaseType);
            connectionString.Load(runningContext.Service<IEntityService>().Configurator.ConfigurationSection.ConnectionString.GetValue());
            return connectionString;
        }

        #endregion
    }
}