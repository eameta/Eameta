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
using Ea.Net;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Mold;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(AbstractDateTimeBfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.DateTime))]
    [XmlSerializable]
    [GuidAttribute("266e9503-d19a-4950-bd79-0cdabcf96b18")] //03956e269ad15049bd790cdabcf96b18
    public sealed class DateTimeBfieldText : AbstractBfieldControl<AbstractDateTimeBfield>, IBfieldControl, IEdataControl
    {
        private string text;

        /// <summary>
        /// 显示边缘值
        /// </summary>
        public bool IsShowEdge
        {
            get;
            set;
        }


        /// <summary>
        /// 格式化字符串
        /// </summary>
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 最小值格式化字符串
        /// </summary>
        public string FormatStringWhenMin
        {
            get;
            set;
        }

        /// <summary>
        /// 最大值格式化字符串
        /// </summary>
        public string FormatStringWhenMax
        {
            get;
            set;
        }

        /// <summary>
        /// 昨日格式化字符串
        /// </summary>
        public string FormatStringWhenYesterday
        {
            get;
            set;
        }

        /// <summary>
        /// 本日格式化字符串
        /// </summary>
        public string FormatStringWhenCurrentDay
        {
            get;
            set;
        }

        /// <summary>
        /// 明天格式化字符串
        /// </summary>
        public string FormatStringWhenTomorrow
        {
            get;
            set;
        }

        /// <summary>
        /// 后天格式化字符串
        /// </summary>
        public string FormatStringWhenDayAfterTomorrow
        {
            get;
            set;
        }

        /// <summary>
        /// 本月格式化字符串
        /// </summary>
        public string FormatStringWhenCurrentMonth
        {
            get;
            set;
        }

        /// <summary>
        /// 本年格式化字符串
        /// </summary>
        public string FormatStringWhenCurrentYear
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

            BfieldRuntimeAccess runtimeAccess = DataResource.Items.Contains<BentityRuntimeAccess>(DataName) ? DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(Bfield.Name) : null;

            if (runtimeAccess != null && runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }
            else
            {
                Edata data = GetEdata(DataContext);
                DateTime dateTime = data.GetDateTime(Bfield.EntityField);
                if (!IsShowEdge && !Bfield.EntityField.DataType.IsActual(dateTime))
                {
                    Visible = false;
                    return;
                }

                string formatString = FormatString;

                if (!string.IsNullOrEmpty(FormatStringWhenMin) && DateTimeType.Default.MinValue == dateTime)
                {
                    formatString = FormatStringWhenMin;
                }
                else if (!string.IsNullOrEmpty(FormatStringWhenMax) && DateTimeType.Default.MaxValue == dateTime)
                {
                    formatString = FormatStringWhenMax;
                }
                else
                {
                    // 普通日期时间

                    DateTime today = DateTimeUtil.Now();
                    // 本日
                    if (!String.IsNullOrEmpty(FormatStringWhenCurrentDay) && dateTime.Date == today.Date)
                    {
                        formatString = FormatStringWhenCurrentDay;
                    }
                    else if (!String.IsNullOrEmpty(FormatStringWhenYesterday) && dateTime.Date == today.Date.AddDays(-1))
                    {
                        // 昨天
                        formatString = FormatStringWhenYesterday;
                    }
                    else if (!String.IsNullOrEmpty(FormatStringWhenTomorrow) && dateTime.Date == today.Date.AddDays(1))
                    {
                        // 明天
                        formatString = FormatStringWhenTomorrow;
                    }
                    else if (!String.IsNullOrEmpty(FormatStringWhenDayAfterTomorrow) && dateTime.Date == today.Date.AddDays(2))
                    {
                        // 后天
                        formatString = FormatStringWhenDayAfterTomorrow;
                    }
                    else if (dateTime.Year == today.Year)
                    {
                        // 本月
                        if (!String.IsNullOrEmpty(FormatStringWhenCurrentMonth) && dateTime.Month == today.Month)
                        {
                            formatString = FormatStringWhenCurrentMonth;
                        }
                        else
                        {
                            // 本年
                            if (!String.IsNullOrEmpty(FormatStringWhenCurrentYear))
                            {
                                formatString = FormatStringWhenCurrentYear;
                            }
                        }
                    }
                }

                text = Bfield.Format(RunningContext, data, formatString);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.Write(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            Bentity bentity = GetBentity(EntityName);
            writer.AddAttribute(HtmlAttribute.Id, ClientId);
            writer.RenderBeginTag(HtmlTag.Bdo);
            Bfield designBfield = bentity.Get(BfieldName);
            object sample = designBfield is AbstractDateTimeOffsetHighBfield ? (object)DateTimeOffset.Now : DateTimeUtil.Now();
            text = designBfield.Format(RunningContext, sample, FormatString);
            writer.Write(text);
            writer.RenderEndTag();
        }
    }
}