using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(string), Category = FunctionCategory.Text, ArgCount = 4)]
    public sealed class RegexMatchExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "RegexMatch";

        /// <summary>
        /// 
        /// </summary>
        public RegexMatchExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="pattern"></param>
        /// <param name="index"></param>
        /// <param name="group"></param>
        public RegexMatchExpression(Expression text, Expression pattern, Expression index, Expression group) : base(text, pattern, index, group)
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
        public Expression Pattern
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Index
        {
            get { return Children[2]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Group
        {
            get { return Children[3]; }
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
            return new RegexMatchExpression();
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
            string pattern = Pattern.EvaluateInternal<string>(runningContext, expressionContext);
            MatchCollection matches = Regex.Matches(text, pattern);
            if (matches.Count == 0)
            {
                return null;
            }

            int index = Index.Evaluate<int>(runningContext, expressionContext);
            if (index >= 0 && index < matches.Count)
            {
                Match match = matches[index];
                string group = Group.Evaluate<string>(runningContext, expressionContext);
                if (String.IsNullOrEmpty(group))
                {
                    return match.Value;
                }
                return match.Groups[group].Value;
            }

            return null;
        }
    }
}
