using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 转换为中文数字
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = 1)]
    public class ToCnNumberExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "ToCnNumber";

        /// <summary>
        /// 
        /// </summary>
        public ToCnNumberExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public ToCnNumberExpression(Expression value) : base(value)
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
            return NumberUtil.ToRmb((decimal)Convert.ChangeType(value, TypeCode.Int32));
        }
    }
}
