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

using System;
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogDateView : Control
    {
        private readonly HtmlText text;

        /// <summary>
        /// 是否按 UTC 显示（审核日志存 UTC ticks）
        /// </summary>
        public bool IsUtc
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public LogDateView()
        {
            Controls.Add(text = new HtmlText());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            SimpleTableRow row = DataContext.Get<SimpleTableRow>();
            DateTime date = new DateTime(row.Get<long>(CommonPersistence.FIELD_DATE));
            if (IsUtc)
            {
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                text.Value = Formatter.DateTime(date) + " UTC";
            }
            else
            {
                text.Value = Formatter.DateTime(date);
            }
        }
    }
}