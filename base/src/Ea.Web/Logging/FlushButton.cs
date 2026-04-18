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

using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    sealed class FlushButton : HtmlButton
    {
        /// <summary>
        /// 
        /// </summary>
        public FlushButton()
        {
            FollowupAction = ButtonFollowupAction.None;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Content = GetString(UsualText.Refresh);
            AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            base.OnPostBackEventRaised(eventArgument);
            Log.FlushBuffers();
        }
    }
}
