using Ea.Data;
using System;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DateTimeExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<DateTimeExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, DateTimeExpressionDisplayText displayText, StringBuilder writer)
        {
            DateTime dateTime = displayText.Value;

            if (dateTime == DateTimeUtil.MinValue)
            {
                writer.Append("下限值");
            }
            else if (dateTime == DateTimeUtil.MaxValue)
            {
                writer.Append("上限值");
            }
            else
            {
                if (dateTime.TimeOfDay == TimeSpan.Zero)
                {
                    writer.Append(Formatter.DateTime(displayText.Value, DateTimePrecise.Day));
                }
                else
                {
                    if (dateTime.Second == 0)
                    {
                        writer.Append(Formatter.DateTime(displayText.Value, DateTimePrecise.Minute));
                    }
                    else
                    {
                        writer.Append(Formatter.DateTime(displayText.Value, DateTimePrecise.Second));
                    }
                }
            }
        }
    }
}
