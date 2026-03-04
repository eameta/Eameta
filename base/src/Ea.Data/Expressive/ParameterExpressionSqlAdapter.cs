using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter( typeof( ParameterExpression ) )]
    sealed class ParameterExpressionSqlAdapter: AbstractExpressionSqlAdapter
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
            ParameterExpression parameterExpression = (ParameterExpression) expression;
            IRunningContext runningContext = criteria.Dao.RunningContext;
            IParameter parameter = criteria.ExpressionContext.Resource.Parameters.Get(runningContext, parameterExpression.Name);
            return parameter.GetDataType(runningContext);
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
            ParameterExpression parameterExpression = (ParameterExpression)expression;
            IRunningContext runningContext = criteria.Dao.RunningContext;
            IParameter parameter = criteria.ExpressionContext.Resource.Parameters.Get(runningContext, parameterExpression.Name);
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(null, parameter.GetDataType(runningContext));
            return new SqlStringBuilder().Add(sqlParameter).ToSqlString();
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
            ParameterExpression parameterExpression = (ParameterExpression)expression;
            IRunningContext runningContext = criteria.Dao.RunningContext;
            IParameter parameter = criteria.ExpressionContext.Resource.Parameters.Get(runningContext, parameterExpression.Name);
            object value = parameter.GetValue(runningContext, criteria.ExpressionContext);
            return new TypedValue[]
                         {
                             new TypedValue(parameter.GetDataType(runningContext), value)
                         };
        }
    }
}
