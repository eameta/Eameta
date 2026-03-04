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
