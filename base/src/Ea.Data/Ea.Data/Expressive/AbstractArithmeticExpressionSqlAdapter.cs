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
    abstract class AbstractArithmeticExpressionSqlAdapter : AbstractExpressionSqlAdapter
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
            ArithmeticExpression arithmetic = (ArithmeticExpression)expression;
            DataType left = ExpressionSqlAdapterManager.GetDataType(factory, criteria, arithmetic.Left);
            DataType right = ExpressionSqlAdapterManager.GetDataType(factory, criteria, arithmetic.Right);
            if (left.PrecisionBased)
            {
                return left;
            }
            else if (right.PrecisionBased)
            {
                return right;
            }
            else
            {
                return left;
            }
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
            ArithmeticExpression arithmetic = (ArithmeticExpression)expression;
            return new SqlStringBuilder(7)
                .Add(SqlString.OpenParen)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, arithmetic.Left))
                .Add(SqlString.WHITESPACE)
                .Add(Operator)
                .Add(SqlString.WHITESPACE)
                .Add(ExpressionSqlAdapterManager.ToSqlString(factory, criteria, options, arithmetic.Right))
                .Add(SqlString.ClosedParen)
                .ToSqlString();
        }

        /// <summary>
        /// 
        /// </summary>
        protected abstract string Operator
        {
            get;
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
            ArithmeticExpression arithmetic = (ArithmeticExpression)expression;
            List<TypedValue> results = new List<TypedValue>();
            results.AddRange( ExpressionSqlAdapterManager.GetTypedValues( factory, criteria, options, arithmetic.Left ) );
            results.AddRange( ExpressionSqlAdapterManager.GetTypedValues( factory, criteria, options, arithmetic.Right ) );
            return results;
        }
    }
}
