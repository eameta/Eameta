using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 滚动型日期编辑
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(DateTimeBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.DateTime))]
    [XmlSerializable]
    [GuidAttribute("9c6f8203-d9f3-4918-a5e4-2eebe046f053")] //03826f9cf3d91849a5e42eebe046f053
    public sealed class DateTimeBfieldRollInput : AbstractBfieldInput<DateTime, DateTimeBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool OnlyTime
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;

            string format;
            string format4Net;
            switch (Bfield.EditingPrecise)
            {
                case DateTimePrecise.Second:
                    if (OnlyTime)
                    {
                        format = "hh:mm:ss";
                        format4Net = "HH:mm:ss";
                    }
                    else
                    {
                        format = "YYYY-MM-DD hh:mm:ss";
                        format4Net = "yyyy-MM-dd HH:mm:ss";
                    }
                    break;

                case DateTimePrecise.Minute:
                    if (OnlyTime)
                    {
                        format = "hh:mm";
                        format4Net = "HH:mm";
                    }
                    else
                    {
                        format = "YYYY-MM-DD hh:mm";
                        format4Net = "yyyy-MM-dd HH:mm";
                    }
                    break;

                case DateTimePrecise.Hour:
                    if (OnlyTime)
                    {
                        format = "hh";
                        format4Net = "HH";
                    }
                    else
                    {
                        format = "YYYY-MM-DD hh";
                        format4Net = "yyyy-MM-dd HH";
                    }
                    break;

                case DateTimePrecise.Day:
                    format = "YYYY-MM-DD";
                    format4Net = "yyyy-MM-dd";
                    break;

                case DateTimePrecise.Month:
                    format = "YYYY-MM";
                    format4Net = "yyyy-MM";
                    break;

                case DateTimePrecise.Year:
                    format = "YYYY";
                    format4Net = "yyyy";
                    break;

                default:
                    format = "YYYY-MM-DD";
                    format4Net = "yyyy-MM-dd";
                    break;
            }

            DateTime lowerLimit = DateTimeUtil.MinValue;
            if (Bfield.LowerLimit != null)
            {
                lowerLimit = Bfield.LowerLimit.Evaluate<DateTime>(RunningContext, CreateExpressionContext());
            }

            DateTime upperLimit = DateTimeUtil.MaxValue;
            if (Bfield.UpperLimit != null)
            {
                upperLimit = Bfield.UpperLimit.Evaluate<DateTime>(RunningContext, CreateExpressionContext());
            }

            Edata data = GetEdata(DataContext);
            DateTime value = data.GetDateTime(Bfield.EntityFieldName);

            JsonDictionary options = new JsonDictionary()
                    .Add("el", "#" + ClientId)
                    .Add("title", Bfield.DisplayName.Get(RunningContext))
                    .Add("format", format)
                    .Add("beginYear", lowerLimit.Year)
                    .Add("endYear", upperLimit.Year);
            if (DateTimeUtil.IsActual(value))
            {
                // 测试发现：初值只能接收完全格式的日期时间
                options.Add("value", value.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            JavascriptBuilder builder = new JavascriptBuilder("new rolldate(").Append(options).Append(");");
            if (DateTimeUtil.IsActual(value))
            {
                // 修正初值只能接收完全格式的日期时间的bug
                builder.JQuery(this).Append(".val(").String(value.ToString(format4Net)).Append(");");
            }
            Script.RegisterAfterJs(builder);
        }
    }
}
