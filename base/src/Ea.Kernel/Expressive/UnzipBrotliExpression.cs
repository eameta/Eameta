using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// Brotli解压缩
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Binary, ArgCount = 1)]
    public sealed class UnzipBrotliExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UnzipBrotli";

        /// <summary>
        /// 
        /// </summary>
        public UnzipBrotliExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        public UnzipBrotliExpression(Expression input) : base(input)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Input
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
            return new UnzipBrotliExpression();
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
            byte[] input = Input.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return ZipUtil.UnzipBrotli(input);
        }
    }
}
