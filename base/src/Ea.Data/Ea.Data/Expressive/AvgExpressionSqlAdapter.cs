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
    [ExpressionSqlAdapter( typeof(AvgExpression) )]
    sealed class AvgExpressionSqlAdapter: AbstractExpressionSqlAdapter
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
            return ExpressionSqlAdapterManager.GetDataType(factory, criteria, ((AvgExpression)expression).Argument);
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
            AvgExpression current = (AvgExpression)expression;

            return new SqlStringBuilder(4)
                .Add("AVG")
                .Add(SqlString.OpenParen)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, current.Argument))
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
            AvgExpression current = (AvgExpression)expression;

            List<TypedValue> results = new List<TypedValue>();
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, current.Argument));

            return results;
        }
    }
}
