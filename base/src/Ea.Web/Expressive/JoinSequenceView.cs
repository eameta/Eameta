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
using Ea.Data.Expressive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public class JoinSequenceView: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public bool EndEntityIsShow
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence Value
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

            if (Value == null)
            {
                return;
            }

            foreach (JoinSegment segment in Value)
            {
                HtmlSpan badge = new HtmlSpan();
                Controls.Add(badge);
                badge.AddCss(BadgeCssName.Badge, TextCssName.FontWeightNormal, segment.IsNegative ? BgCssName.TextBgWarning : BgCssName.TextBgSuccess, SpacingCssName.ME1);
                badge.Content = JoinSequenceUtil.GetDisplayName(RunningContext, segment);
                badge.AddAttribute(HtmlAttribute.Title, segment.ToString());
            }

            if (EndEntityIsShow)
            {
                Bentity endBentity = GetBentity(Value.EndEntity.Name);
                new HtmlSpan()
                    .SetContent(endBentity.DisplayName.Get(RunningContext) ?? endBentity.EntityName)
                    .AddCss(BadgeCssName.Badge, TextCssName.FontWeightNormal, BgCssName.TextBgInfo, BorderCssName.RoundedPill)
                    .AddAttribute(HtmlAttribute.Title, endBentity.EntityName)
                    .AppendTo(Controls);
            }
        }
    }
}
