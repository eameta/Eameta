using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 获取两个日期时间的差额，并转换为指定单位
    /// </summary>
    [FunctionExpression(TOKEN, typeof(int), Category = FunctionCategory.DateTime, ArgCount = 3)]
    public sealed class DateDiffExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "DateDiff";

        /// <summary>
        /// 
        /// </summary>
        public DateDiffExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public DateDiffExpression(Expression part, Expression start, Expression end) : base(part, start, end)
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
        public Expression Start
        {
            get { return Children[1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression End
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
            return new DateDiffExpression();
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
            DateTime start = Start.EvaluateInternal<DateTime>(runningContext, expressionContext);
            DateTime end = End.EvaluateInternal<DateTime>(runningContext, expressionContext);
            string part = Part.EvaluateInternal<string>(runningContext, expressionContext).ToLowerInvariant();
            TimeSpan timeSpan = end - start;

            switch (part)
            {
                case "year":
                    return end.Year - start.Year;

                case "month":
                    return (end.Year - start.Year) * 12 + (end.Month - start.Month);

                case "week":
                    return (int)(timeSpan.TotalDays / 7);

                case "day":
                    return (int)timeSpan.TotalDays;

                case "hour":
                    return (int)timeSpan.TotalHours;

                case "minute":
                    return (int)timeSpan.TotalMinutes;

                case "second":
                    double totalSeconds = timeSpan.TotalSeconds;
                    return totalSeconds > Int32.MaxValue ? Int32.MaxValue : (int)totalSeconds;

                default:
                    throw new NotSupportedException(part);
            }
        }
    }
}
