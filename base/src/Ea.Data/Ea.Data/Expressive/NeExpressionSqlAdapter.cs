using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof( NeExpression ) )]
    sealed class NeExpressionSqlAdapter: AbstractExpressionSqlAdapter
    {
        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override DataType GetDataType( IDaoFactory factory, ICriteria criteria, Expression expression )
        {
            return BooleanType.Default;
        }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override SqlString ToSqlString( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
            NeExpression ne = (NeExpression)expression;

            return new SqlStringBuilder(5)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, ne.Left))
                .Add(SqlString.WHITESPACE)
                .Add("<>")
                .Add(SqlString.WHITESPACE)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, ne.Right))
                .ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override ICollection<TypedValue> GetTypedValues( IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression )
        {
            NeExpression ne = (NeExpression)expression;

            List<TypedValue> results = new List<TypedValue>();
            results.AddRange( ExpressionSqlAdapterManager.GetTypedValues( factory, criteria, options, ne.Left ) );
            results.AddRange( ExpressionSqlAdapterManager.GetTypedValues( factory, criteria, options, ne.Right ) );

            return results;
        }
    }
}
