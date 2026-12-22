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
using Ea.Json;
using Ea.Web.Script;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 滚动型日期编辑
    /// </summary>
    [Script(AfterImports = new string[] { "Ea.Web.Resources.rolldate.js" })]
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

            DateTime lowerLimit = DateTimeType.Default.MinValue;
            if (Bfield.LowerLimit != null)
            {
                lowerLimit = Bfield.LowerLimit.Evaluate<DateTime>(RunningContext, CreateExpressionContext());
            }

            DateTime upperLimit = DateTimeType.Default.MaxValue;
            if (Bfield.UpperLimit != null)
            {
                upperLimit = Bfield.UpperLimit.Evaluate<DateTime>(RunningContext, CreateExpressionContext());
            }

            Edata data = GetEdata(DataContext);
            DateTime value = data.GetDateTime(Bfield.EntityFieldName);

            JsonObject options = new JsonObject()
                    .AddValue("el", "#" + ClientId)
                    .AddValue("title", Bfield.DisplayName.Get(RunningContext))
                    .AddValue("format", format)
                    .AddValue("beginYear", lowerLimit.Year)
                    .AddValue("endYear", upperLimit.Year);
            if (Bfield.EntityField.DataType.IsActual(value))
            {
                // 测试发现：初值只能接收完全格式的日期时间
                options.AddValue("value", value.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            JavascriptBuilder builder = new JavascriptBuilder("new Rolldate($.extend(")
                .Append(options)
                .Append(", { confirm: function(){ var el = document.getElementById(")
                .String(ClientId)
                .Append("); setTimeout(function(){ $(el).trigger('change'); }, 0); } }));");
            if (Bfield.EntityField.DataType.IsActual(value))
            {
                // 修正初值只能接收完全格式的日期时间的bug
                builder.JQuery(this).Append(".val(").String(value.ToString(format4Net)).Append(");");
            }
            Script.RegisterAfterJs(builder, isModule: true);

            // 注册数据岛联动（控件初始化仍由 Rolldate 完成）
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".DateTimeBfieldRollInput();"));
        }
    }
}
