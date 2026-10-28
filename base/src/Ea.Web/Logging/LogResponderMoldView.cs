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
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Logging;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class LogResponderMoldView : Control
    {
        private readonly HtmlSpan span;

        /// <summary>
        /// 
        /// </summary>
        public LogResponderMoldView()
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
            Comb moldId = row.Get<Comb>(LogPersistence.FIELD_RESPONDER_MOLD_ID);
            if (moldId != Comb.Empty)
            {
                ResponderMold mold;
                if (ResponderMold.GetManager(Kernel).TryGet(moldId, out mold))
                {
                    span.Content = mold.GetDisplayName(Kernel);
                    span.AddCss(BgCssName.BgInfo);
                    return;
                }
            }

            span.AddCss(BgCssName.BgSecondary);
            span.Content = Plain.Serialize(moldId);
        }
    }
}
