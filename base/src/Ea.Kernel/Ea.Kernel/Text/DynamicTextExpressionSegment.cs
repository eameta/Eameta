using Ea.Expressive;
using System;
using System.IO;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DynamicTextExpressionSegment : DynamicTextSegment
    {
        private readonly string value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public DynamicTextExpressionSegment(string value)
        {
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="writer"></param>
        protected override void Evaluate(IRunningContext runningContext, ExpressionContext expressionContext, StreamWriter writer)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            Expression expression = ExpressionParser.Parse(runningContext.Kernel, value);
            string evaluatedValue = runningContext.Kernel.Plain.Serialize(expression.Evaluate<object>(runningContext, expressionContext));
            writer.Write(evaluatedValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Concat("<%", value, "%>");
        }
    }
}