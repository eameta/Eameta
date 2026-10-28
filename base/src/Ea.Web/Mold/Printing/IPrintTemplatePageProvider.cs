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

namespace Ea.Web.Mold.Printing
{
    /// <summary>
    /// 打印前端页面的提供者：把「打印操作 + 它的打印模板」映射到承载它们的前端页面（设计页 / 打印页）。
    /// <para>
    /// 平台的职责边界是“后端数据与模板 JSON 存储”，因此这里<strong>只提供页面地址</strong>，
    /// 页面本身是平台静态资源（wwwroot 下的 HTML + JS），由打印引擎（hiprint）在浏览器端
    /// 完成模板的设计、解析与渲染；页面再通过平台 API 取字段元数据、模板 JSON 与业务数据。
    /// </para>
    /// <para>
    /// 打印页是按<strong>打印操作</strong>打开的：同一个操作可有多个模板（版式），
    /// 页面自己取该操作的模板清单并在页内切换，因此打印入口不必绑定某一个模板。
    /// </para>
    /// <para>
    /// 新增一种打印引擎时，只需实现本接口 + 元模型派生类型（模板载荷）+ 对应的静态页面，
    /// 打印入口与既有代码无需改动。
    /// </para>
    /// </summary>
    public interface IPrintTemplatePageProvider
    {
        /// <summary>
        /// 是否负责该打印操作下的模板页面（该操作下存在本引擎的模板时为是）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        bool CanProvide(IRunningContext runningContext, PrintOperation operation);

        /// <summary>
        /// “设计模板”入口的显示文本（各引擎自报，避免通用页面引用具体引擎资源）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string GetDesignLinkText(IRunningContext runningContext);

        /// <summary>
        /// 设计页地址（新窗口打开；页面自行通过 API 取字段元数据与模板 JSON）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        string GetDesignPageUrl(IRunningContext runningContext, HttpRequest request, PrintTemplate template);

        /// <summary>
        /// 打印页地址（按打印操作打开，页面内切换该操作的模板）。
        /// <para>
        /// 不带数据标识时按打印操作配置的批量范围打印；带数据标识时只打印这些数据
        /// （明细页传当前这一条，列表页传勾选行或当前页行）。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="operation"></param>
        /// <param name="dataKeys">数据标识（可为空引用或空集合）</param>
        /// <returns></returns>
        string GetPrintPageUrl(IRunningContext runningContext, HttpRequest request, PrintOperation operation, IEnumerable<DataKey> dataKeys);
    }
}
