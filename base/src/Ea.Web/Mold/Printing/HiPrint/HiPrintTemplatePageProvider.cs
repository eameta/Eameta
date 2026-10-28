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
using System.Text;
using Ea.Data;
using Ea.Data.Printing;
using Ea.Data.Printing.HiPrint;
using Ea.Net;
using Ea.Web.Mold.Printing.Api;

namespace Ea.Web.Mold.Printing.HiPrint
{
    /// <summary>
    /// hiprint 的打印页面提供者。
    /// <para>
    /// hiprint 的前端库（jQuery 插件、样式、设计器与渲染引擎）与平台自己写的承载页、适配脚本
    /// 都在应用的静态资源目录里（<c>~/hiprint/</c> 与 <c>~/print/</c>）；
    /// 这里只负责把「打印操作与它的模板」映射到承载它们的页面地址，并把页面要调用的平台 API 地址一并带上，
    /// 因此页面对平台“零依赖”（不引平台的全局样式与脚本），也不需要前端硬编码任何 API 路径。
    /// </para>
    /// <para>
    /// 设计页地址参数：
    /// <list type="bullet">
    /// <item><description><c>t</c>：打印模板标识</description></item>
    /// <item><description><c>fieldsUrl</c>/<c>templateUrl</c>/<c>saveUrl</c>：设计页使用的平台 API 地址</description></item>
    /// </list>
    /// 打印页地址参数：
    /// <list type="bullet">
    /// <item><description><c>op</c>：打印操作标识（页面据此列出该操作的模板并在页内切换）</description></item>
    /// <item><description><c>templatesUrl</c>：取该操作下模板清单的平台 API 地址</description></item>
    /// <item><description><c>dataUrl</c>：取打印数据的平台 API 地址（页面选定模板后补上 <c>t</c> 参数）</description></item>
    /// <item><description><c>dk</c>/<c>keys</c>：数据标识（由打印入口带出，页面自行读取并回传）</description></item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class HiPrintTemplatePageProvider : IPrintTemplatePageProvider
    {
        /// <summary>
        /// 设计页（应用相对路径，由平台统一处理应用部署路径）
        /// </summary>
        public const string DESIGN_PAGE = "~/print/design.html";

        /// <summary>
        /// 打印页（应用相对路径）
        /// </summary>
        public const string PRINT_PAGE = "~/print/print.html";

        /// <summary>
        /// 模板标识参数名
        /// </summary>
        public const string PARAM_TEMPLATE = "t";

        /// <summary>
        /// 打印操作标识参数名
        /// </summary>
        public const string PARAM_OPERATION = "op";

        /// <summary>
        /// 单条打印的数据标识参数名
        /// </summary>
        public const string PARAM_DATA_KEY = "dk";

        /// <summary>
        /// 批量打印的数据标识参数名（多个以逗号分隔）
        /// </summary>
        public const string PARAM_DATA_KEYS = "keys";

        /// <summary>
        /// 取字段元数据的 API 地址参数名
        /// </summary>
        public const string PARAM_FIELDS_URL = "fieldsUrl";

        /// <summary>
        /// 取模板 JSON 的 API 地址参数名
        /// </summary>
        public const string PARAM_TEMPLATE_URL = "templateUrl";

        /// <summary>
        /// 保存模板 JSON 的 API 地址参数名
        /// </summary>
        public const string PARAM_SAVE_URL = "saveUrl";

        /// <summary>
        /// 取打印模板清单的 API 地址参数名
        /// </summary>
        public const string PARAM_TEMPLATES_URL = "templatesUrl";

        /// <summary>
        /// 取打印数据的 API 地址参数名
        /// </summary>
        public const string PARAM_DATA_URL = "dataUrl";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public bool CanProvide(IRunningContext runningContext, PrintOperation operation)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(operation), operation);

            foreach (PrintTemplate template in runningContext.Service<IPrintTemplateService>().GetAll(operation.Id))
            {
                if (template is HiPrintTemplate)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesignLinkText(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        public string GetDesignPageUrl(IRunningContext runningContext, HttpRequest request, PrintTemplate template)
        {
            SimpleUrlBuilder builder = new SimpleUrlBuilder(DESIGN_PAGE)
                .Add(PARAM_TEMPLATE, template.Id)
                .Add(PARAM_FIELDS_URL, BuildTemplateApiUrl<GetPrintTemplateFields>(runningContext, request, template))
                .Add(PARAM_TEMPLATE_URL, BuildTemplateApiUrl<GetPrintTemplateJson>(runningContext, request, template))
                .Add(PARAM_SAVE_URL, BuildTemplateApiUrl<SavePrintTemplateJson>(runningContext, request, template));
            return ResolvePageUrl(runningContext, request, builder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="operation"></param>
        /// <param name="dataKeys"></param>
        /// <returns></returns>
        public string GetPrintPageUrl(IRunningContext runningContext, HttpRequest request, PrintOperation operation, IEnumerable<DataKey> dataKeys)
        {
            SimpleUrlBuilder builder = new SimpleUrlBuilder(PRINT_PAGE)
                .Add(PARAM_OPERATION, operation.Id)
                .Add(PARAM_TEMPLATES_URL, BuildOperationApiUrl<GetPrintTemplates>(runningContext, request, operation))
                .Add(PARAM_DATA_URL, BuildDataApiUrl(runningContext, request));

            string keys = BuildDataKeys(dataKeys);
            if (!string.IsNullOrEmpty(keys))
            {
                builder.Add(PARAM_DATA_KEYS, keys);
            }

            return ResolvePageUrl(runningContext, request, builder);
        }

        /// <summary>
        /// 把页面地址解析为<strong>可直接使用</strong>的地址（含应用部署路径）。
        /// <para>
        /// 页面地址由 <c>~/</c> 形式给出，只有经过平台的地址解析才会带上部署路径；
        /// 本类的返回值既可能用于平台链接控件（会再解析一次，幂等），
        /// 也可能被直接写进 HTML 属性交给前端脚本打开（不会再解析），
        /// 因此这里统一解析，避免出现 <c>/~/print/print.html</c> 这种 404 地址。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="builder"></param>
        /// <returns></returns>
        private static string ResolvePageUrl(IRunningContext runningContext, HttpRequest request, SimpleUrlBuilder builder)
        {
            return request.ResolveUrl(runningContext, builder.ToUrl(runningContext));
        }

        /// <summary>
        /// 生成某个「按模板」的打印 API 的绝对地址（带模板标识，页面直接调用即可）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        private static string BuildTemplateApiUrl<T>(IRunningContext runningContext, HttpRequest request, PrintTemplate template)
        {
            return UrlBuilder.Create<T>(runningContext.Kernel)
                .Add(PARAM_TEMPLATE, template.Id)
                .ToAbsoluteUrl(runningContext, request);
        }

        /// <summary>
        /// 生成某个「按打印操作」的打印 API 的绝对地址（带操作标识，页面直接调用即可）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        private static string BuildOperationApiUrl<T>(IRunningContext runningContext, HttpRequest request, PrintOperation operation)
        {
            return UrlBuilder.Create<T>(runningContext.Kernel)
                .Add(PARAM_OPERATION, operation.Id)
                .ToAbsoluteUrl(runningContext, request);
        }

        /// <summary>
        /// 生成取打印数据的 API 绝对地址（不带模板标识：模板由页面按用户选择补上）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private static string BuildDataApiUrl(IRunningContext runningContext, HttpRequest request)
        {
            return UrlBuilder.Create<GetPrintData>(runningContext.Kernel)
                .ToAbsoluteUrl(runningContext, request);
        }

        /// <summary>
        /// 把数据标识拼成页面参数（多个以逗号分隔；数据标识的文本形式为 <c>表序号.主键</c>）
        /// </summary>
        /// <param name="dataKeys"></param>
        /// <returns></returns>
        private static string BuildDataKeys(IEnumerable<DataKey> dataKeys)
        {
            if (dataKeys == null)
            {
                return null;
            }

            StringBuilder builder = new StringBuilder();
            foreach (DataKey dataKey in dataKeys)
            {
                if (builder.Length > 0)
                {
                    builder.Append(',');
                }
                builder.Append(dataKey.ToString());
            }
            return builder.ToString();
        }
    }
}
