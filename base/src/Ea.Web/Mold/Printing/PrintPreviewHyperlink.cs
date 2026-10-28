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

using System.Runtime.InteropServices;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold.Printing
{
    /// <summary>
    /// 打印预览：打开该打印操作对应的打印页，在页面里预览版式（可切换该操作的多个模板）。
    /// <para>
    /// 与其它打印入口的区别只在于动作参数：本控件固定带 <c>mode=preview</c>，
    /// 因此即使打印操作配置了「渲染后直接打印」，从这个入口进来也只预览、不自动打印。
    /// 集成方式见 <see cref="AbstractPrintOperationHyperlink"/>（详情页/明细页/列表行打单条，
    /// 列表页工具条按批量范围打印）。
    /// </para>
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("886fa303-57bb-41a1-852d-a30822986a67")] //03a36f88bb57a141852da30822986a67
    public sealed class PrintPreviewHyperlink : AbstractPrintOperationHyperlink
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string PrintMode
        {
            get { return PREVIEW_MODE; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            SetContent(GetString<PrintPreviewHyperlink>());
            AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary);
        }
    }
}
