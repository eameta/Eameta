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
using Ea.Expressive;
using Ea.Data.Expressive;

namespace Ea.Data.SqlCommand
{
    /// <summary>
    /// 分组子句
    /// </summary>
    public sealed class GroupByFragment
    {
        private readonly List<SqlString> list = new List<SqlString>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <param name="sqlOptions"></param>
        public void Add( IRunningContext runningContext, IDaoFactory factory, ICriteria criteria, Expression expression, SqlOptions sqlOptions )
        {
            if ( factory == null )
            {
                throw new ArgumentNullException( "factory" );
            }
            if ( criteria == null )
            {
                throw new ArgumentNullException( "criteria" );
            }
            if ( expression == null )
            {
                throw new ArgumentNullException( "expression" );
            }
            list.Add( ExpressionSqlAdapterManager.ToSqlString( factory, criteria, sqlOptions.AsValue(), expression ) );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public SqlString ToSqlString()
        {
            SqlStringBuilder builder = new SqlStringBuilder();

            bool first = true;
            foreach ( SqlString item in list )
            {
                if ( first )
                {
                    first = false;
                }
                else
                {
                    builder.Add( SqlString.CommaSpace );
                }

                builder.Add( item );
            }

            return builder.ToSqlString();
        }
    }
}
