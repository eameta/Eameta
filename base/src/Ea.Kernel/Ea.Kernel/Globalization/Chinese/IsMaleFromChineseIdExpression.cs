using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 从中国身份证号获取是否是男性
    /// </summary>
    [FunctionExpression(TOKEN, typeof(bool), Category = FunctionCategory.Text, ArgCount = 1)]
    public sealed class IsMaleFromChineseIdExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "IsMaleFromChineseId";

        /// <summary>
        /// 
        /// </summary>
        public IsMaleFromChineseIdExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idNo"></param>
        public IsMaleFromChineseIdExpression(Expression idNo) : base(idNo)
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
            return new IsMaleFromChineseIdExpression();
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
            if (idNo == null || !IdCardUtil.CheckIdCard(idNo))
            {
                return false;
            }

            string sexCode;
            if (idNo.Length == 18)
            {
                sexCode = idNo.Substring(14, 3);
            }
            else if (idNo.Length == 15)
            {
                sexCode = idNo.Substring(12, 3);
            }
            else
            {
                return false;
            }

            // 性别代码为偶数是女性奇数为男性
            try
            {
                return int.Parse(sexCode) % 2 != 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
