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
    /// 直接打印：打开该打印操作对应的打印页后**立即**调起打印（不等用户确认预览）。
    /// <para>
    /// 动作参数固定为 <c>mode=print</c>：打印页渲染完版式就打印，与打印操作上
    /// 「是否预览」的配置无关 —— 那个配置只在没有指定动作时（例如从菜单直接打开打印页）生效。
    /// 集成方式见 <see cref="AbstractPrintOperationHyperlink"/>。
    /// </para>
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("ce95cb89-b687-4591-bdf6-20f4cb571c59")] //89cb95ce87b69145bdf620f4cb571c59
    public sealed class PrintInstantButton : AbstractPrintOperationHyperlink
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string PrintMode
        {
            get { return PRINT_MODE; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            SetContent(GetString<PrintInstantButton>());
            AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary);
        }
    }
}
