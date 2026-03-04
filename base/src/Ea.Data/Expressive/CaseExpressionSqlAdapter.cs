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
    [ExpressionSqlAdapter( typeof(CaseExpression) )]
    sealed class CaseExpressionSqlAdapter: AbstractExpressionSqlAdapter
    {
        /// <summary>
        /// 获取基础数据类型
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override DataType GetDataType(IDaoFactory factory, ICriteria criteria, Expression expression)
        {
            CaseExpression _case = (CaseExpression)expression;
            return ExpressionSqlAdapterManager.GetDataType(factory, criteria, _case.Expression);
        }

        /// <summary>
        /// 生成SQL语句
        /// </summary>
        /// <param name="factory"></param>
        /// <param name="criteria"></param>
        /// <param name="options"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override SqlString ToSqlString(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            CaseExpression _case = (CaseExpression)expression;
            if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
            {
                return ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, _case.Expression);
            }
            return SqlString.Empty;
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
            CaseExpression _case = (CaseExpression)expression;
            if (_case.Condition.Evaluate<bool>(criteria.Dao.RunningContext, criteria.ExpressionContext))
            {
                return ExpressionSqlAdapterManager.GetTypedValues(factory, criteria, options, _case.Expression);
            }
            return new List<TypedValue>();
        }
    }
}
