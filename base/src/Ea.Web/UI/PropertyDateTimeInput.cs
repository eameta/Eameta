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

using Ea.Json;
using ICSharpCode.SharpZipLib.Zip.Compression;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyDateTimeInput<TData>: AbstractPropertyInput<TData, DateTime>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyDateTimeInput(string propertyName)
            : base(propertyName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Format
        {
            get;
            set;
        } = "yyyy-MM-dd";

        /// <summary>
        /// 启用时间
        /// </summary>
        public bool EnableTime
        {
            get;
            set;
        }

        public int MinuteIncrement
        {
            get;
            set;
        } = 5;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            string jsFormat = FlatpickrUtil.GetaDateFormat(Format);

            JsonObject options = new JsonObject()
                        .AddValue("locale", "zh")
                        .AddValue("enableTime", EnableTime)
                        .AddValue("time_24hr", true)
                        .AddValue("defaultHour", 0)
                        .AddValue("defaultMinute", 0)
                        .AddValue("minuteIncrement", MinuteIncrement)
                        .AddValue("firstDayOfWeek", Service<ICalendarSettingsService>().Model.SundayIsFirstDay ? 0 : 1)
                        .AddValue("dateFormat", jsFormat);

            JavascriptBuilder builder = new JavascriptBuilder("flatpickr_ea(")
                .String("#" + ClientId)
                .Comma(options)
                .Append(");");
            Script.RegisterAfterJs(builder);
        }
    }
}
