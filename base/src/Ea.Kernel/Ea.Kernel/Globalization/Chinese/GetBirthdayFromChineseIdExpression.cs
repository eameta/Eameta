using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 从中国身份证号获取出生日期
    /// </summary>
    [FunctionExpression(TOKEN, typeof(DateTime), Category = FunctionCategory.Text, ArgCount = 1)]
    public class GetBirthdayFromChineseIdExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "GetBirthdayFromChineseId";

        /// <summary>
        /// 
        /// </summary>
        public GetBirthdayFromChineseIdExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idNo"></param>
        public GetBirthdayFromChineseIdExpression(Expression idNo) : base(idNo)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression IdNo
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
            return new GetBirthdayFromChineseIdExpression();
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
            string idNo = IdNo.EvaluateInternal<string>(runningContext, expressionContext);
            return IdCardUtil.GetBirthday(idNo);
        }
    }
}
