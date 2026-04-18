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

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// <see cref="SqlString"/> 构建工具基类
    /// </summary>
    internal abstract class AbstractSqlStringBuilder
    {
        /// <summary>
        /// 将列名称和其相对应的列数据组装成Where语句。
        /// </summary>
        /// <param name="columnNames"></param>
        /// <param name="columnValues"></param>
        /// <returns></returns>
        protected static SqlString ToWhereString( string[] columnNames, object[] columnValues )
        {
            return ToWhereString(columnNames, columnValues, " = ");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="paramater"></param>
        /// <param name="operator"></param>
        /// <returns></returns>
        protected static SqlString ToWhereString(string columnName, SqlParameter paramater, string @operator)
        {
            return ToWhereString(null, new string[] { columnName }, new object[] { paramater }, @operator);
        }

        /// <summary>
        /// 生成 Where 子句。
        /// </summary>
        /// <param name="tableAlias"></param>
        /// <param name="columnName"></param>
        /// <param name="paramater"></param>
        /// <returns></returns>
        protected static SqlString ToWhereString(string tableAlias, string columnName, SqlParameter paramater)
        {
            return ToWhereString(tableAlias, new string[] { columnName }, new object[] { paramater });
        }

        /// <summary>
        /// 将列名称和其相对应的列数据组装成Where语句。
        /// </summary>
        /// <param name="tableAlias"></param>
        /// <param name="columnNames"></param>
        /// <param name="columnValues"></param>
        /// <returns></returns>
        protected static SqlString ToWhereString(string tableAlias, string[] columnNames, object[] columnValues)
        {
            return ToWhereString(tableAlias, columnNames, columnValues, " = ");
        }

        /// <summary>
        /// 将列名称和其相对应的列数据组装成Where语句。
        /// </summary>
        /// <param name="columnNames"></param>
        /// <param name="columnValues"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        protected static SqlString ToWhereString(string[] columnNames, object[] columnValues, string op)
        {
            return ToWhereString(null, columnNames, columnValues, op );
        }

        /// <summary>
        /// 将列名称和其相对应的列数据组装成Where语句。
        /// </summary>
        /// <param name="tableAlias"></param>
        /// <param name="columnNames"></param>
        /// <param name="columnValues"></param>
        /// <param name="op"></param>
        /// <returns></returns>
        protected static SqlString ToWhereString(string tableAlias, string[] columnNames, object[] columnValues, string op)
        {
            SqlStringBuilder builder = new SqlStringBuilder( ( columnNames.Length * 2 ) + 5 );

            bool andNeeded = false;
            for( int i = 0; i < columnNames.Length; i++ )
            {
                if( andNeeded )
                {
                    builder.Add( " AND " );
                }
                andNeeded = true;

                string columnName = columnNames[i];
                if( String.IsNullOrEmpty( tableAlias ) )
                {
                    builder.Add(new DbObjectName(columnName));
                }
                else
                {
                    builder.Add(tableAlias).Add(SqlString.DOT).Add(new DbObjectName(columnName));
                }

                builder.Add( op );

                if( columnValues[i] is SqlParameter )
                {
                    builder.Add( (SqlParameter)columnValues[i] );
                }
                else
                {
                    builder.Add( (string)columnValues[i] );
                }
            }

            return builder.ToSqlString();
        }
    }
}