using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 截断字节数组
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Binary, ArgCount = 3)]
    public sealed class BytesResizeExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "BytesResize";

        /// <summary>
        /// 
        /// </summary>
        public BytesResizeExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="start"></param>
        /// <param name="length"></param>
        public BytesResizeExpression(Expression bytes, Expression start, Expression length) : base(bytes, start, length)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Bytes
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Start
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Length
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
            return new BytesResizeExpression();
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
            byte[] bytes = Bytes.EvaluateInternal<byte[]>(runningContext, expressionContext);

            int start = Start.EvaluateInternal<int>(runningContext, expressionContext);
            if (start < 0)
            {
                throw new ValidatingException($"索引必须大于等于0，当前为{start}");
            }

            int length = Length.EvaluateInternal<int>(runningContext, expressionContext);
            if (length < 0)
            {
                throw new ValidatingException($"数组长度必须大于0，当前为{length}");
            }

            if (start == 0 && length >= bytes.Length)
            {
                return bytes;
            }

            int actualLength = Math.Min(length, bytes.Length) - start;
            byte[] result = new byte[actualLength];
            Array.Copy(bytes, start, result, 0, result.Length);
            return result;
        }
    }
}
