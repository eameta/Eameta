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
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Data.Printing;
using Ea.Json;

namespace Ea.Web.Mold.Printing.Api
{
    /// <summary>
    /// 取打印数据：把模板载荷、业务数据与打印选项交给前端，由打印引擎在浏览器端渲染与打印。
    /// <para>
    /// 三种取数口径（见 <see cref="PrintBatchScope"/>，配置在模板所属的打印操作上）：
    /// 1) 只打一条：带 <c>dk</c>（明细页的打印入口）；
    /// 2) 打一批：带 <c>keys</c>（列表页的“勾选行 / 当前页行”，数据标识由列表页在打开打印页时带出）；
    /// 3) 不带数据标识：按打印操作用的查询操作重新查询（<see cref="PrintBatchScope.All"/>），
    ///    并受操作配置的最大行数限制。
    /// </para>
    /// <para>
    /// 权限与数据范围一律取自打印操作引用的查询操作（打印不会带出查询看不到的数据）：
    /// 打印操作本身先过一遍操作权限，单条/批量再逐条校验数据范围，全量则把数据范围拼进查询条件。
    /// </para>
    /// </summary>
    [QueryString(PARAM_TEMPLATE, typeof(Comb), true)]
    [QueryString(PARAM_DATA_KEY, typeof(string), false)]
    [QueryString(PARAM_DATA_KEYS, typeof(string), false)]
    [GuidAttribute("8811f769-49c5-4aa0-9cc5-b580bb423ba2")] //8811f76949c54aa09cc5b580bb423ba2
    internal sealed class GetPrintData : AbstractPrintApiHandler
    {
        /// <summary>
        /// 单条打印的数据标识参数名（与前端打印页的地址参数一致）
        /// </summary>
        public const string PARAM_DATA_KEY = "dk";

        /// <summary>
        /// 批量打印的数据标识参数名（多个以逗号分隔）
        /// </summary>
        public const string PARAM_DATA_KEYS = "keys";

        private static readonly ILogger Logger = Log.GetLogger(typeof(GetPrintData));

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            PrintTemplate template = GetTemplate();
            PrintOperation operation = EnsurePrintAccess(template);

            IList<Edata> rows = null;
            try
            {
                rows = QueryRows(operation);

                JsonObject root = new JsonObject();
                root.Add("template", ParsePayload(template));
                root.Add("data", PrintDataBuilder.BuildRows(RunningContext, operation, rows));
                root.Add("options", BuildOptions(operation));
                string result = root.ToJsonString();

                WritePrintDataLog(template, operation, rows.Count, stopwatch.Elapsed, null);
                return result;
            }
            catch (Exception ex)
            {
                WritePrintDataLog(template, operation, rows == null ? 0 : rows.Count, stopwatch.Elapsed, ex);
                throw;
            }
        }

        /// <summary>
        /// 写入一条打印汇总（每次服务端取数一条）
        /// </summary>
        /// <param name="template"></param>
        /// <param name="operation"></param>
        /// <param name="rowCount"></param>
        /// <param name="elapsed"></param>
        /// <param name="error"></param>
        private void WritePrintDataLog(PrintTemplate template, PrintOperation operation, int rowCount, TimeSpan elapsed, Exception error)
        {
            try
            {
                string mode;
                QueryString.TryGet<string>("mode", out mode);
                Dictionary<string, object> detail = new Dictionary<string, object>()
                {
                    ["TemplateId"] = template == null ? String.Empty : template.Id.ToString(),
                    ["OperationId"] = operation == null ? String.Empty : operation.Id.ToString(),
                    ["Mode"] = mode ?? String.Empty,
                    ["Rows"] = rowCount,
                    ["ElapsedMs"] = (long)elapsed.TotalMilliseconds,
                    ["Error"] = error == null ? String.Empty : EaException.Brief(error)
                };
                string detailJson = JsonUtil.Serialize(RunningContext.Kernel, detail).ToString();
                int entitySn = operation == null || operation.Bentity == null ? 0 : operation.Bentity.Entity.Sn;
                Ea.Logging.AuditEntry entry = Ea.Logging.AuditEntry.ForData(new DataKey(entitySn, Comb.Empty), Ea.Logging.AuditAction.Print, null, rowCount, detailJson);
                entry.Result = error == null ? Ea.Logging.AuditResult.Success : Ea.Logging.AuditResult.Failure;
                Logger.Audit(entry);
            }
            catch (Exception ex)
            {
                // 审核日志写入失败不影响打印
                Logger.Warn("Fail to write data log for print.", ex);
            }
        }

        /// <summary>
        /// 取数：单条 / 指定集合 / 全量（数据范围与可读字段一律以打印操作自身为准）
        /// </summary>
        /// <param name="operation">打印操作（自己就是取数操作）</param>
        /// <returns></returns>
        private IList<Edata> QueryRows(PrintOperation operation)
        {
            string dataKey;
            if (QueryString.TryGet<string>(PARAM_DATA_KEY, out dataKey) && !string.IsNullOrWhiteSpace(dataKey))
            {
                Edata single = PrintDataQuery.GetSingle(RunningContext, operation, ParseDataKey(dataKey));
                if (single == null)
                {
                    // 数据不存在或不在数据范围内：不打印，也不把它当作错误（列表可能刚好被改过）
                    Logger.WarnFormat("Print data \"{0}\" is missing or out of range.", dataKey);
                    return new List<Edata>();
                }
                return new List<Edata> { single };
            }

            string keys;
            if (QueryString.TryGet<string>(PARAM_DATA_KEYS, out keys) && !string.IsNullOrWhiteSpace(keys))
            {
                return PrintDataQuery.ListByKeys(RunningContext, operation, ParseDataKeys(keys), operation.BatchMaxRows);
            }

            // 没有数据标识时，只有「单条以外的形态 + 全部范围」才允许服务端取全量；
            // 否则会打印出操作配置范围之外的数据（勾选行 / 当前页行必须由列表页带出）。
            if (operation.DataSource == PrintDataSource.Single || operation.BatchScope != PrintBatchScope.All)
            {
                Logger.WarnFormat("Print operation \"{0}\" needs data keys (dataSource: {1}, batchScope: {2}).", operation.Id, operation.DataSource, operation.BatchScope);
                return new List<Edata>();
            }

            return PrintDataQuery.ListAll(RunningContext, operation.Bentity, operation, operation.BatchMaxRows);
        }

        /// <summary>
        /// 解析载荷（不是合法 JSON 时退回空载荷，前端会给出“模板还没有内容”的提示）
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        private JsonNode ParsePayload(PrintTemplate template)
        {
            try
            {
                return JsonNode.Parse(template.GetPayloadJson());
            }
            catch (Exception ex)
            {
                Logger.WarnFormat("Print template \"{0}\" payload is not a valid json: {1}", template.Id, ex.Message);
                return JsonNode.Parse("{\"panels\":[]}");
            }
        }

        /// <summary>
        /// 打印选项（预览与份数，配置在打印操作上）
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

        /// <summary>
        /// 解析单个数据标识（非法格式时抛出校验异常）
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static DataKey ParseDataKey(string text)
        {
            try
            {
                return Plain.DeserializeDataKey(text);
            }
            catch (Exception ex)
            {
                throw new ValidatingException($"数据标识 \"{text}\" 的格式不正确。", ex);
            }
        }

        /// <summary>
        /// 解析批量数据标识（非法项直接跳过，避免一个坏标识导致整批打不出来）
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static List<DataKey> ParseDataKeys(string text)
        {
            List<DataKey> keys = new List<DataKey>();
            foreach (string item in text.Split(','))
            {
                string value = item.Trim();
                if (value.Length == 0)
                {
                    continue;
                }

                try
                {
                    keys.Add(Plain.DeserializeDataKey(value));
                }
                catch (Exception ex)
                {
                    Logger.WarnFormat("Skip invalid print data key \"{0}\": {1}", value, ex.Message);
                }
            }
            return keys;
        }
    }
}
