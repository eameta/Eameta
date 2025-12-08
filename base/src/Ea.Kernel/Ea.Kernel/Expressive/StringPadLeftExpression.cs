using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = 3)]
    public sealed class StringPadLeftExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "StringPadLeft";

        /// <summary>
        /// 
        /// </summary>
        public StringPadLeftExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="totalWidth"></param>
        /// <param name="paddingChar"></param>
        public StringPadLeftExpression(Expression text, Expression totalWidth, Expression paddingChar) : base(text, totalWidth, paddingChar)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Text
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression TotalWidth
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression PaddingChar
        {
            get { return Children[2]; }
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
            return new StringPadLeftExpression();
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
            string text = Text.EvaluateInternal<string>(runningContext, expressionContext);
            int totalWidth = TotalWidth.EvaluateInternal<int>(runningContext, expressionContext);
            string paddingChar = PaddingChar.EvaluateInternal<string>(runningContext, expressionContext);
            return text.PadLeft(totalWidth, paddingChar[0]);
        }
    }
}
