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
    [ExpressionSqlAdapter( typeof( StringContainsExpression ) )]
    sealed class StringContainsExpressionSqlAdapter : AbstractExpressionSqlAdapter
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
            StringContainsExpression stringContains = (StringContainsExpression) expression;
            return new SqlStringBuilder(9)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, stringContains.Text))
                .Add(SqlString.WHITESPACE)
                .Add("LIKE")
                .Add(SqlString.WHITESPACE)
                .Add(factory.Driver.GetStringSql("%"))
                .Add(factory.Driver.StringConcatOperator)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, stringContains.Target))
                .Add(factory.Driver.StringConcatOperator)
                .Add(factory.Driver.GetStringSql("%"))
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
        protected override ICollection<TypedValue> GetTypedValues(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            StringContainsExpression stringContains = (StringContainsExpression)expression;
            List<TypedValue> results = new List<TypedValue>();
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, stringContains.Text));
            results.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, stringContains.Target));
            return results;
        }
    }
}
