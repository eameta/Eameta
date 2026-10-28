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
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(DateTimeBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.DateTime))]
    [XmlSerializable]
    [GuidAttribute("9fd77403-d413-4e60-aeb8-89f747975b2a")] //0374d79f13d4604eaeb889f747975b2a
    public sealed class DateTimeBfieldInput : AbstractBfieldInput<DateTime, DateTimeBfield>
    {
        private BfieldRuntimeAccess runtimeAccess;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(DateTime value)
        {
            if (value <= DateTimeType.Default.MinValue || value >= DateTimeType.Default.MaxValue)
            {
                return string.Empty;
            }

            // 初值文本必须与前端 flatpickr 的日期格式保持一致，否则显示与回发解析都会出错
            return value.ToString(GetFormatString());
        }

        /// <summary>
        /// 解析回发值（精度格式“yyyy-MM-dd HH”“yyyy”无法被宽松解析，退回按当前格式精确解析）
        /// </summary>
        /// <param name="valueString"></param>
        /// <returns></returns>
        protected override DateTime DeserializeValue(string valueString)
        {
            try
            {
                return base.DeserializeValue(valueString);
            }
            catch (Exception)
            {
                if (DateTime.TryParseExact(valueString, GetFormatString(), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime value))
                {
                    return value;
                }
                throw;
            }
        }

        /// <summary>
        /// 按编辑精度（或自定义格式字符串）获取格式字符串
        /// </summary>
        /// <returns></returns>
        private string GetFormatString()
        {
            return string.IsNullOrEmpty(FormatString) ? FlatpickrUtil.GetFormat(Bfield.EditingPrecise) : FormatString;
        }

        /// <summary>
        /// 编辑精度是否包含时间
        /// </summary>
        private bool EnableTime
        {
            get
            {
                return Bfield.EditingPrecise == DateTimePrecise.Hour
                    || Bfield.EditingPrecise == DateTimePrecise.Minute
                    || Bfield.EditingPrecise == DateTimePrecise.Second;
            }
        }

        /// <summary>
        /// 编辑精度是否精确到秒
        /// </summary>
        private bool EnableSeconds
        {
            get { return Bfield.EditingPrecise == DateTimePrecise.Second; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool EmptyInputEnable
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override DateTime EmptyInputValue
        {
            get
            {
                if (Expression.IsNullOrEmpty(Bfield.InitialValue))
                {
                    return DateTimeType.Default.MinValue;
                }
                if (Bfield.InitialValue is ParameterExpression parameter)
                {
                    if (parameter.Name == DateTimeUtil.MaxValueParameterName)
                    {
                        return DateTimeType.Default.MaxValue;
                    }
                }
                return DateTimeType.Default.MinValue;
            }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);
            runtimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);

            if (runtimeAccess.IsNone())
            {
                Visible = false;
            }
            else
            {
                IsShowClientId = true;

                if (runtimeAccess.IsReadOnly())
                {
                    Attributes.Add(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);
                }
                else
                {
                    if (runtimeAccess.Current == BfieldAccess.Readable)
                    {
                        Attributes.Add(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);
                    }
                }

                string format = GetFormatString();

                JsonObject flatpickrOptions = new JsonObject()
                        .AddValue("locale", "zh")
                        .AddValue("firstDayOfWeek", Service<ICalendarSettingsService>().Model.SundayIsFirstDay ? 0 : 1 )
                        .AddValue("dateFormat", FlatpickrUtil.GetaDateFormat(format))
                        .AddValue("allowInput", true);

                // 编辑精度含时间时启用时间编辑
                if (EnableTime)
                {
                    flatpickrOptions.AddValue("enableTime", true)
                             .AddValue("time_24hr", true)
                             .AddValue("defaultHour", 0)
                             .AddValue("defaultMinute", 0)
                             .AddValue("minuteIncrement", 1);
                    if (EnableSeconds)
                    {
                        flatpickrOptions.AddValue("enableSeconds", true);
                    }
                }

                ExpressionContext expressionContext = CreateExpressionContext();
                // 上下限（与编辑格式保持一致，确保前端能正确解析）
                if (!Expression.IsNullOrEmpty(Bfield.LowerLimit))
                {
                    DateTime lowerLimit = Bfield.LowerLimit.Evaluate<DateTime>(RunningContext, expressionContext);
                    flatpickrOptions.AddValue("minDate", lowerLimit.ToString(format));
                }
                if (!Expression.IsNullOrEmpty(Bfield.UpperLimit))
                {
                    DateTime upperLimit = Bfield.UpperLimit.Evaluate<DateTime>(RunningContext, expressionContext);
                    flatpickrOptions.AddValue("maxDate", upperLimit.ToString(format));
                }

                JsonObject options = new JsonObject().Add("flatpickr", flatpickrOptions);

                JavascriptBuilder builder = new JavascriptBuilder().JQuery(this).Append(".DateTimeBfieldInput(").Append(options).Append(");");
                Script.RegisterAfterJs(builder);
            }
        }
    }
}
