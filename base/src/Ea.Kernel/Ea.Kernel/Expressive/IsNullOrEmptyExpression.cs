using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 判断给的值是否是空
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Text, ArgCount = 1)]
    public sealed class IsNullOrEmptyExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "IsNullOrEmpty";

        /// <summary>
        /// 
        /// </summary>
        public IsNullOrEmptyExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="argument"></param>
        public IsNullOrEmptyExpression(Expression argument) : base(argument)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Argument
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
            return new IsNullOrEmptyExpression();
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
            string str = Argument.EvaluateInternal<string>(runningContext, expressionContext);
            return string.IsNullOrEmpty(str);
        }
    }
}
