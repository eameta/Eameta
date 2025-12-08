using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 转换为人民币大写
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = 1)]
    public class ToRmbExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "ToRmb";

        /// <summary>
        /// 
        /// </summary>
        public ToRmbExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public ToRmbExpression(Expression value) : base(value)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Value
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new ToRmbExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            object value = Value.EvaluateInternal(runningContext, expressionContext, typeof(object));
            if (value is Decimal dec)
            {
                return NumberUtil.ToRmb(dec);
            }
            else
            {
                return NumberUtil.ToRmb((decimal)Convert.ChangeType(value, TypeCode.Decimal));
            }
        }
    }
}
