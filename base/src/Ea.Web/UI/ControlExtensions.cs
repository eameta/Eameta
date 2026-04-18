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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class ControlExtensions
    {
        /// <summary>
        /// 用ColAuto包装
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static HtmlDiv WrapColAuto(this Control control)
        {
            HtmlDiv colAuto = new HtmlDiv();
            colAuto.AddCss(LayoutCssName.ColAuto);
            colAuto.Controls.Add(control);
            return colAuto;
        }

        /// <summary>
        /// 用ColAuto包装，并设置垂直居中
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public static HtmlDiv WrapColAutoVtCenter(this Control control)
        {
            HtmlDiv colAuto = new HtmlDiv();
            colAuto.AddCss(LayoutCssName.ColAuto, DisplayCssName.DFlex, FlexCssName.AlignItemsCenter);
            colAuto.Controls.Add(control);
            return colAuto;
        }
    }
}
