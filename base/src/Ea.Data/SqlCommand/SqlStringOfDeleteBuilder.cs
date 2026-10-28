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
using System.Collections;
using Ea.Data.Driver;
using Ea.Data.Primitive;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 删除语句构建工具
    /// </summary>
    internal sealed class SqlStringOfDeleteBuilder : AbstractSqlStringBuilder
    {
        private string tableName;
        private readonly ArrayList where = new ArrayList();

        /// <summary>
        /// 删除语句构建工具
        /// </summary>
        /// <param name="tableName"></param>
        public SqlStringOfDeleteBuilder( string tableName )
        {
            this.tableName = tableName;
        }

        /// <summary>
        /// 设置数据表名称
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfDeleteBuilder SetTableName( string value )
        {
            tableName = value;
            return this;
        }

        /// <summary>
        /// 设置标识列
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public SqlStringOfDeleteBuilder SetIdentityColumn( string columnName, DataType dataType )
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter( columnName, dataType );
            where.Add( ToWhereString( new string[]{ columnName }, new object[]{ sqlParameter } ) );
            return this;
        }

        /// <summary>
        /// 添加 Where 子句
        /// </summary>
        /// <param name="columnName"></param>
        /// <param name="dataType"></param>
        /// <param name="operator"></param>
        /// <returns></returns>
        public SqlStringOfDeleteBuilder AddWhereFragment( string columnName, DataType dataType, string @operator )
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter( columnName, dataType );
            where.Add( ToWhereString( columnName, sqlParameter, @operator ) );
            return this;
        }

        /// <summary>
        /// 添加 Where 子句
        /// </summary>
        /// <param name="whereSqlString"></param>
        /// <returns></returns>
        public SqlStringOfDeleteBuilder AddWhereFragment( string whereSqlString )
        {
            if( !String.IsNullOrEmpty( whereSqlString ) )
            {
                where.Add( new SqlString( whereSqlString ) );
            }
            return this;
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            if( where.Count <= 0 )
            {
                return new SqlString("TRUNCATE TABLE ", new DbObjectName(tableName));
            }

            SqlStringBuilder builder = new SqlStringBuilder();

            builder.Add("DELETE FROM ")
                .Add(new DbObjectName(tableName))
                .Add(" WHERE ");

            if( where.Count > 1 )
            {
                builder.Add( (SqlString[])where.ToArray( typeof(SqlString) ), null, "AND", null, false );
            }
            else
            {
                builder.Add( (SqlString)where[0], null, null, null, false );
            }

            return builder.ToSqlString();
        }
    }
}