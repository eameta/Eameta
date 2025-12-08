using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 反格式化字符串为字节数组
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Binary, ArgCount = 2)]
    public sealed class UnformatBytesExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "UnformatBytes";

        /// <summary>
        /// 
        /// </summary>
        public UnformatBytesExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="format"></param>
        public UnformatBytesExpression(Expression text, Expression format) : base(text, format)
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
        public Expression Format
        {
            get { return Children[1]; }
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
            return new UnformatBytesExpression();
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
            BinaryFormatType formatType = BinaryFormatType.Hex;
            string formatString = Format.EvaluateInternal<string>(runningContext, expressionContext);
            if (!string.IsNullOrEmpty(formatString))
            {
                formatType = Enum.Parse<BinaryFormatType>(formatString, true);
            }
            return Formatter.ToBinary(formatType, text);
        }
    }
}
