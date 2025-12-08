using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [FunctionExpression(TOKEN, typeof(object), Category = FunctionCategory.Text, ArgCount = 3)]
    public sealed class NameValuesParseExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "NameValuesParse";

        /// <summary>
        /// 
        /// </summary>
        public NameValuesParseExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="nameValueSeparator"></param>
        /// <param name="groupSeparator"></param>
        public NameValuesParseExpression(Expression text, Expression nameValueSeparator, Expression groupSeparator) : base(text, nameValueSeparator, groupSeparator)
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
        public Expression NameValueSeparator
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression GroupSeparator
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
            return new NameValuesParseExpression();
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
            string nameValueSeparator = NameValueSeparator.EvaluateInternal<string>(runningContext, expressionContext);
            string groupSeparator = GroupSeparator.EvaluateInternal<string>(runningContext, expressionContext);

            string[] pairs;
            if (string.IsNullOrEmpty(groupSeparator))
            {
                pairs = new string[] { text };
            }
            else
            {
                pairs = text.Split(groupSeparator);
            }

            NameValueCollection nameValues = new NameValueCollection();
            foreach (string nameValuePair in pairs)
            {
                int pos = nameValuePair.IndexOf(nameValueSeparator);
                if (pos >= 0)
                {
                    string name = nameValuePair.Substring(0, pos);
                    string value = nameValuePair.Substring(pos + nameValueSeparator.Length);
                    nameValues.Add(name, value);
                }
                else
                {
                    nameValues.Add(nameValuePair, string.Empty);
                }
            }

            return nameValues;
        }
    }
}
