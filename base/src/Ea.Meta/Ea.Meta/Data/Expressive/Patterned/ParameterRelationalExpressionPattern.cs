using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 参数的关系表达式
    /// </summary>
    public sealed class ParameterRelationalExpressionPattern : AbstractSpecialExpressionPattern
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected override void AddSupportTypes(List<Type> types)
        {
            types.Add(typeof(EqExpression));
            types.Add(typeof(GeExpression));
            types.Add(typeof(GtExpression));
            types.Add(typeof(LeExpression));
            types.Add(typeof(LtExpression));
            types.Add(typeof(NeExpression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression)
        {
            RelationalExpression relational = (RelationalExpression)expression;
            return relational.Left is ParameterExpression || relational.Right is ParameterExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionResource"></param>
        /// <returns></returns>
        protected override Expression CreateStandard(IRunningContext runningContext, ExpressionResource expressionResource)
        {
            IParameter parameter = expressionResource.Parameters.FirstOrDefault(parameter => !parameter.IsGlobal && BaseTypeUtil.IsBaseType(parameter.Type), null);
            if (parameter == null)
            {
                parameter = expressionResource.Parameters.First(parameter => BaseTypeUtil.IsBaseType(parameter.Type));
            }
            object emptyValue = DataTypeFactory.Instance.GetDefault(parameter.Type).EmptyValue;
            return new EqExpression(new ParameterExpression(parameter.Name), ValueExpression.Create(emptyValue));
        }
    }
}
