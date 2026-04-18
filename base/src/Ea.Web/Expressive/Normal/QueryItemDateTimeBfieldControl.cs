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

            AbstractDateTimeBfield bfield = QueryItemBfield.Bfield.As<AbstractDateTimeBfield>();
            if (bfield.EditingPrecise < DateTimePrecise.Hour)
            {
                input.AddCss(FormCssName.FormDateRange);
            }
            else
            {
                input.AddCss(FormCssName.FormDateTimeRange);
            }

            string format4Js = "YYYY-MM-DD";
            string format4Net = "yyyy-MM-dd";

            JsonDictionary locale = new JsonDictionary()
                .Add("format", format4Js)
                .Add("separator", " / ")
                .Add("applyLabel", "确定")
                .Add("cancelLabel", "清空")
                .Add("fromLabel", "从")
                .Add("toLabel", "到")
                .Add("customRangeLabel", "自定义")
                .Add("firstDay", 1)
                .Add("daysOfWeek",new JsonArray().AddRange(new string[] { "日","一", "二", "三", "四", "五", "六" }))
                .Add("monthNames", new JsonArray().AddRange(new string[] { "1月", "2月", "3月", "4月", "5月", "6月", "7月", "8月", "9月", "10月", "11月", "12月" }));

            DateTimeRange current = new DateTimeRange(DateTimeUtil.Now().Date, DateTimeUtil.Now().Date);
            DateTimeRange range = bfield.GetQueryRange(RunningContext);
            JsonDictionary options = new JsonDictionary()
                .Add("startDate", current.Start.ToString(format4Net))
                .Add("endDate", current.End.ToString(format4Net))
                .Add("minDate", range.Start.ToString(format4Net))
                .Add("maxDate", range.End.ToString(format4Net))
                .Add("autoUpdateInput", false)
                .Add("opens", Inline ? "right" : "left")
                .Add("showDropdowns", true)
                .Add("linkedCalendars", false)
                .Add("ranges", GetRanges())
                .Add("showCustomRangeLabel", true)
                .Add("locale", locale);

            JavascriptBuilder js = new JavascriptBuilder().JQuery(input)
                .Append(".daterangepicker(")
                .Append(options)
                .Append(")")
                // on
                .Append(".on(").String("apply.daterangepicker").Comma().Append(FN).Append(")")
                .Append(".on(").String("cancel.daterangepicker").Comma().Append("function(){$(this).val('');}").Append(")");


            Script.RegisterAfterJs(js);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private JsonDictionary GetRanges()
        {
            JsonDictionary ranges = new JsonDictionary();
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
        private static void AddRange(JsonDictionary ranges, string label, DateTime start, DateTime end)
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

                DateTimeRange range = DateTimeRange.Parse(text, "/");
                if (range.IsFull())
                {
                    return null;
                }

                Expression condition = null;
                if (range.Start > DateTimeUtil.MinValue)
                {
                    condition = new GeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(range.Start));
                }
                if (range.End < DateTimeUtil.MaxValue)
                {
                    condition = Expression.And(condition, new LeExpression(QueryItemBfield.Variables[0], ValueExpression.Create(range.End)));
                }
                return condition;
            }
            return null;
        }
    }
}
