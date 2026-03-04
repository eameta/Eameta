using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 随机二进制数组并格式化为字符串
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Binary, ArgCount = 1)]
    public sealed class RandomBytesExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "RandomBytes";

        /// <summary>
        /// 
        /// </summary>
        public RandomBytesExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        public RandomBytesExpression(Expression length) : base(length)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Length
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
            return new RandomBytesExpression();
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
            int length = Length.EvaluateInternal<int>(runningContext, expressionContext);
            byte[] bytes = new byte[length];
            new Random(Guid.NewGuid().GetHashCode()).NextBytes(bytes);
            return bytes;
        }
    }
}
