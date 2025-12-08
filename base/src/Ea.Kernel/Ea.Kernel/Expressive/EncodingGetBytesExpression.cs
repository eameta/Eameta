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
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Binary, ArgCount = 1)]
    public sealed class EncodingGetBytesExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "EncodingGetBytes";

        /// <summary>
        /// 
        /// </summary>
        public EncodingGetBytesExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public EncodingGetBytesExpression(Expression text) : base(text, new StringExpression("utf-8"))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="encoding"></param>
        public EncodingGetBytesExpression(Expression text, Expression encoding) : base(text, encoding)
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
        public Expression Encoding
        {
            get { return Children.Count == 2 ? Children[1]: null; }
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
            return new EncodingGetBytesExpression();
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
            if (Encoding == null)
            {
                return System.Text.Encoding.UTF8.GetBytes(text);
            }
            else
            {
                string encoding = Encoding.EvaluateInternal<string>(runningContext, expressionContext);
                return System.Text.Encoding.GetEncoding(encoding).GetBytes(text);
            }
        }
    }
}
