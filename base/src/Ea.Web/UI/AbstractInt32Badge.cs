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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractInt32Badge : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractInt32Badge() : base(HtmlTag.Span)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public BgCssName GtCssName
        {
            get;
            set;
        } = BgCssName.BgInfo;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual int GetValue()
        {
            return 0;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            int value = GetValue();

            CssName.Add(BadgeCssName.Badge, BorderCssName.RoundedPill);
            if (value > 0)
            {
                CssName.Add(GtCssName);
            }
            else
            {
                CssName.Add(BgCssName.BgSecondary);
            }
            Content = value.ToString();
        }
    }
}
