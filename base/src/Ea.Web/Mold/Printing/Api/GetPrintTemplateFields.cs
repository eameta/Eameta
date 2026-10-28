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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Data.Printing;
using Ea.Json;

namespace Ea.Web.Mold.Printing.Api
{
    /// <summary>
    /// 取打印模板的字段元数据（可拖拽字段），供前端的模板设计器做字段面板。
    /// <para>
    /// 字段取「打印操作可读字段」（<c>PrintOperation.Readables</c>），因此设计期就限定了不会拖出越权字段。
    /// 主从打印的从表（子表）另给一份明细描述：每个子表对应前端的一个「表格」元素。
    /// </para>
    /// <para>
    /// 三类名字的口径（设计页与打印页共用本接口的返回，必须一致）：
    /// <list type="bullet">
    /// <item><description><c>join</c>：可读字段里该子表 join 的属性值（如 <c>-#details</c>），只作<strong>显示名</strong>用；</description></item>
    /// <item><description><c>entityName</c>：从表名，作为明细元素的<strong>数据源字段</strong>——打印数据里的明细数组就是以从表名为键（见 <see cref="PrintDataBuilder"/>），也是元素的元素类型标识；</description></item>
    /// <item><description><c>columns[].field</c>：从表字段名（<see cref="Bfield.Name"/>）。</description></item>
    /// </list>
    /// </para>
    /// </summary>
    [QueryString(PARAM_TEMPLATE, typeof(Comb), true)]
    [GuidAttribute("22cb4abb-c886-4783-b4cc-db2ee6ece493")] //22cb4abbc8864783b4ccdb2ee6ece493
    internal sealed class GetPrintTemplateFields : AbstractPrintApiHandler
    {
        /// <summary>
        /// join 字段的分隔符：join 片段 + 字段名（如 <c>-Parent(Cus).Tel</c>）。
        /// 打印数据（<see cref="PrintDataBuilder"/>）用同一分隔符组键，两边必须一致。
        /// </summary>
        private const string JoinSeparator = ".";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            PrintTemplate template = GetTemplate();
            PrintOperation operation = EnsurePrintAccess(template);

            JsonObject root = new JsonObject();
            root.Add("fields", BuildFields(operation));
            root.Add("details", BuildDetails(operation));
            return root.ToJsonString();
        }

        /// <summary>
        /// 可拖拽字段。
        /// <para>
        /// 键 <c>field</c> 与打印数据、模板载荷中的字段名一致：
        /// 主表字段为 <see cref="Bfield.Name"/>；不发散的 join（一对一负向子表等）为
        /// <c>Join.field</c>（如 <c>-Parent(Cus).Tel</c>），避免与主表同名字段混淆。
        /// </para>
        /// <para>
        /// <c>join</c>/<c>joinTitle</c> 供前端把字段按关联<strong>分区显示</strong>；主表字段不带这两项。
        /// </para>
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private JsonArray BuildFields(PrintOperation operation)
        {
            JsonArray fields = new JsonArray();

            Bentity bentity = operation.Bentity;
            if (bentity == null)
            {
                return fields;
            }

            // 字段面板取打印操作的可读字段：打印数据按可读字段裁剪，模板只能引用这些字段
            AppendFields(fields, bentity, operation.Readables.Fields, null, null);

            // 不发散的 join 也按字段输出（如订单客户的电话：客户不在订单里，但能通过 join 取到）；
            // 发散的 join 属于明细表格，走 details。
            foreach (JoinBentity joinEntity in operation.Readables.Joins)
            {
                if (IsRadiantJoin(joinEntity))
                {
                    continue;
                }

                AppendFields(fields, joinEntity.Bentity, joinEntity.Fields, joinEntity.Join,
                    GetJoinTitle(joinEntity));
            }

            return fields;
        }

        /// <summary>
        /// 把某个表（主表或 join 的目标表）在字段范围内、且被可读字段选中的字段追加到字段清单。
        /// </summary>
        /// <param name="fields">输出清单</param>
        /// <param name="target">字段所属表</param>
        /// <param name="range">字段范围（可读字段里该层的包含/排除集合）</param>
        /// <param name="join">关联片段（主表传空；join 传 <see cref="JoinBentity.Join"/>）</param>
        /// <param name="joinTitle">关联显示名（主表传空）</param>
        private void AppendFields(JsonArray fields, Bentity target, BentityBfields range, string join, string joinTitle)
        {
            if (target == null)
            {
                return;
            }

            foreach (Bfield bfield in target.Fields)
            {
                if (range != null && !range.IsInclude(bfield.Name))
                {
                    continue;
                }

                JsonObject field = new JsonObject();
                field.AddValue("field", string.IsNullOrEmpty(join)
                    ? bfield.Name
                    : string.Concat(join, JoinSeparator, bfield.Name));
                field.AddValue("title", bfield.DisplayName.Get(RunningContext) ?? bfield.Name);

                // 图片/文件字段（平台语义：单文件字段实现 IImageBfield）：前端据此把它做成「图片」元素，
                // 拖出来即按图片渲染（值就是文件获取地址，见 FileBfieldFormatter）
                field.AddValue("image", bfield is IImageBfield);

                if (!string.IsNullOrEmpty(join))
                {
                    field.AddValue("join", join);
                    field.AddValue("joinTitle", joinTitle ?? join);
                }

                fields.Add(field);
            }
        }

        /// <summary>
        /// join 的显示名（字段栏的分区标题）：从表显示名，取不到时退回关联片段。
        /// </summary>
        /// <param name="joinEntity"></param>
        /// <returns></returns>
        private string GetJoinTitle(JoinBentity joinEntity)
        {
            Bentity bentity = joinEntity == null ? null : joinEntity.Bentity;
            string displayName = bentity == null ? null : bentity.DisplayName.Get(RunningContext);
            if (!string.IsNullOrEmpty(displayName))
            {
                return displayName;
            }

            return joinEntity == null ? null : joinEntity.Join;
        }

        /// <summary>
        /// 该 join 是否发散（发散 = 一对多，会产生多行，要按明细表格处理）。
        /// <para>
        /// 判定见 <see cref="JoinSequence.IsRadiant"/>：正向序列一律不发散；负向序列里存在
        /// “非一对一”的片段即发散。<see cref="JoinBentity.JoinSequence"/> 是相对父表的序列，
        /// 而本接口只遍历根级 join（其 Join 均为单片段，见 <see cref="JoinBentity"/>），故直接用本层判定。
        /// </para>
        /// </summary>
        /// <param name="joinEntity"></param>
        /// <returns></returns>
        private static bool IsRadiantJoin(JoinBentity joinEntity)
        {
            JoinSequence joinSequence = joinEntity == null ? null : joinEntity.JoinSequence;
            return joinSequence != null && joinSequence.IsRadiant;
        }

        /// <summary>
        /// 主从打印的明细（从表）：只处理<strong>发散</strong>的 join（一对多，一个主记录对应多行）。
        /// 可读字段里勾选了子表字段时，该子表会出现在 <c>PrintOperation.Readables</c> 的 join 上，
        /// 这里把它描述成一个「表格」元素的数据源。
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private JsonArray BuildDetails(PrintOperation operation)
        {
            JsonArray details = new JsonArray();
            if (operation.Bentity == null)
            {
                return details;
            }

            foreach (JoinBentity joinEntity in operation.Readables.Joins)
            {
                Bentity detailBentity = joinEntity.Bentity;
                if (detailBentity == null || !detailBentity.IsChild)
                {
                    // 只有从表才作为明细表格（引用表等一对一关联不是明细）
                    continue;
                }

                if (!IsRadiantJoin(joinEntity))
                {
                    // 不发散的 join 已按字段输出（见 BuildFields），不再作为明细表格
                    continue;
                }

                JsonArray columns = new JsonArray();
                AppendDetailColumns(columns, joinEntity, detailBentity, null);

                JsonObject detail = new JsonObject();
                // 显示名：可读字段里该子表 join 的属性值（如 -#details）
                detail.AddValue("join", joinEntity.Join ?? string.Empty);
                // 数据源字段：明细表格元素取数据用的键，即 join 片段（与 PrintDataBuilder 一致）
                detail.AddValue("field", joinEntity.Join ?? string.Empty);
                // 从表名：元素类型标识（tid 后缀）与显示兜底
                detail.AddValue("entityName", detailBentity.EntityName);
                // 元素标题（面板/属性里的可读名字）：从表显示名
                detail.AddValue("title", detailBentity.DisplayName.Get(RunningContext) ?? detailBentity.EntityName);
                detail.Add("columns", columns);
                details.Add(detail);
            }

            return details;
        }

        /// <summary>
        /// 明细表格的列：本层字段 + 其发散下级的字段（子表的子表，如明细里的序列号）。
        /// 下级字段的 <c>field</c> 取 <c>Join.field</c>（如 <c>-Parent(Serial).SeqNo</c>），与打印数据一致。
        /// </summary>
        /// <param name="columns">输出列清单</param>
        /// <param name="joinEntity">当前层 join</param>
        /// <param name="bentity">当前层表</param>
        /// <param name="childJoin">下级 join（本层为 null）</param>
        private void AppendDetailColumns(JsonArray columns, JoinBentity joinEntity, Bentity bentity, JoinBentity childJoin)
        {
            if (bentity == null)
            {
                return;
            }

            foreach (Bfield bfield in bentity.Fields)
            {
                // 列范围取该层 join 选中的字段（默认为该层的全部字段）
                if (joinEntity.Fields != null && !joinEntity.Fields.IsInclude(bfield.Name))
                {
                    continue;
                }

                JsonObject column = new JsonObject();
                column.AddValue("field", childJoin == null
                    ? bfield.Name
                    : string.Concat(childJoin.Join, JoinSeparator, bfield.Name));
                column.AddValue("title", bfield.DisplayName.Get(RunningContext) ?? bfield.Name);
                columns.Add(column);
            }

            // 子表的下级关联（正向、负向都列）：
            //  · 正向（如明细→商品）：不发散，字段在明细行里平铺，列键 = Join.字段（如 +Material.Std）
            //  · 负向子表（如明细→序列号）：发散，字段按“展开成多行”平铺，列键同样是 Join.字段
            // 必须与 PrintDataBuilder 写进明细行的键一致，否则列清单里选不到这些列。
            foreach (JoinBentity grandChild in joinEntity.Joins)
            {
                AppendDetailColumns(columns, grandChild, grandChild.Bentity, grandChild);
            }
        }
    }
}
