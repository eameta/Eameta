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

using System.Collections;
using System.Collections.Generic;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 简单数据查询语句生成工具
    /// </summary>
    internal sealed class SqlStringOfSimpleSelectBuilder : AbstractSqlStringBuilder
    {
        private readonly string tableName;
        private readonly List<Duality<object, string>> columns = new List<Duality<object, string>>();
        private readonly ArrayList where = new ArrayList();
        private string forUpdateFragment;
        private string orderBy;

        /// <summary>
        /// 简单数据查询语句生成工具
        /// </summary>
        /// <param name="tableName"></param>
        public SqlStringOfSimpleSelectBuilder(string tableName)
        {
            this.tableName = tableName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder AddColumn(SqlString columnName)
        {
            columns.Add(new Duality<object, string>(columnName, null));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder AddColumn(string columnName)
        {
            columns.Add(new Duality<object, string>(new DbObjectName(columnName), null));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder AddColumn(string columnName, string alias)
        {
            columns.Add(new Duality<object, string>(new DbObjectName(columnName), alias));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnNames"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder AddColumns(string[] columnNames)
        {
            for (int i = 0; i < columnNames.Length; i++)
            {
                AddColumn(columnNames[i]);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnNames"></param>
        /// <param name="aliases"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder AddColumns(string[] columnNames, string[] aliases)
        {
            for (int i = 0; i < columnNames.Length; i++)
            {
                AddColumn(columnNames[i], aliases[i]);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder SetIdentityColumn(string name, DataType dataType)
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(name, dataType);
            where.Add(ToWhereString(name, sqlParameter, " = "));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="dataType"></param>
        /// <param name="operator"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder AddWhereFragment(string columnName, DataType dataType, string @operator)
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(columnName, dataType);
            where.Add(ToWhereString(columnName, sqlParameter, @operator));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fragment"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder SetForUpdateFragment(string fragment)
        {
            forUpdateFragment = fragment;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlString"></param>
        /// <returns></returns>
        public SqlStringOfSimpleSelectBuilder SetOrderBy(string sqlString)
        {
            orderBy = sqlString;
            return this;
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            SqlStringBuilder sqlBuilder = new SqlStringBuilder();

            sqlBuilder.Add("SELECT ");
            bool first = true;
            for (int i = 0; i < columns.Count; i++)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    sqlBuilder.Add(SqlString.CommaSpace);
                }

                Duality<object, string> column = columns[i];
                sqlBuilder.AddObject(column.One);
                if (column.Two != null)
                {
                    sqlBuilder.Add(" AS ").Add(column.Two);
                }
            }

            sqlBuilder.Add(" FROM ")
                .Add(new DbObjectName(tableName))
                .Add(" WHERE ");

            if (where.Count > 1)
            {
                sqlBuilder.Add((SqlString[]) where.ToArray(typeof (SqlString)), null, "AND", null, false);
            }
            else
            {
                sqlBuilder.Add((SqlString) where[0], null, null, null, false);
            }

            if (forUpdateFragment != null)
            {
                sqlBuilder.Add(SqlString.WHITESPACE).Add(forUpdateFragment);
            }

            if (orderBy != null)
            {
                sqlBuilder.Add(SqlString.WHITESPACE).Add(orderBy);
            }

            return sqlBuilder.ToSqlString();
        }
    }
}