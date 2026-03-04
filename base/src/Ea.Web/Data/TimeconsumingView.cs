using Ea.Xml;
using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Data)]
    [XmlSerializable]
    [HtmlTag(HtmlTag.Span)]
    [GuidAttribute("f4eb9603-dbe0-455e-9b53-2d584cc398fa")] //0396ebf4e0db5e459b532d584cc398fa
    public sealed class TimeconsumingView: Control
    {
        /// <summary>
        /// 起始时间
        /// </summary>
        public Expression Start
        {
            get;
            set;
        }

        /// <summary>
        /// 结束时间
        /// </summary>
        public Expression End
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public TimeUnit? Unit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Scale
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {
                writer.Write(Format(new TimeSpan()));
                return;
            }

            ExpressionContext expressionContext = CreateExpressionContext(DataContext);
            DateTime start = Start.Evaluate<DateTime>(RunningContext, expressionContext);
            DateTime end = End.Evaluate<DateTime>(RunningContext, expressionContext);
            TimeSpan timeSpan = end - start;
            writer.Write(Format(timeSpan));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        private string Format(TimeSpan timeSpan)
        {
            if (string.IsNullOrEmpty(FormatString))
            {
                if (Unit.HasValue)
                {
                    return Formatter.TimeSpanLocal(timeSpan, Unit.Value, Scale);
                }
                else
                {
                    return Formatter.TimeSpanLocal(timeSpan);
                }
            }
            return timeSpan.ToString(FormatString);
        }
    }
}
