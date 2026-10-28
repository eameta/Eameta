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

using System.Collections.Generic;
using Ea.Data;
using Ea.Data.Printing;
using Ea.Web.Data.Operational;
using Ea.Web.UI;

namespace Ea.Web.Mold.Printing
{
    /// <summary>
    /// 打印入口控件的公共基类：把「打印操作 + 本引擎的页面提供者」解析成打印页地址，
    /// 并按数据上下文自动区分两种用法。
    /// <para>
    /// 1) 数据上下文里有当前这条数据（详情页、明细页、列表行）——只处理这一条；
    ///    「数据项名称」（DataName）留空即取当前数据项：详情页与单数据面板的记录都注册在默认数据项上；
    /// 2) 数据上下文里没有单条数据（列表页的工具条）——按打印操作配置的批量范围处理，
    ///    数据标识（勾选行 / 当前页行）在浏览器端才拿得到，因此交给前端脚本
    ///    （<c>~/print/ea-print-button.js</c>）按范围收集后再打开打印页。
    /// </para>
    /// <para>
    /// 具体动作（预览 / 直接打印 / 导出 PDF）作为 <c>mode</c> 参数附在打印页地址上、由打印页执行 ——
    /// 于是所有打印入口复用同一条「取模板清单 → 取数 → hiprint 渲染」的链路，进入后还能自由切换
    /// 该操作的其它模板；打印页是平台的静态资源（前端承载页 + hiprint 渲染引擎），所以本族控件都是
    /// 「链接」，不套平台的回发与操作执行流程。
    /// </para>
    /// <para>
    /// 可见性由打印操作决定：操作权限与数据范围分别由
    /// <see cref="Ea.Web.Operational.OperationHyperlink.PreRendering"/> 与
    /// <see cref="BentityOperationHyperlink.PreRendering"/> 完成，看不到的数据不会出现打印入口。
    /// 另一方面，打印页自身的取数也会再校验一次权限（打印页可以被直接打开）。
    /// </para>
    /// </summary>
    public abstract class AbstractPrintOperationHyperlink : BentityOperationHyperlink
    {
        /// <summary>
        /// 打印预览（打开打印页，由用户确认后再打印）
        /// </summary>
        protected const string PREVIEW_MODE = "preview";

        /// <summary>
        /// 直接打印（打开打印页后立即调起打印）
        /// </summary>
        protected const string PRINT_MODE = "print";

        /// <summary>
        /// 导出 PDF（打开打印页后在浏览器端导出）
        /// </summary>
        protected const string PDF_MODE = "pdf";

        /// <summary>
        /// 批量路径的前端脚本（按批量范围收集数据标识后打开打印页）
        /// </summary>
        protected const string BATCH_SCRIPT = "~/print/ea-print-button.js";

        /// <summary>
        /// 打印页的动作参数名（与前端 ea-print-print.js 的约定一致）
        /// </summary>
        protected const string MODE_PARAM = "mode";

        /// <summary>
        /// 批量路径上承载动作的属性名（前端脚本读取后拼到打印页地址上）
        /// </summary>
        protected const string MODE_ATTRIBUTE = "ea-print-mode";

        /// <summary>
        /// 承载打印页地址的属性名（前端脚本按批量范围补齐数据标识后再打开）
        /// </summary>
        protected const string URL_ATTRIBUTE = "ea-print-url";

        /// <summary>
        /// 承载批量范围的属性名
        /// </summary>
        protected const string SCOPE_ATTRIBUTE = "ea-print-scope";

        /// <summary>
        /// 勾选行数据标识所在隐藏域的属性名
        /// </summary>
        protected const string INPUT_ATTRIBUTE = "ea-print-input";

        private IPrintTemplatePageProvider pageProvider;

        /// <summary>
        /// 该控件默认执行的动作：<c>preview</c> / <c>print</c> / <c>pdf</c>。
        /// </summary>
        protected abstract string PrintMode { get; }

        /// <summary>
        /// 准备装配：可见性、页面提供者、打印操作。派生类做多入口装配时也可以复用。
        /// </summary>
        /// <param name="operation">解析出的打印操作（不可装配时为 null）</param>
        /// <returns>是否可以继续装配</returns>
        protected bool Prepare(out PrintOperation operation)
        {
            operation = null;

            // 基类：操作权限（OperationHyperlink）与数据范围（BentityOperationHyperlink）
            base.PreRendering();
            if (!Visible)
            {
                return false;
            }

            if (!TryResolvePageProvider())
            {
                // 该操作还没有本引擎的打印模板（设计态保留，便于配置）
                Visible = IsDesigningControl;
                return false;
            }

            operation = (PrintOperation)Operation;
            return true;
        }

        /// <summary>
        /// 数据上下文里是否有单条数据（决定走单条还是批量）
        /// </summary>
        protected bool HasSingleData()
        {
            return DataContext.Contains<Edata>(DataName);
        }

        /// <summary>
        /// 单条场景的打印页地址（带该条数据的数据标识与动作）
        /// </summary>
        /// <param name="mode">动作</param>
        /// <returns></returns>
        protected string BuildSingleUrl(string mode)
        {
            ICollection<DataKey> dataKeys = new List<DataKey> { DataContext.Get<Edata>(DataName).DataKey };
            return BuildUrl(mode, dataKeys);
        }

        /// <summary>
        /// 批量场景的打印页地址（不带数据标识：由前端按批量范围补齐）
        /// </summary>
        /// <param name="mode">动作</param>
        /// <returns></returns>
        protected string BuildBatchUrl(string mode)
        {
            return BuildUrl(mode, null);
        }

        /// <summary>
        /// 把动作参数附到打印页地址上（地址可能已经带查询串）
        /// </summary>
        /// <param name="url"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        protected string AppendMode(string url, string mode)
        {
            if (string.IsNullOrEmpty(mode))
            {
                return url;
            }

            return url + (url.IndexOf('?') >= 0 ? "&" : "?") + MODE_PARAM + "=" + mode;
        }

        /// <summary>
        /// 批量场景下挂在元素上的信息：动作、批量范围、勾选行的隐藏域
        /// （由前端脚本读出，补齐数据标识后打开打印页）
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="operation"></param>
        protected void AddBatchAttributes(string mode, PrintOperation operation)
        {
            AddAttribute(URL_ATTRIBUTE, BuildBatchUrl(mode));
            AddAttribute(MODE_ATTRIBUTE, mode);
            AddAttribute(SCOPE_ATTRIBUTE, operation.BatchScope.ToString());

            if (DataContext.Contains<BatchChoice>())
            {
                // 勾选行的数据标识承载在列表页的隐藏域里（见 Ea.UI.tableEa.js）
                AddAttribute(INPUT_ATTRIBUTE, DataContext.Get<BatchChoice>().InputClientId);
            }
        }

        /// <summary>
        /// 注册打印入口脚本：带 <see cref="URL_ATTRIBUTE"/> 的元素点击后打开打印页（批量场景还会按批量范围补齐数据标识）
        /// </summary>
        protected void RegisterPrintScript()
        {
            Script.RegisterExternalJsUrl(Request.ResolveUrl(RunningContext, BATCH_SCRIPT));
            Script.RegisterAfterJs(new JavascriptBuilder().Append("window.eaPrintBatchButton && window.eaPrintBatchButton();"));
        }

        /// <summary>
        /// 打印页地址（带动作），批量场景下数据标识由前端补
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="dataKeys"></param>
        /// <returns></returns>
        private string BuildUrl(string mode, ICollection<DataKey> dataKeys)
        {
            return AppendMode(pageProvider.GetPrintPageUrl(RunningContext, Request, (PrintOperation)Operation, dataKeys), mode);
        }

        /// <summary>
        /// 查找负责该打印操作的页面提供者（该操作下存在本引擎的模板）
        /// </summary>
        /// <returns></returns>
        private bool TryResolvePageProvider()
        {
            PrintOperation operation = Operation as PrintOperation;
            if (operation == null)
            {
                return false;
            }

            foreach (IPrintTemplatePageProvider provider in RunningContext.Kernel.Extension.CreateInstances<IPrintTemplatePageProvider>())
            {
                if (provider.CanProvide(RunningContext, operation))
                {
                    pageProvider = provider;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            PrintOperation operation;
            if (!Prepare(out operation))
            {
                return;
            }

            // 单条：数据上下文里有当前这条数据（详情页、明细页、列表行上的打印入口）。
            // 数据项名称留空即“当前数据项”，与基类的数据范围校验同一口径；
            // 列表页的数据是多项，不会命中这里。
            if (HasSingleData())
            {
                // 点击一律交给脚本（见 ~/print/ea-print-button.js）：直接打印、导出 PDF 要在当前页面
                // 用隐藏 iframe 完成，打印预览要新窗口打开 —— 两者都不能让浏览器按默认行为导航。
                // 因此这里**不写真实 href**（写成空链接），从根上杜绝“当前页被导航到打印页”：
                // 代价是脚本没加载时点了没反应，而不是把设计好的行为换成一次跳转。
                SetHrefVoid0();
                AddAttribute(URL_ATTRIBUTE, BuildSingleUrl(PrintMode));
                AddAttribute(MODE_ATTRIBUTE, PrintMode);
                RegisterPrintScript();
                return;
            }

            // 批量：数据上下文里没有单条数据（列表页的工具条）
            SetHrefVoid0();
            AddBatchAttributes(PrintMode, operation);
            RegisterPrintScript();
        }
    }
}
