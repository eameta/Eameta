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
    [ExpressionSqlAdapter( typeof(AndIfExpression) )]
    sealed class AndIfExpressionSqlAdapter: AbstractExpressionSqlAdapter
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
            List<SqlString> sqlStrings = new List<SqlString>();
            foreach (Expression child in expression.Children)
            {
                if (child is CaseExpression _case)
                {
                    if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
                    {
                        sqlStrings.Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, _case.Expression));
                    }
                }
                else
                {
                    sqlStrings.Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, child));
                }
            }

            if (sqlStrings.Count == 0)
            {
                return SqlString.Empty;
            }
            else if (sqlStrings.Count == 1)
            {
                return sqlStrings[0];
            }

            SqlStringBuilder builder = new SqlStringBuilder(5);
            for (int i = 0; i < sqlStrings.Count; i++)
            {
                if (i != 0)
                {
                    builder.Add(SqlString.WHITESPACE).Add("AND").Add(SqlString.WHITESPACE);
                }
                builder.Add(sqlStrings[i]);
            }
            return builder.ToSqlString();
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
            List<TypedValue> typedValues = new List<TypedValue>();
            foreach (Expression child in expression.Children)
            {
                if (child is CaseExpression _case)
                {
                    if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
                    {
                        typedValues.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, _case.Expression));
                    }
                }
                else
                {
                    typedValues.AddRange(ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, child));
                }
            }
            return typedValues;
        }
    }
}
