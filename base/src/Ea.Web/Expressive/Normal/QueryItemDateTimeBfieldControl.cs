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

using Ea.Data;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d0b98203-3aca-4580-a66e-a3016a93d2e1")] //0382b9d0ca3a8045a66ea3016a93d2e1
    [Product(typeof(AbstractDateTimeBfield))]
    [Product(typeof(AbstractDateTimeOffsetHighBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemDateTimeBfieldControl: QueryItemBfieldControl
    {
        const string FN = @"function(event, picker){
$(this).val(picker.startDate.format('YYYY-MM-DD') + ' / ' + picker.endDate.format('YYYY-MM-DD'));
}";

        readonly HtmlInputString input;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemDateTimeBfieldControl()
        {
            Body.Add(input = new HtmlInputString());
            input.IsShowClientId = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Bfield bfield = QueryItemBfield.Bfield;
            if (bfield is AbstractDateTimeBfield dateTimeBfield && dateTimeBfield.EditingPrecise >= DateTimePrecise.Hour)
            {
                input.AddCss(FormCssName.FormDateTimeRange);
            }
            else
            {
                input.AddCss(FormCssName.FormDateRange);
            }

            JsonObject options = new JsonObject()
                .AddValue("locale", "zh")
                .AddValue("firstDayOfWeek", Service<ICalendarSettingsService>().Model.SundayIsFirstDay ? 0 : 1)
                .AddValue("mode", "range")
                .AddValue("dateFormat", "Y-m-d");

            JavascriptBuilder js = new JavascriptBuilder("flatpickr_ea(")
                .JQuery(input).Append(".get(0)")
                .Comma(options)
                .Append(");");


            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private JsonObject GetRanges()
        {
            JsonObject ranges = new JsonObject();
            DateTime now = DateTimeUtil.Now().Date;
            //AddRange(ranges, "今天", now, now);
            //AddRange(ranges, "昨天", now.AddDays(-1), now.AddDays(-1));
            //AddRange(ranges, "最近7天", now.AddDays(-6), now);
            AddRange(ranges, "最近30天", now.AddDays(-29), now);
            DateTimeRange currentMonth = DateTimeRange.CreateMonth(now);
            AddRange(ranges, "本月", currentMonth.Start, currentMonth.End);
            DateTimeRange previousMonth = DateTimeRange.CreateMonth(now.AddMonths(-1));
            AddRange(ranges, "上月", previousMonth.Start, previousMonth.End);
            DateTimeRange currentYear = DateTimeRange.CreateYear(now);
            AddRange(ranges, "今年", currentYear.Start, currentYear.End);
            return ranges;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ranges"></param>
        /// <param name="label"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        private static void AddRange(JsonObject ranges, string label, DateTime start, DateTime end)
        {
            ranges.Add(label, new JsonArray()
                .Add(start.ToString("yyyy-MM-dd"))
                .Add(end.ToString("yyyy-MM-dd")));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            string text;
            if (input.TryGetPostBackValue(out text))
            {
                if (string.IsNullOrEmpty(text))
                {
                    return null;
                }

                DateTimeRange range = DateTimeRange.Parse(text);
                if (range.IsFull())
                {
                    return null;
                }

                Expression condition = null;
                if (QueryItemBfield.Bfield is AbstractDateTimeOffsetHighBfield)
                {
                    // 绝对时间：以本地日期范围构造 DateTimeOffset 字面量
                    if (range.Start > DateTimeType.Default.MinValue)
                    {
                        condition = new GeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(new DateTimeOffset(range.Start)));
                    }
                    if (range.End < DateTimeType.Default.MaxValue)
                    {
                        condition = Expression.And(condition, new LeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(new DateTimeOffset(range.End))));
                    }
                }
                else
                {
                    if (range.Start > DateTimeType.Default.MinValue)
                    {
                        condition = new GeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(range.Start));
                    }
                    if (range.End < DateTimeType.Default.MaxValue)
                    {
                        condition = Expression.And(condition, new LeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(range.End)));
                    }
                }
                return condition;
            }
            return null;
        }
    }
}
