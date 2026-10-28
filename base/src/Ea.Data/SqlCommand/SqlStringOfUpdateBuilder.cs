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

using Ea.Data.Driver;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 更新语句构建工具
    /// </summary>
    internal sealed class SqlStringOfUpdateBuilder : AbstractSqlStringBuilder
    {
        private readonly string tableName;
        private readonly ArrayList columnNames = new ArrayList();
        private readonly ArrayList columnValues = new ArrayList();
        private readonly ArrayList where = new ArrayList();
        private readonly ArrayList returns = new ArrayList();

        /// <summary>
        /// 更新语句构建工具
        /// </summary>
        /// <param name="tableName"></param>
        public SqlStringOfUpdateBuilder(string tableName)
        {
            this.tableName = tableName;
        }

        /// <summary>
        /// 设置标识列
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder SetIdentityColumn(string columnName, DataType dataType)
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(columnName, dataType);
            where.Add(ToWhereString(new string[] { columnName }, new object[] { sqlParameter }));
            return this;
        }

        /// <summary>
        /// 加入一个数据列
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="type"></param>
        /// <param name="isOffset"></param>
        /// <param name="isCheckVersion"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddColumn(string columnName, DataType type, bool isOffset, bool isCheckVersion)
        {
            columnNames.Add(new DbObjectName(columnName));
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(columnName, type);
            if (isOffset)
            {
                columnValues.Add(new SqlString(new DbObjectName(columnName), " + ", sqlParameter));
            }
            else
            {
                columnValues.Add(sqlParameter);
            }

            if (isCheckVersion)
            {
                AddWhereFragment(columnName, type, " = ");
            }

            return this;
        }

        /// <summary>
        /// 加入一个数据列
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="valueSqlString"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddColumn(string columnName, string valueSqlString)
        {
            columnNames.Add(new DbObjectName(columnName));
            columnValues.Add(valueSqlString);
            return this;
        }

        /// <summary>
        /// 加入一个数据列
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="valueSqlString"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddColumn(string columnName, SqlString valueSqlString)
        {
            columnNames.Add(new DbObjectName(columnName));
            columnValues.Add(valueSqlString);
            return this;
        }

        /// <summary>
        /// 将列添加到 <c>WHERE</c> 子句中。
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="dataType"></param>
        /// <param name="operator">运算子</param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddWhereFragment(string columnName, DataType dataType, string @operator)
        {
            if (!String.IsNullOrEmpty(columnName))
            {
                SqlParameter sqlParameter = SqlParameter.GenerateParameter(columnName, dataType);
                where.Add(ToWhereString(columnName, sqlParameter, @operator));
            }

            return this;
        }

        /// <summary>
        /// 加入一个 <c>Where</c> 语句片断
        /// </summary>
        /// <param name="whereSql"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddWhereFragment(SqlString whereSql)
        {
            if (whereSql != null)
            {
                where.Add(whereSql);
            }

            return this;
        }

        /// <summary>
        /// 加入一个 <c>Where</c> 语句片断
        /// </summary>
        /// <param name="whereSql"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddWhereFragment(string whereSql)
        {
            if (!String.IsNullOrEmpty(whereSql))
            {
                where.Add(new SqlString(whereSql));
            }

            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public ReturningType ReturningType
        {
            get;
            set;
        }

        /// <summary>
        /// 加入返回值
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public SqlStringOfUpdateBuilder AddReturn(string columnName)
        {
            returns.Add(new DbObjectName(columnName));
            return this;
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <param name="select"></param>
        /// <param name="tableAlias">表别名（为空时使用表名）</param>
        /// <returns></returns>
        /// <remarks>
        /// 使用表别名是为了避免出现表不明确的错误，如果直接使用表名，
        /// 否则在使用了INNER JOIN时，就可能出现“某某表不明确”的错误。
        /// </remarks>
        public SqlString ToSqlString(SqlString select, string tableAlias)
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            BuildUpdateSet(builder, tableAlias ?? tableName);
            BuildReturning(builder);
            builder.Add(select);
            return builder.ToSqlString();
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            SqlStringBuilder builder = new SqlStringBuilder();
            BuildUpdateSet(builder, tableName);

            BuildReturning(builder);

            bool first = true;
            if (where.Count > 0)
            {
                builder.Add(" WHERE ");
                foreach (SqlString whereString in where)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(" AND ");
                    }

                    builder.Add(whereString, null, null, null, false);
                }
            }

            return builder.ToSqlString();
        }

        /// <summary>
        /// 加入UPDATE ... SET ... 部分语句
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="tableOrAlias"></param>
        private void BuildUpdateSet(SqlStringBuilder builder, string tableOrAlias)
        {
            builder.Add("UPDATE ")
                .Add(new DbObjectName(tableOrAlias))
                .Add(" SET ");

            bool first = true;
            for (int i = 0; i < columnNames.Count; i++)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Add(SqlString.CommaSpace);
                }

                builder.AddObject(columnNames[i]).Add(" = ").AddObject(columnValues[i]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="builder"></param>
        private void BuildReturning(SqlStringBuilder builder)
        {
            if (returns.Count == 0)
            {
                return;
            }

            builder.Add(SqlString.WHITESPACE);

            if (ReturningType == ReturningType.Returning)
            {
                builder.Add("RETURNING ");
                bool first = true;
                foreach (object item in returns)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(SqlString.CommaSpace);
                    }
                    builder.AddObject(item);
                }
            }
            else if (ReturningType == ReturningType.OutputInserted)
            {
                builder.Add("OUTPUT ");
                bool first = true;
                foreach (object item in returns)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(SqlString.CommaSpace);
                    }
                    builder.Add("INSERTED.").AddObject(item);
                }
            }
            else if (ReturningType == ReturningType.ReturningOracle)
            {
                builder.Add("RETURNING ");
                bool first = true;
                foreach (object item in returns)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        builder.Add(SqlString.CommaSpace);
                    }
                    builder.AddObject(item).Add(" INTO :variable");
                }
            }
        }
    }
}