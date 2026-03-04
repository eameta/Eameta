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
    [ExpressionSqlAdapter( typeof( NotExpression ) )]
    sealed class NotExpressionSqlAdapter: AbstractExpressionSqlAdapter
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
            NotExpression not = (NotExpression)expression;

            SqlString left = ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, not.Left);
            // 判断是否为空，避免出现错误语法
            if (left.IsEmpty)
            {
                return left;
            }

            return new SqlStringBuilder(5)
                .Add("NOT")
                .Add(SqlString.WHITESPACE)
                .Add(SqlString.OpenParen)
                .Add(left)
                .Add(SqlString.ClosedParen)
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
            NotExpression not = (NotExpression)expression;

            List<TypedValue> results = new List<TypedValue>();
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, not.Left));

            return results;
        }
    }
}
