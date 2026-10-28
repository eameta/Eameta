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
using Ea.Data.Printing;
using Ea.Web.Data.Operational;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold.Printing
{
    /// <summary>
    /// 打印按钮组（Bootstrap 5 分裂下拉）：左侧按钮是「直接打印」，右侧箭头展开「打印预览」「导出 PDF」。
    /// <para>
    /// 结构照 Bootstrap 的 <c>btn-group + dropdown-toggle-split</c>：左侧是 <c>&lt;button type="button"&gt;</c>、
    /// 右侧是同配色的分裂箭头、下面 <c>ul.dropdown-menu</c> 里放 <c>a.dropdown-item</c>。
    /// 因为左侧按钮没有 <c>href</c>，点击由前端脚本（<c>~/print/ea-print-button.js</c>）按元素上的
    /// <c>ea-print-url</c> 打开打印页：单条场景（详情页、明细页、列表行）地址里已带该条数据的标识，
    /// 批量场景（列表页工具条）由脚本按批量范围补齐标识后再打开。
    /// 集成方式与可见性规则见 <see cref="AbstractPrintOperationHyperlink"/>。
    /// </para>
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Div)]
    [GuidAttribute("63e6cba1-3774-4f8c-9655-3d36da06f100")] //a1cbe6637437744f96553d36da06f100
    public sealed class PrintButton : AbstractPrintOperationHyperlink
    {
        /// <summary>
        /// 无地址时的占位（设计态预览外观；点它不会打开打印页）
        /// </summary>
        private const string VOID_URL = "javascript:void(0)";

        private bool single;
        private bool prepared;
        private string printUrl;
        private string previewUrl;
        private string pdfUrl;
        private PrintOperation operation;

        /// <summary>
        /// 默认动作：直接打印
        /// </summary>
        protected override string PrintMode
        {
            get { return PRINT_MODE; }
        }

        /// <summary>
        /// 三个入口都要地址，所以这里自己做装配（复用基类的准备与地址构造）。
        /// 设计态或该操作还没有模板时不装配，仅按占位渲染，便于先在页面上摆位置。
        /// </summary>
        protected override void PreRendering()
        {
            if (!Prepare(out operation))
            {
                return;
            }

            prepared = true;
            single = HasSingleData();

            // 单条场景直接把数据标识带在地址上；批量场景给出不带标识的地址，
            // 由前端脚本按批量范围补齐后再打开
            printUrl = single ? BuildSingleUrl(PRINT_MODE) : BuildBatchUrl(PRINT_MODE);
            previewUrl = single ? BuildSingleUrl(PREVIEW_MODE) : BuildBatchUrl(PREVIEW_MODE);
            pdfUrl = single ? BuildSingleUrl(PDF_MODE) : BuildBatchUrl(PDF_MODE);

            // 默认动作是 <button>（没有 href），单条与批量都由脚本打开，所以这里无条件注册
            RegisterPrintScript();
        }

        /// <summary>
        /// 输出 Bootstrap 5 的分裂下拉（btn-group + dropdown-toggle-split）
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.AddAttribute("class", Css.CssName.ToString(RunningContext, BtnGroupCssName.BtnGroup));
            writer.RenderBeginTag(HtmlTag.Div);

            // 左半：默认动作（直接打印）——照分裂下拉的结构用 <button>，点击交给前端脚本
            writer.AddAttribute("type", "button");
            writer.AddAttribute("class", ButtonClass(BtnCssName.BtnPrimary));
            AddEntryAttributes(writer, printUrl, PRINT_MODE);
            writer.RenderBeginTag(HtmlTag.Button);
            writer.Write(GetString<PrintButton>());
            writer.RenderEndTag();

            // 右半：分裂箭头，展开其余动作
            writer.AddAttribute("type", "button");
            writer.AddAttribute("class", ButtonClass(BtnCssName.BtnPrimary, DropdownCssName.DropdownToggle, DropdownCssName.DropdownToggleSplit));
            writer.AddAttribute("data-bs-toggle", "dropdown");
            writer.AddAttribute("aria-expanded", "false");
            writer.RenderBeginTag(HtmlTag.Button);
            writer.AddAttribute("class", "visually-hidden");
            writer.RenderBeginTag(HtmlTag.Span);
            writer.Write(GetString<PrintButton>());
            writer.RenderEndTag();
            writer.RenderEndTag();

            // 菜单：打印预览 / 导出 PDF
            writer.AddAttribute("class", DropdownClass(DropdownCssName.DropdownMenu));
            writer.RenderBeginTag(HtmlTag.Ul);

            RenderMenuItem(writer, previewUrl, PREVIEW_MODE, GetString<PrintPreviewHyperlink>());
            RenderMenuItem(writer, pdfUrl, PDF_MODE, GetString<PrintPdfButton>());

            writer.RenderEndTag();
            writer.RenderEndTag();
        }

        /// <summary>
        /// 下拉项（保留 &lt;a&gt;：Bootstrap 的 dropdown-item 就是链接，单条场景还能直接写 href）
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="url"></param>
        /// <param name="mode"></param>
        /// <param name="content"></param>
        private void RenderMenuItem(HtmlWriter writer, string url, string mode, string content)
        {
            writer.RenderBeginTag(HtmlTag.Li);
            writer.AddAttribute("class", DropdownClass(DropdownCssName.DropdownItem));
            // href 一律留空链接：点击由脚本按元素上的 ea-print-url 处理（理由见 AbstractPrintOperationHyperlink）
            writer.AddAttribute("href", VOID_URL);
            AddEntryAttributes(writer, url, mode);
            writer.RenderBeginTag(HtmlTag.A);
            writer.Write(content);
            writer.RenderEndTag();
            writer.RenderEndTag();
        }

        /// <summary>
        /// 打印入口元素上的数据属性：地址 + 动作（批量场景再加批量范围与勾选行的隐藏域）。
        /// 动作已经拼在地址里了，属性里的 mode 主要供排障与前端脚本将来使用。
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="url"></param>
        /// <param name="mode"></param>
        private void AddEntryAttributes(HtmlWriter writer, string url, string mode)
        {
            writer.AddAttribute(URL_ATTRIBUTE, string.IsNullOrEmpty(url) ? VOID_URL : url);
            writer.AddAttribute(MODE_ATTRIBUTE, mode);

            if (!prepared || single || operation == null)
            {
                return;
            }

            writer.AddAttribute(SCOPE_ATTRIBUTE, operation.BatchScope.ToString());

            if (DataContext.Contains<BatchChoice>())
            {
                // 勾选行的数据标识承载在列表页的隐藏域里（见 Ea.UI.tableEa.js）
                writer.AddAttribute(INPUT_ATTRIBUTE, DataContext.Get<BatchChoice>().InputClientId);
            }
        }

        /// <summary>
        /// 取按钮类名（btn + 配色）
        /// </summary>
        /// <param name="btnCss"></param>
        /// <returns></returns>
        private string ButtonClass(BtnCssName btnCss)
        {
            return Css.CssName.ToString(RunningContext, BtnCssName.Btn) + " " + Css.CssName.ToString(RunningContext, btnCss);
        }

        /// <summary>
        /// 取按钮类名（btn + 配色 + 下拉相关类）
        /// </summary>
        /// <param name="btnCss"></param>
        /// <param name="cssNames"></param>
        /// <returns></returns>
        private string ButtonClass(BtnCssName btnCss, params DropdownCssName[] cssNames)
        {
            string result = ButtonClass(btnCss);
            foreach (DropdownCssName cssName in cssNames)
            {
                result += " " + Css.CssName.ToString(RunningContext, cssName);
            }
            return result;
        }

        /// <summary>
        /// 取下拉类名
        /// </summary>
        /// <param name="cssName"></param>
        /// <returns></returns>
        private string DropdownClass(DropdownCssName cssName)
        {
            return Css.CssName.ToString(RunningContext, cssName);
        }
    }
}
