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
using Ea.Web.Iconic;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractHtmlButton : AbstractHtmlContainerElementControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractHtmlButton()
            : base(HtmlTag.Button)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractHtmlButton(DataResourceCreatingType dataResourceCreatingType)
            : base(HtmlTag.Button, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool FocusInEnable
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool EnableFocusOut
        {
            get { return false; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            CssName.Add(BtnCssName.Btn, BtnCssName.BtnPrimary);
        }
    }
}