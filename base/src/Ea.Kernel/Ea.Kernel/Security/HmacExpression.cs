using Ea.Expressive;
using Ea.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// 计算Hmac值
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 3)]
    public sealed class HmacExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Hmac";

        /// <summary>
        /// 
        /// </summary>
        public HmacExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="key"></param>
        /// <param name="hashType"></param>
        public HmacExpression(Expression data, Expression key, Expression hashType) : base(data, key, hashType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Data
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Key
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression HashType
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
            return new HmacExpression();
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
            string hashType = HashType.EvaluateInternal<string>(runningContext, expressionContext);
            byte[] key = Key.EvaluateInternal<byte[]>(runningContext, expressionContext);
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return HashUtil.ComputeHmac(data, key, Plain.DeserializeEnum<HashType>(hashType));
        }
    }
}
