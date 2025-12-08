using Ea.Data.Expressive;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 分组报表项，对应字段或表达式
    /// </summary>
    public sealed class GroupByItem
    {
        /// <summary>
        /// 关联前缀
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 字段名
        /// </summary>
        public string FieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField Field
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public object GetValue(Edata data)
        {
            if (Field != null)
            {
                if (data.TryGetJoin(JoinPrefix, out Edata joined))
                {
                    return joined[Field.Name];
                }
                return null;
            }
            return data.Items[Expression.ToString()];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="map"></param>
        /// <returns></returns>
        public Expression Replace(IDictionary<string, object> map)
        {
            return Replace(Expression, map);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="map"></param>
        /// <returns></returns>
        public static Expression Replace(Expression expression, IDictionary<string, object> map)
        {
            if (expression == null)
            {
                return expression;
            }

            Expression result = expression.Replace(original =>
            {
                if (original is SumAllExpression sumAll)
                {
                    string key = new SumExpression(sumAll.Argument).ToString();
                    object val = map[key];
                    return ValueExpression.Create(val);
                }
                else if (original is CountAllExpression)
                {
                    string key = new CountExpression().ToString();
                    object val = map[key];
                    return ValueExpression.Create(val);
                }
                else
                {
                    return original;
                }
            });
            return result;
        }
    }
}
