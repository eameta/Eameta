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
using Ea.Authentication;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Json;
using Ea.Net;
using Ea.Web.Data.Island;
using Ea.Web.Mold.Entitic;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// 动态表格基类
    /// </summary>
    [Children(typeof(DynamicTableColumn), true)]
    public abstract class DynamicTable: AbstractHtmlElementControl
    {
        /// <summary>
        /// 动态表格
        /// </summary>
        protected DynamicTable()
            : base(HtmlTag.Table)
        {
        }

        /// <summary>
        /// 编辑目标表
        /// </summary>
        protected abstract Bentity EditingBentity { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract IEnumerable<Edata> GetDataList();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract BentityRuntimeAccess GetBentityRuntimeAccess();

        /// <summary>
        /// 操作列启用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool OperationColumnEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 行号列启用
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool RowNumberColumnEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 操作列前置
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool OperationColumnStart
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 冻结启用（横向列锁定）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool FrozenEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 冻结的左侧数据列数（不含行号列与操作列，二者自动计入）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int FrozenLeftColCount
        {
            get;
            set;
        }

        /// <summary>
        /// 冻结的右侧数据列数（不含操作列，操作列在末尾时自动计入）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int FrozenRightColCount
        {
            get;
            set;
        }

        /// <summary>
        /// 表格最大高度（当前页面高度的百分比，0 表示不限制）
        /// </summary>
        [XmlIgnoreValue(60)]
        public int MaxHeightPercent
        {
            get;
            set;
        } = 60;

        /// <summary>
        /// 左侧冻结列偏移（行号列、前置操作列）
        /// </summary>
        private int FrozenLeftColOffset
        {
            get
            {
                return (RowNumberColumnEnable ? 1 : 0)
                    + ((OperationColumnEnable && OperationColumnStart) ? 1 : 0);
            }
        }

        /// <summary>
        /// 右侧冻结列偏移（后置操作列）
        /// </summary>
        private int FrozenRightColOffset
        {
            get
            {
                return (OperationColumnEnable && !OperationColumnStart) ? 1 : 0;
            }
        }

        /// <summary>
        /// 删除先决条件
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(LogicalExpression), Data1 = typeof(EditingExpressionResourceCreator))]
        public Expression DeletingPrecondition
        {
            get;
            set;
        }

        /// <summary>
        /// 编辑目标表资源项
        /// </summary>
        public DataItemResource Editing
        {
            get;
            private set;
        }

        /// <summary>
        /// 编辑目标表达式资源
        /// </summary>
        public ExpressionResource EditingExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            if (Editing == null)
            {
                Initialize(RunningContext);
            }

            // 冻结列（横向列锁定）：行号列、操作列自动计入，数据列由属性额外指定
            if (FrozenEnable)
            {
                AddAttribute("ea-frozen", Plain.Serialize(FrozenEnable));
                AddAttribute("ea-frozen-left", Plain.Serialize(FrozenLeftColCount + FrozenLeftColOffset));
                AddAttribute("ea-frozen-right", Plain.Serialize(FrozenRightColCount + FrozenRightColOffset));
            }

            JsonObject dynamicGridOptions = new JsonObject();
            BuildDynamicTableOptions(dynamicGridOptions);

            BentityRuntimeAccess bentityRuntimeAccess = GetBentityRuntimeAccess();
            JsonArray columnsJson = new JsonArray();
            foreach(DynamicTableColumn column in Controls)
            {
                column.PreRenderRecursiveInternal();
                columnsJson.Add(new JsonValue(column.BuildColumnJavascript(bentityRuntimeAccess), true));
            }

            JsonArray dataJsonList = new JsonArray();
            JsonObject tokenJsons = new JsonObject();
            foreach(Edata data in GetDataList())
            {
                JsonArray dataJson = data.ToJson(Kernel);

                ExpressionContext expressionContext = new ExpressionContext(CreateExpressionContext(), EditingExpressionResource);
                expressionContext.VariableSources.Set(string.Empty, data);
                JsonObject dataFieldsJson = dataJson[dataJson.Count - 1].AsObject();
                // 计算初始值
                Expression deletingPrecondition = Expression.And(DeletingPrecondition, EditingBentity.DeletingPrecondition);
                if (!Expression.IsNullOrEmpty(deletingPrecondition))
                {
                    bool deletingValue = deletingPrecondition.Evaluate<bool>(RunningContext, expressionContext);
                    dataFieldsJson.AddValue(deletingPrecondition.ToString(), deletingValue);
                }
                // 动态编辑性
                foreach (Bfield bfield in EditingBentity.Fields)
                {
                    if (bfield.HasEditingDynamicCondition())
                    {
                        dataFieldsJson.AddValue("#" + bfield.Name, bfield.GetEditingDynamicCondition().Evaluate<bool>(RunningContext, expressionContext));
                    }
                }

                dataJsonList.Add(dataJson);

                foreach (DataToken dataToken in new DataIslandInquiry(RunningContext).GetTokens(RunningContext, data))
                {
                    tokenJsons.Set(dataToken.DataKey.ToString(), JsonValue.Create(dataToken.Token));
                }
                foreach (DataIntToken dataIntToken in new DataIslandInquiry(RunningContext).GetIntTokens(RunningContext, data))
                {
                    tokenJsons.Set(dataIntToken.DataIntKey.ToString(), JsonValue.Create(dataIntToken.Token));
                }
            }

            JavascriptBuilder js = new JavascriptBuilder()
                .Append("window.").Append(ClientId).Append("=")
                .Append("new Ea.Data.DynamicTable(")
                .Append("Ea.Island")
                .CommaInt32(EditingBentity.Entity.Sn)
                .CommaString(ClientId)
                .CommaString(JoinUniqueId(UniqueId, "a"))
                .Comma(columnsJson)
                .Comma(dynamicGridOptions)
                .Comma(dataJsonList)
                .Comma(tokenJsons)
                .Comma(GetCreateInitials())
                .Append(").render();");
            Script.RegisterAfterJs(js);

            // 表体呈现完成后启用冻结，动态表格的行是运行时增删的，
            // 冻结逻辑需支持行变化后重建冻结列集合（见 Ea.UI.tableFrozen.js）
            if (FrozenEnable)
            {
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".tableFrozen();"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dynamicGridOptions"></param>
        protected virtual void BuildDynamicTableOptions(JsonObject dynamicGridOptions)
        {
            dynamicGridOptions.AddValue("rowNumberColumn", RowNumberColumnEnable);

            if (OperationColumnEnable)
            {
                dynamicGridOptions.Add("operationColumn", new JsonObject().AddValue("first", OperationColumnStart));
            }

            // 删除先决条件，不符合则不显示删除按钮
            Expression deletingPreconditon = Expression.And(DeletingPrecondition, EditingBentity.DeletingPrecondition);
            if (!Expression.IsNullOrEmpty(deletingPreconditon))
            {
                EntityConfigurator entityConfigurator = Service<IEntityService>().Configurator;
                ExpressionResource expressionResource = EditingBentity.ExpressionResource;
                JoinFieldBits dependentFields = EntityVariable.GetFieldBits(entityConfigurator, expressionResource, string.Empty, deletingPreconditon);
                dynamicGridOptions.Add("deleting", new JsonObject()
                    .AddValue("condition", deletingPreconditon.ToString())
                    .Add("dependentFields", new JsonArray().AddRange(dependentFields.EnsureRoot().Bits.GetFieldNames())));
            }
        } 

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual JsonObject GetCreateInitials()
        {
            return new JsonObject();
        }

        #region 呈现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            bool responsive = RenderResponsiveBegin(writer);
            try
            {
                base.Render(writer);
                writer.RenderInputHidden(JoinUniqueId(UniqueId, "a"), null);
            }
            finally
            {
                if (responsive) writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            bool responsive = RenderResponsiveBegin(writer);
            try
            {
                base.RenderOnDesigning(writer);
            }
            finally
            {
                if (responsive) writer.RenderEndTag();
            }
        }

        /// <summary>
        /// 呈现滚动容器：横向滚动（归由 table-responsive）与最大高度限制（当前页面高度的百分比）
        /// </summary>
        /// <param name="writer"></param>
        /// <returns>是否已开始容器标签（调用方负责结束标签）</returns>
        private bool RenderResponsiveBegin(HtmlWriter writer)
        {
            if (MaxHeightPercent <= 0)
            {
                return false;
            }

            writer.AddAttribute(HtmlAttribute.Id, JoinClientId(ClientId, "c"));
            writer.AddAttribute(HtmlAttribute.Class, "table-responsive");
            writer.AddStyleAttribute(HtmlStyle.MaxHeight, $"{MaxHeightPercent}vh");
            writer.AddStyleAttribute(HtmlStyle.Overflow, HtmlStyleValue.AUTO);
            writer.RenderBeginTag(HtmlTag.Div);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            if (IsDesigningControl)
            {
                RenderChildrenOnDesigning(writer);
                return;
            }

            RenderHead(writer);
            RenderBody(writer);
            // 暂时去掉
            //RenderFoot(writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderHead(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Thead);
            writer.RenderBeginTag(HtmlTag.Tr);

            if (RowNumberColumnEnable)
            {
                RenderRowNumberHead(writer);
            }

            if (OperationColumnEnable && OperationColumnStart)
            {
                RenderOperationHead(writer);
            }

            foreach (DynamicTableColumn column in Controls)
            {
                column.RenderHead(writer);
            }

            if (OperationColumnEnable && !OperationColumnStart)
            {
                RenderOperationHead(writer);
            }

            // </tr>
            writer.RenderEndTag();
            // </thead>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现行号列表头格
        /// </summary>
        /// <param name="writer"></param>
        private void RenderRowNumberHead(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "row-number-column");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write("№");
            writer.RenderEndTag();
        }

        /// <summary>
        /// 呈现行号列格（设计时占位等）
        /// </summary>
        /// <param name="writer"></param>
        /// <param name="content"></param>
        private void RenderRowNumberCell(HtmlWriter writer, string content)
        {
            writer.AddAttribute(HtmlAttribute.Class, "row-number-column");
            writer.RenderBeginTag(HtmlTag.Td);
            writer.Write(content);
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderOperationHead(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "operation-column");
            writer.RenderBeginTag(HtmlTag.Td);

            // 新增按钮
            writer.AddAttribute(HtmlAttribute.Class, "add");
            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            if (!IsDesigningControl)
            {
                writer.AddAttribute(HtmlAttribute.Onclick, String.Concat(ClientId, ".create()"));
            }
            writer.RenderBeginTag(HtmlTag.Button);
            // 图标
            writer.Write(@"<svg viewBox=""0 0 12 16"" version=""1.1"" width=""0.75rem"" height=""1rem"" style=""fill:currentColor;"" aria-hidden=""true""><path fill-rule=""evenodd"" d=""M12 9H7v5H5V9H0V7h5V2h2v5h5v2z""></path></svg>");
            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderBody(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Tbody);
            // <tbody>
            writer.RenderEndTag();

            foreach (DynamicTableColumn column in Controls)
            {
                column.RenderBody(writer);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderFoot(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Tfoot);
            writer.RenderBeginTag(HtmlTag.Tr);

            if (OperationColumnEnable)
            {
                writer.AddAttribute(HtmlAttribute.Class, "operation-column");
                writer.RenderBeginTag(HtmlTag.Td);

                // 收集图标
                writer.AddAttribute(HtmlAttribute.Class, "collect");
                writer.AddAttribute(HtmlAttribute.Onclick, String.Concat(ClientId, ".collect()"));
                writer.RenderBeginTag(HtmlTag.Button);
                // 图标
                writer.Write(@"<svg viewBox=""0 0 12 16"" version=""1.1"" width=""0.75rem"" height=""1rem"" style=""fill:currentColor;"" aria-hidden=""true""><path fill-rule=""evenodd"" d=""M12 9H7v5H5V9H0V7h5V2h2v5h5v2z""></path></svg>");
                writer.RenderEndTag();

                writer.RenderEndTag();
            }

            foreach (DynamicTableColumn column in Controls)
            {
                column.RenderFoot(writer);
            }

            // </tr>
            writer.RenderEndTag();
            // <tfoot>
            writer.RenderEndTag();
        }

        #endregion

        #region 设计时呈现

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildrenOnDesigning(HtmlWriter writer)
        {
            if (Controls.Count == 0)
            {
                // 没有任何列时显示一段文字
                writer.RenderBeginTag(HtmlTag.Tbody);
                writer.RenderBeginTag(HtmlTag.Tr);

                writer.RenderBeginTag(HtmlTag.Td);
                HttpUtil.HtmlEncode("Please add column.", writer);
                // <td>
                writer.RenderEndTag();

                // </tr>
                writer.RenderEndTag();
                // </tbody>
                writer.RenderEndTag();
            }
            else
            {
                RenderHeadOnDesigning(writer);
                RenderBodyOnDesigning(writer);
                RenderFootOnDesigning(writer);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderHeadOnDesigning(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Thead);
            writer.RenderBeginTag(HtmlTag.Tr);

            if (RowNumberColumnEnable)
            {
                RenderRowNumberHead(writer);
            }

            if (OperationColumnEnable && OperationColumnStart)
            {
                RenderOperationHead(writer);
            }

            foreach(DynamicTableColumn column in Controls)
            {
                column.RenderHeadOnDesigning(writer);
            }

            if (OperationColumnEnable && !OperationColumnStart)
            {
                RenderOperationHead(writer);
            }

            // </tr>
            writer.RenderEndTag();
            // </thead>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderOperationBodyOnDesigning(HtmlWriter writer)
        {
            writer.AddAttribute(HtmlAttribute.Class, "operation-column");
            writer.RenderBeginTag(HtmlTag.Td);

            // 删除按钮
            writer.AddAttribute(HtmlAttribute.Class, "delete");
            writer.AddAttribute(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);
            writer.RenderBeginTag(HtmlTag.Button);
            // 图标
            writer.Write(@"<svg viewBox=""0 0 12 16"" version=""1.1"" width=""12"" height=""16"" style=""fill:currentColor;"" aria-hidden=""true""><path fill-rule=""evenodd"" d=""M7.48 8l3.75 3.75-1.48 1.48L6 9.48l-3.75 3.75-1.48-1.48L4.52 8 .77 4.25l1.48-1.48L6 6.52l3.75-3.75 1.48 1.48L7.48 8z""></path></svg>");
            writer.RenderEndTag();

            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderBodyOnDesigning(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Tbody);
            writer.RenderBeginTag(HtmlTag.Tr);

            if (RowNumberColumnEnable)
            {
                RenderRowNumberCell(writer, "1");
            }

            if (OperationColumnEnable && OperationColumnStart)
            {
                RenderOperationBodyOnDesigning(writer);
            }

            foreach (DynamicTableColumn column in Controls)
            {
                column.RenderBodyOnDesigning(writer);
            }

            if (OperationColumnEnable && !OperationColumnStart)
            {
                RenderOperationBodyOnDesigning(writer);
            }

            // </tr>
            writer.RenderEndTag();
            // <tbody>
            writer.RenderEndTag();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        private void RenderFootOnDesigning(HtmlWriter writer)
        {
            writer.RenderBeginTag(HtmlTag.Tfoot);
            writer.RenderBeginTag(HtmlTag.Tr);

            if (RowNumberColumnEnable)
            {
                RenderRowNumberCell(writer, "&nbsp;");
            }

            if (OperationColumnEnable && OperationColumnStart)
            {
                writer.RenderBeginTag(HtmlTag.Td);
                writer.Write("&nbsp;");
                writer.RenderEndTag();
            }

            foreach (DynamicTableColumn column in Controls)
            {
                column.RenderFootOnDesigning(writer);
            }

            if (OperationColumnEnable && !OperationColumnStart)
            {
                writer.RenderBeginTag(HtmlTag.Td);
                writer.Write("&nbsp;");
                writer.RenderEndTag();
            }

            // </tr>
            writer.RenderEndTag();
            // <tfoot>
            writer.RenderEndTag();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected List<Edata> GetPostBackDataList()
        {
            List<Edata> dataList = new List<Edata>();

            string jsonString = Form.GetString(JoinUniqueId(UniqueId, "a"));
            if (string.IsNullOrEmpty(jsonString))
            {
                return dataList;
            }

            JsonArray entityJsons = JsonNode.Parse(jsonString).AsArray();
            Entity entity = EditingBentity.Entity;
            foreach(JsonArray entityJson in entityJsons)
            {
                DataStatus dataStatus = (DataStatus)Enum.ToObject(typeof(DataStatus), entityJson[0].AsValue().Value);
                JsonObject itemsJson = entityJson[1].AsObject();
                DataKey dataKey = new DataKey(entity.Sn, Plain.DeserializeComb(itemsJson.GetValue<string>(entity.IdFieldName)));

                // TODO: 考虑在客户端对比，减少数据查询
                Edata data;
                if (!Inquiry.TryGet(RunningContext, dataKey, out data))
                {
                    data = new Edata(entity);
                }

                data.Status = dataStatus;
                data.LoadJson(Kernel, itemsJson, true);
                dataList.Add(data);
            }

            return dataList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            Editing = DataItemResource.Create<Edata>(false, DesignId, nameof(Editing), string.Empty)
                .AddSpecs(EditingBentity.ToSpecs())
                .AddDisplayName((rc) => rc.Kernel.Resource.GetPropertyString(typeof(DynamicTable), nameof(Editing)));
            EditingExpressionResource = new ExpressionResource(ExpressionResource);
            EditingExpressionResource.Providers.Add(new VariableExpressionResourceProvider(Editing, "编辑目标"));
            EditingExpressionResource.Queriables.Set(Editing.GlobalName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            AddCss(TableCssName.Table, TableCssName.DynamicTable);
        }

        #region 目标筛选条件表达式上下文资源创建器

        /// <summary>
        /// 
        /// </summary>
        private sealed class EditingExpressionResourceCreator : AbstractControlExpressionResourceCreator<DynamicTable>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <returns></returns>
            protected override ExpressionResource Create(IRunningContext runningContext, DynamicTable control)
            {
                if (control.EditingExpressionResource == null)
                {
                    control.Initialize(runningContext);
                }
                return control.EditingExpressionResource;
            }
        }

        #endregion
    }
}
