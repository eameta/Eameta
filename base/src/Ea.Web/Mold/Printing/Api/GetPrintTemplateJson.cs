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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Printing;
using Ea.Json;

namespace Ea.Web.Mold.Printing.Api
{
    /// <summary>
    /// 取打印模板的载荷 JSON（设计器据此载入已有模板，继续设计）。
    /// <para>
    /// 读的是<strong>设计态副本</strong>：设计页保存的改动先落在设计态，由平台的设计态机制合并，
    /// 不影响已发布的打印。平台只把已保存的模板 JSON 交出去，
    /// 模板的解析、设计与渲染都在浏览器端由打印引擎完成。
    /// </para>
    /// </summary>
    [QueryString(PARAM_TEMPLATE, typeof(Comb), true)]
    [GuidAttribute("789cdf73-f167-4b63-a1a1-f1ec1acf6d34")] //789cdf73f1674b63a1a1f1ec1acf6d34
    internal sealed class GetPrintTemplateJson : AbstractPrintApiHandler
    {
        private const string EMPTY_PAYLOAD = "{\"panels\":[]}";

        private static readonly ILogger Logger = Log.GetLogger(typeof(GetPrintTemplateJson));

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            PrintTemplate template = GetDesigning(GetTemplate());
            PrintOperation operation = EnsurePrintAccess(template);

            JsonObject root = new JsonObject();
            root.Add("template", ParsePayload(template));
            root.Add("options", BuildOptions(operation));
            // 设计页顶部标题用：模板名称与操作全名
            // （取不到显示名时给空串，前端会保留页面自己的占位文本）
            root.AddValue("name", template.DisplayName.Get(RunningContext) ?? string.Empty);
            root.AddValue("operationName", BuildOperationName(operation));
            return root.ToJsonString();
        }

        /// <summary>
        /// 操作全名：采用平台既有口径（<c>Operation.FullDisplayName</c>，即「模块显示名.操作显示名」），
        /// 但模块显示名为空时只给操作显示名，避免出现前导的点。
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private string BuildOperationName(PrintOperation operation)
        {
            string moduleName = operation.Module == null ? null : operation.Module.DisplayName.Get(RunningContext);
            string operationName = operation.DisplayName.Get(RunningContext) ?? string.Empty;

            return string.IsNullOrEmpty(moduleName) ? operationName : $"{moduleName}.{operationName}";
        }

        /// <summary>
        /// 解析载荷：不是合法 JSON（例如粘贴出错）时退回空载荷，由设计器重新设计
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        private static JsonNode ParsePayload(PrintTemplate template)
        {
            string payload = template.GetPayloadJson();
            try
            {
                return JsonNode.Parse(payload);
            }
            catch (Exception ex)
            {
                Logger.WarnFormat("Print template \"{0}\" payload is not a valid json: {1}", template.Id, ex.Message);
                return JsonNode.Parse(EMPTY_PAYLOAD);
            }
        }

        /// <summary>
        /// 打印选项（预览与份数，配置在打印操作上）——前端据此决定渲染后是否直接进入打印
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private static JsonObject BuildOptions(PrintOperation operation)
        {
            JsonObject options = new JsonObject();
            options.AddValue("preview", operation.EnablePreview);
            options.AddValue("copies", operation.Copies);
            return options;
        }
    }
}
