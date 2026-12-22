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
using Ea.Data;
using Ea.Design;
using Ea.Web.Mold.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MultiBiciteBfieldPickerPopupPresenceProvider : AbstractPresenceProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        protected override MatchLevel Match(IRunningContext runningContext, Control root)
        {
            return root is MultiBiciteBfieldPickerPopup ? MatchLevel.BestMatch : MatchLevel.NoMatch;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        protected override void Create(IRunningContext runningContext, Control root)
        {
            root.Controls.Clear();

            Kernel kernel = runningContext.Kernel;
            MultiBiciteBfieldPickerPopupResponderExtension extension = root.Responder.GetExtension<MultiBiciteBfieldPickerPopupResponderExtension>(runningContext);

            // 页头
            ControlAnatomy.Create<MdiHead>(runningContext)
                .SetDynamicPresence(kernel.GetTypeId<MultiBiciteBfieldPickerPopupMdiHeadDynamicPresence>())
                .AppendTo(ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Head).AppendTo(root.Controls).Controls);

            HtmlDiv body = ControlAnatomy.Create<HtmlDiv>(runningContext).AddCss(MdiPartCssName.Body).AppendTo<HtmlDiv>(root.Controls);
            if (extension.IsHeight100())
            {
                body.AddCss(FlexCssName.FlexGrow1);
            }

            RequestedTabControl tabControl = ControlAnatomy.Create<RequestedTabControl>(runningContext);
            tabControl.SetDynamicPresence(kernel.GetTypeId<MultiBiciteBfieldPickerPopupTabsDynamicPresence>());
            tabControl.AppendTo(body.Controls);
            if (extension.IsHeight100())
            {
                tabControl.AddCss(DisplayCssName.DFlex, FlexCssName.FlexColumn, SizingCssName.H100, OverflowCssName.OverflowHidden);
            }
        }
    }
}
