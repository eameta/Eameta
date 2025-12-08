using System.Collections.Generic;
using Ea.Data.Primitive;
using Ea.Data.SqlCommand;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [ExpressionSqlAdapter(typeof (DecimalExpression))]
    internal sealed class DecimalExpressionSqlAdapter : AbstractExpressionSqlAdapter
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
            DecimalExpression decimalExpression = (DecimalExpression)expression;
            return DecimalType.Create(decimalExpression.Value);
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
            DecimalExpression decimalExpression = (DecimalExpression)expression;
            SqlParameter sqlParameter = SqlParameter.GenerateParameter(null, DecimalType.Create(decimalExpression.Value));
            SqlStringBuilder builder = new SqlStringBuilder();
            builder.Add(sqlParameter);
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
        protected override ICollection<TypedValue> GetTypedValues(IDaoFactory factory, ICriteria criteria, SqlOptions options, Expression expression)
        {
            DecimalExpression decimalExpression = (DecimalExpression) expression;
            return new TypedValue[]
                         {
                             new TypedValue(DecimalType.Create(decimalExpression.Value), decimalExpression.Value)
                         };
        }
    }
}