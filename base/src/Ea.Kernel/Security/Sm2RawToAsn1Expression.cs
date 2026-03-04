using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// sm2签名结果的原始(r,s)格式转ASN.1格式
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 1)]
    public sealed class Sm2RawToAsn1Expression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm2RawToAsn1";

        /// <summary>
        /// 
        /// </summary>
        public Sm2RawToAsn1Expression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="raw">待转的原始(r,s)格式签名</param>
        public Sm2RawToAsn1Expression(Expression raw) : base(raw)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Raw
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
            return new Sm2RawToAsn1Expression();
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
            byte[] raw = Raw.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return Sm2Crypt.RawToAsn1(raw);
        }
    }
}
