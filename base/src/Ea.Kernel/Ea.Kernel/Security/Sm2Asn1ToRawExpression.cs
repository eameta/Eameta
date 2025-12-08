using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// sm2签名结果的ASN.1格式转原始(r,s)格式
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = 1)]
    public sealed class Sm2Asn1ToRawExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "Sm2Asn1ToRaw";

        /// <summary>
        /// 
        /// </summary>
        public Sm2Asn1ToRawExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="raw">待转的原始(r,s)格式签名</param>
        public Sm2Asn1ToRawExpression(Expression asn1) : base(asn1)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Asn1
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
            return new Sm2Asn1ToRawExpression();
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
            byte[] asn1 = Asn1.EvaluateInternal<byte[]>(runningContext, expressionContext);
            return Sm2Crypt.Asn1ToRaw(asn1);
        }
    }
}
