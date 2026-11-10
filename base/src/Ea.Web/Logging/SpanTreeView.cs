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
using Ea.Data;
using Ea.Logging;
using Ea.Net;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 按跟踪Id展示全部跨度（由 ParentSpanId 重建树，服务端渲染）
    /// </summary>
    internal sealed class SpanTreeView : Control
    {
        private const int MAX_SPANS = 2000;

        /// <summary>
        /// 
        /// </summary>
        public SpanTreeView()
            : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            PerformanceFiltercondition condition = DataContext.Get<PerformanceFiltercondition>();
            SimpleTableRow current = DataContext.Get<SimpleTableRow>();
            Comb traceId = current.Get<Comb>(CommonPersistence.FIELD_TRACE_ID);

            PerformanceFiltercondition queryCondition = new PerformanceFiltercondition()
            {
                TraceId = traceId,
                BackupName = condition.BackupName
            };
            PagingInfo pagingInfo = new PagingInfo(MAX_SPANS, 0);
            SimpleTable table = Log.GetInquiry<IPerformanceInquiry>(Kernel).List(RunningContext, queryCondition, pagingInfo);

            List<SimpleTableRow> rows = new List<SimpleTableRow>(table.Rows);
            rows.Sort(delegate (SimpleTableRow row1, SimpleTableRow row2)
            {
                int result = row1.Get<long>(CommonPersistence.FIELD_DATE).CompareTo(row2.Get<long>(CommonPersistence.FIELD_DATE));
                return result != 0 ? result : row1.Get<long>(CommonPersistence.FIELD_SPAN_ID).CompareTo(row2.Get<long>(CommonPersistence.FIELD_SPAN_ID));
            });

            Dictionary<long, List<SimpleTableRow>> children = new Dictionary<long, List<SimpleTableRow>>();
            HashSet<long> ids = new HashSet<long>();
            foreach (SimpleTableRow row in rows)
            {
                ids.Add(row.Get<long>(CommonPersistence.FIELD_SPAN_ID));
            }
            List<SimpleTableRow> roots = new List<SimpleTableRow>();
            foreach (SimpleTableRow row in rows)
            {
                long parentSpanId = row.Get<long>(PerformancePersistence.FIELD_PARENT_SPAN_ID);
                if (parentSpanId == 0L || !ids.Contains(parentSpanId))
                {
                    roots.Add(row);
                }
                else
                {
                    CUtil.EnsureList<long, SimpleTableRow>(children, parentSpanId).Add(row);
                }
            }

            writer.AddAttribute(HtmlAttribute.Class, "table table-bordered table-hover table-sm");
            writer.AddStyleAttribute("table-layout", "fixed");
            writer.RenderBeginTag(HtmlTag.Table);

            writer.RenderBeginTag(HtmlTag.Thead);
            writer.RenderBeginTag(HtmlTag.Tr);
            WriteHead(writer, "备注", "18rem", null);
            WriteHead(writer, "耗时", "8rem", "text-end");
            WriteHead(writer, "时刻", "8rem", "text-center");
            WriteHead(writer, "标签", "14rem", null);
            writer.RenderEndTag();
            writer.RenderEndTag();

            writer.RenderBeginTag(HtmlTag.Tbody);
            HashSet<long> visited = new HashSet<long>();
            foreach (SimpleTableRow root in roots)
            {
                RenderRow(writer, root, children, visited);
            }
            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="title"></param>
        /// <param name="width"></param>
        /// <param name="css"></param>
        private static void WriteHead(HtmlWriter writer, string title, string width, string css)
        {
            if (!String.IsNullOrEmpty(css))
            {
                writer.AddAttribute(HtmlAttribute.Class, css);
            }
            writer.AddStyleAttribute(HtmlStyle.Width, width);
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write(title);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="row"></param>
        /// <param name="children"></param>
        /// <param name="visited"></param>
        private static void RenderRow(HtmlWriter writer, SimpleTableRow row, Dictionary<long, List<SimpleTableRow>> children, HashSet<long> visited)
        {
            long spanId = row.Get<long>(CommonPersistence.FIELD_SPAN_ID);
            if (!visited.Add(spanId))
            {
                return;
            }

            int level = row.Get<int>(PerformancePersistence.FIELD_LEVEL);
            writer.RenderBeginTag(HtmlTag.Tr);

            // 备注（按层级缩进）
            writer.RenderBeginTag(HtmlTag.Td);
            writer.AddStyleAttribute("padding-left", (level * 1.2m + 0.5m) + "rem");
            writer.RenderBeginTag(HtmlTag.Span);
            HttpUtil.HtmlEncode(row.Get<string>(PerformancePersistence.FIELD_COMMENT), writer);
            writer.RenderEndTag();
            writer.RenderEndTag();

            // 耗时
            writer.AddAttribute(HtmlAttribute.Class, "text-end text-nowrap");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write(Formatter.TimeSpan(new TimeSpan(row.Get<long>(PerformancePersistence.FIELD_TIME_SPAN)), TimeUnit.Microsecond, 0));
            writer.RenderEndTag();

            // 时刻
            writer.AddAttribute(HtmlAttribute.Class, "text-center text-nowrap");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write(new DateTime(row.Get<long>(CommonPersistence.FIELD_DATE)).ToString("HH:mm:ss.fff"));
            writer.RenderEndTag();

            // 标签
            writer.AddAttribute(HtmlAttribute.Class, "text-nowrap text-truncate");
            writer.RenderBeginTag(HtmlTag.Td);
            HttpUtil.HtmlEncode(row.Get<string>(PerformancePersistence.FIELD_TAGS), writer);
            writer.RenderEndTag();

            writer.RenderEndTag();

            List<SimpleTableRow> childRows;
            if (children.TryGetValue(spanId, out childRows))
            {
                foreach (SimpleTableRow child in childRows)
                {
                    RenderRow(writer, child, children, visited);
                }
            }
        }
    }
}
