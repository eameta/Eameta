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
using System.Runtime.InteropServices;
using System.Text.Json;
using Ea.Xml;

namespace Ea.Data.Printing.HiPrint
{
    /// <summary>
    /// hiprint 打印模板：模板载荷即 hiprint 的模板 JSON（<c>hiprintTemplate.getJson()</c> 的产物）。
    /// <para>
    /// 该 JSON 是 hiprint 的私有格式（当前对应 hiprint 2.5.4），仅由本类型与对应渲染器解释；
    /// 基类 <see cref="PrintTemplate"/> 不感知具体格式，因此今后接入其它打印引擎只需新增同类派生类型。
    /// </para>
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9a31bdb0-784e-4078-ab83-32d58e90d8b0")] //b0bd319a4e787840ab8332d58e90d8b0
    public sealed class HiPrintTemplate : PrintTemplate
    {
        /// <summary>
        /// 当前支持的 hiprint 模板版本（hiprint 升级可能改变模板 JSON 结构）
        /// </summary>
        public const string CURRENT_ENGINE_VERSION = "2.5.4";

        private const string PANELS = "panels";
        private const string PRINT_ELEMENTS = "printElements";
        private const string PRINT_ELEMENT_TYPE = "printElementType";
        private const string OPTIONS = "options";
        private const string FIELD = "field";
        private const string COLUMNS = "columns";
        private const string TYPE = "type";
        private const string TYPE_TABLE = "table";

        /// <summary>
        /// hiprint 模板 JSON
        /// </summary>
        public string TemplateJson
        {
            get;
            set;
        }

        /// <summary>
        /// 生成模板 JSON 的 hiprint 版本（用于识别旧模板，版本不一致时提示重新设计）
        /// </summary>
        public string EngineVersion
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsEmpty
        {
            get { return string.IsNullOrWhiteSpace(TemplateJson); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetPayloadJson()
        {
            // 空模板给一份合法的空载荷，前端据 panels 是否为空决定“有没有内容可打印”
            return string.IsNullOrWhiteSpace(TemplateJson) ? "{\"panels\":[]}" : TemplateJson;
        }

        /// <summary>
        /// 解析模板 JSON 中引用的字段名（即 <see cref="Bfield.Name"/>）。
        /// <para>
        /// 规则与 hiprint 保持一致（hiprint 自身按 <c>options.field || printElementType.field</c> 取字段）：
        /// 普通元素取其 <c>field</c>；表格元素（type 为 table）的 <c>field</c> 表示「数据源字段」
        /// （主从打印时对应从表数据源承载的字段名），因此表格元素只收集其各列的 <c>field</c>。
        /// </para>
        /// </summary>
        /// <returns></returns>
        public override ICollection<string> GetReferencedFields()
        {
            List<string> fields = new List<string>();
            if (string.IsNullOrWhiteSpace(TemplateJson))
            {
                return fields;
            }

            using (JsonDocument document = JsonDocument.Parse(TemplateJson))
            {
                JsonElement panels;
                if (!document.RootElement.TryGetProperty(PANELS, out panels) || panels.ValueKind != JsonValueKind.Array)
                {
                    return fields;
                }

                foreach (JsonElement panel in panels.EnumerateArray())
                {
                    JsonElement printElements;
                    if (panel.ValueKind != JsonValueKind.Object
                        || !panel.TryGetProperty(PRINT_ELEMENTS, out printElements)
                        || printElements.ValueKind != JsonValueKind.Array)
                    {
                        continue;
                    }

                    foreach (JsonElement element in printElements.EnumerateArray())
                    {
                        CollectElementFields(element, fields);
                    }
                }
            }

            return fields;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="element"></param>
        /// <param name="fields"></param>
        private static void CollectElementFields(JsonElement element, List<string> fields)
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                return;
            }

            JsonElement elementType, options;
            element.TryGetProperty(PRINT_ELEMENT_TYPE, out elementType);
            element.TryGetProperty(OPTIONS, out options);

            bool isTable = elementType.ValueKind == JsonValueKind.Object
                            && elementType.TryGetProperty(TYPE, out JsonElement type)
                            && type.ValueKind == JsonValueKind.String
                            && type.GetString() == TYPE_TABLE;

            if (isTable)
            {
                // 表格元素：field 是数据源字段名（从表数据的承载字段），字段引用在各列上
                JsonElement columns;
                if (options.ValueKind == JsonValueKind.Object && options.TryGetProperty(COLUMNS, out columns))
                {
                    CollectColumnFields(columns, fields);
                }

                if (elementType.TryGetProperty(COLUMNS, out columns))
                {
                    CollectColumnFields(columns, fields);
                }
                return;
            }

            // 普通元素：options.field 优先，其次 printElementType.field
            JsonElement field;
            if (options.ValueKind == JsonValueKind.Object && options.TryGetProperty(FIELD, out field))
            {
                AddField(field, fields);
                return;
            }

            if (elementType.ValueKind == JsonValueKind.Object && elementType.TryGetProperty(FIELD, out field))
            {
                AddField(field, fields);
            }
        }

        /// <summary>
        /// 收集表格列上的字段引用（兼容列的一维与二维写法）
        /// </summary>
        /// <param name="columns"></param>
        /// <param name="fields"></param>
        private static void CollectColumnFields(JsonElement columns, List<string> fields)
        {
            if (columns.ValueKind != JsonValueKind.Array)
            {
                return;
            }

            foreach (JsonElement column in columns.EnumerateArray())
            {
                if (column.ValueKind == JsonValueKind.Array)
                {
                    // 二维写法：行 -> 列
                    CollectColumnFields(column, fields);
                }
                else if (column.ValueKind == JsonValueKind.Object && column.TryGetProperty(FIELD, out JsonElement field))
                {
                    AddField(field, fields);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        /// <param name="fields"></param>
        private static void AddField(JsonElement field, List<string> fields)
        {
            if (field.ValueKind != JsonValueKind.String)
            {
                return;
            }

            string value = field.GetString();
            if (!string.IsNullOrEmpty(value) && !fields.Contains(value))
            {
                fields.Add(value);
            }
        }
    }
}
