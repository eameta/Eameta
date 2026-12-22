// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
            object start = Start.Evaluate<object>(RunningContext, expressionContext);
            object end = End.Evaluate<object>(RunningContext, expressionContext);
            TimeSpan timeSpan;

            if (start is DateTime startDt)
            {
                DateTime endDt = (DateTime)end;
                timeSpan = endDt - startDt;
            }
            else if (start is DateTimeOffset startDto)
            {
                DateTimeOffset endDto = (DateTimeOffset)end;
                timeSpan = endDto - startDto;
            }
            else
            {
                writer.Write($"{start?.GetType()?.Name}不支持");
                return;
            }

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
