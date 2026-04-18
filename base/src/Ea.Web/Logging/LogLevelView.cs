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
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class LogLevelView : Control
    {
        private readonly HtmlSpan span;

        /// <summary>
        /// 
        /// </summary>
        public LogLevelView()
        {
            Controls.Add(span = new HtmlSpan());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            span.AddCss(BadgeCssName.Badge, BorderCssName.RoundedPill);

            SimpleTableRow row = DataContext.Get<SimpleTableRow>();
            int levelValue = row.Get<int>(LogPersistence.FIELD_LEVEL);
            LogLevel level = LogItem.GetLevel(levelValue);
            span.Content = GetString(level);

            switch (level)
            {
                case LogLevel.ERROR:
                case LogLevel.FATAL:
                    span.AddCss(BgCssName.BgDanger);
                    break;

                case LogLevel.WARN:
                    span.AddCss(BgCssName.BgWarning);
                    break;

                case LogLevel.INFO:
                    span.AddCss(BgCssName.BgInfo);
                    break;

                default:
                    span.AddCss(BgCssName.BgSecondary);
                    break;
            }
        }
    }
}