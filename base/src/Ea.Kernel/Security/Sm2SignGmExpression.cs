using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// sm2签名算法，采用国密标准，返回格式为原始(r,s)
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 2)]
    public sealed class Sm2SignGmExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm2SignGm";

        /// <summary>
        /// 
        /// </summary>
        public Sm2SignGmExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="privateKey">私钥</param>
        public Sm2SignGmExpression(Expression data, Expression privateKey) : base(data, privateKey)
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
        public Expression PrivateKey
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
            return new Sm2SignGmExpression();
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
            byte[] data = Data.EvaluateInternal<byte[]>(runningContext, expressionContext);
            string privateKey = PrivateKey.EvaluateInternal<string>(runningContext, expressionContext);
            return Sm2Crypt.SignGm(data, privateKey);
        }
    }
}
