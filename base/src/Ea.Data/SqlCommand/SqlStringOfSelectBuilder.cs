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
using Ea.Data.Primitive;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 查询语句生成工具
    /// </summary>
    internal sealed class SqlStringOfSelectBuilder : AbstractSqlStringBuilder
    {
        private string selectClauseString;
        private SqlString selectClause;

        private SqlString fromClause;
        private SqlString outerJoinsAfterFrom;
        private SqlString whereClause;

        private SqlString orderByClause;
        private SqlString groupByClause;

        private bool distinct;

        /// <summary>
        /// 设置 <c>FROM</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetFromClause( string value )
        {
            fromClause = new SqlString( value );
            return this;
        }

        /// <summary>
        /// 设置 <c>FROM</c> 子句。
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="alias"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetFromClause( string tableName, string alias )
        {
            fromClause = new SqlString( tableName + " " + alias );
            return this;
        }

        /// <summary>
        /// 设置 <c>FROM</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetFromClause( SqlString value )
        {
            fromClause = value;
            return this;
        }

        /// <summary>
        /// 设置 <c>ORDER BY</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetOrderByClause( SqlString value )
        {
            orderByClause = value;
            return this;
        }

        /// <summary>
        /// 设置 <c>GROUP BY</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetGroupClause( SqlString value )
        {
            groupByClause = value;
            return this;
        }

        /// <summary>
        /// 设置 <c>SELECT</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetSelectClause( string value )
        {
            selectClauseString = value;
            return this;
        }

        /// <summary>
        /// 设置 <c>SELECT</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetSelectClause( SqlString value )
        {
            selectClause = value;
            return this;
        }

        /// <summary>
        /// 设置 <c>OUTHER JOIN</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetOuterJoins( SqlString value )
        {
            outerJoinsAfterFrom = value;

            return this;
        }

        /// <summary>
        /// 设置 <c>WHERE</c> 子句
        /// </summary>
        /// <param name="tableAlias"></param>
        /// <param name="columnName"></param>
        /// <param name="whereType"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetWhereClause( string tableAlias, string columnName, DataType whereType )
        {
            SqlParameter sqlParameter = SqlParameter.GenerateParameter( tableAlias, columnName, whereType );
            return SetWhereClause( ToWhereString( tableAlias, columnName, sqlParameter ) );
        }

        /// <summary>
        /// 设置 <c>WHERE</c> 子句。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SqlStringOfSelectBuilder SetWhereClause( SqlString value )
        {
            whereClause = value;
            return this;
        }

        /// <summary>
        /// 是否清除重复项
        /// </summary>
        public bool Distinct
        {
            get { return distinct; }
            set { distinct = value; }
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            return ToSqlString( true, false );
        }

        /// <summary>
        /// 建立 <see cref="SqlString"/> 对象。
        /// </summary>
        /// <param name="includeSelectClause">包含SELECT子句</param>
        /// <param name="withoutSelectFrom">包含FROM子句</param>
        /// <returns></returns>
        public SqlString ToSqlString( bool includeSelectClause, bool withoutSelectFrom )
        {
            SqlStringBuilder builder = new SqlStringBuilder( 10 );

            if ( !withoutSelectFrom )
            {
                if ( includeSelectClause )
                {
                    builder.Add( "SELECT " );

                    if ( distinct )
                    {
                        builder.Add( "DISTINCT " );
                    }

                    if ( selectClause != null )
                    {
                        builder.Add( selectClause );
                    }
                    else if ( !String.IsNullOrEmpty( selectClauseString ) )
                    {
                        builder.Add( selectClauseString );
                    }
                    else
                    {
                        throw new EaException();
                    }
                }

                // 不包含FROM子句的情况下，也不可能含有JOIN子句
                builder.Add( " FROM " ).Add( fromClause ).Add( outerJoinsAfterFrom );
            }

            if ( whereClause != null && !whereClause.IsEmpty )
            {
                builder.Add( Environment.NewLine )
                    .Add( "WHERE " )
                    .Add( whereClause );
            }

            if ( groupByClause != null && !groupByClause.IsEmpty )
            {
                builder.Add( Environment.NewLine )
                    .Add( "GROUP BY " )
                    .Add( groupByClause );
            }

            if ( orderByClause != null && !orderByClause.IsEmpty )
            {
                builder.Add( Environment.NewLine )
                    .Add( "ORDER BY " )
                    .Add( orderByClause );
            }

            return builder.ToSqlString();
        }
    }
}