using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 获取日期时间的指定部分值，结果为整数
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.DateTime, ArgCount = 2)]
    public sealed class DatePartExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "DatePart";

        /// <summary>
        /// 
        /// </summary>
        public DatePartExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        /// <param name="dateTime"></param>
        /// <param name="end"></param>
        public DatePartExpression(Expression part, Expression dateTime) : base(part, dateTime)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Part
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression DateTime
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
            return new DatePartExpression();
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
            DateTime dateTime = DateTime.EvaluateInternal<DateTime>(runningContext, expressionContext);
            string part = Part.EvaluateInternal<string>(runningContext, expressionContext).ToLowerInvariant();

            switch (part)
            {
                case "year":
                    return dateTime.Year;

                case "month":
                    return dateTime.Month;

                case "week":
                    return runningContext.Service<ICalendarSettingsService>().Model.GetWeekOfYear(dateTime);

                case "day":
                    return dateTime.Day;

                case "hour":
                    return dateTime.Hour;

                case "minute":
                    return dateTime.Minute;

                case "second":
                    return dateTime.Second;

                default:
                    throw new NotSupportedException(part);
            }
        }
    }
}
