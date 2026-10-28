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
    /// 导出 PDF：打开该打印操作对应的打印页，由浏览器端把版式导出成 PDF 文件。
    /// <para>
    /// 动作参数为 <c>mode=pdf</c>：打印页取数渲染后用 hiprint 的 <c>toPdf</c> 导出
    /// （内部是 html2canvas + jsPDF，得到的是**图片型 PDF**：文字不可选中、体积偏大，
    /// 这是浏览器端导出 PDF 的固有代价；需要可选中文字请改走服务端渲染）。
    /// 依赖的三个第三方脚本由打印页在用到时才加载，不影响正常打印。
    /// 集成方式见 <see cref="AbstractPrintOperationHyperlink"/>。
    /// </para>
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("f60eab78-1a3e-4242-8edb-5c7d560b8782")] //78ab0ef63e1a42428edb5c7d560b8782
    public sealed class PrintPdfButton : AbstractPrintOperationHyperlink
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string PrintMode
        {
            get { return PDF_MODE; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            SetContent(GetString<PrintPdfButton>());
            AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSecondary);
        }
    }
}
