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
using Ea.Data;
using Ea.Data.Computing;
using Ea.Data.Computing.Dependent;
using Ea.Data.Computing.NumericOffset;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Data.Computing.Dependent;
using Ea.Web.Data.Computing.NumericOffset;
using Ea.Web.Data.Field;
using Ea.Web.Expressive;
using Ea.Web.Expressive.Normal;
using Ea.Web.Expressive.Patterned;
using Ea.Web.Mold;
using Ea.Web.Properties;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [PageType(PageType.Mdi, FormType.Normal, PageStyle = Ea.Web.Responsive.PageStyle.FluidHeight100R)]
    [GuidAttribute("01d77403-5369-4f17-b008-ed5431f53ec0")] //0374d7016953174fb008ed5431f53ec0
    internal sealed class EdataList : AbstractEdataPage
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            QueryConditions queryConditions = new QueryConditions(Bentity.EntityName);
            current.Set(queryConditions);

            current.Set(new PagingInfo(ApplicationCustom.Get(RunningContext).PagingSize, true).ToWritable());
            ProdromalCollect(current);

            ICriteria criteria = RunningContext.Actuator<IDao>().CreateCriteria(Bentity.EntityName);
            criteria.Add(queryConditions.BuildCondition(), true);
            if (Bentity.Entity.Tree != null)
            {
                criteria.AddOrder(Order.Asc(Bentity.Entity.Tree.TreecodeFieldName));
            }

            PagingInfo pagingInfo = current.Get<WritablePagingInfo>().Value;
            List<Edata> dataList = Inquiry.List(criteria, ref pagingInfo);
            current.SetMulti(dataList);
            current.Set(pagingInfo.ToWritable());

            ExpressionResource expressionResource = ExpressionResource.Create(RunningContext);
            expressionResource.Providers.Add(new SystemParameterExpressionResourceProvider().Initialize(RunningContext));
            Bentity bentity = GetBentity(queryConditions.EntityName);
            VariableExpressionResourceProvider verp = new VariableExpressionResourceProvider(Comb.Empty, string.Empty, bentity, string.Empty);
            expressionResource.Providers.Add(verp);
            current.Set(expressionResource);

            if (dataList.Count > 0)
            {
                current.Set(AbstractEdataBatchPage.PARM_FIRST, dataList[0]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            object[] specs = Bentity.ToSpecs();
            current.AddMulti<Edata>(specs)
                .Add<QueryConditions>(specs)
                .Add<WritablePagingInfo>()
                .Add<ExpressionResource>()
                // 批量处理和批量修改页面需要用到数据
                .Add<Edata>(AbstractEdataBatchPage.PARM_FIRST);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Resources.Type_Ea_Web_Data_Maintain_EdataList, Bentity.DisplayName.Get(RunningContext));
            PageSubtitle = Bentity.EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="control"></param>
        private void DataBindBatchPagePostHyperlink(DataContext dataContext, Control control)
        {
            if (!dataContext.Contains<Edata>(AbstractEdataBatchPage.PARM_FIRST))
            {
                control.Visible = false;
                return;
            }

            QueryConditions queryConditions = dataContext.Get<QueryConditions>();
            ExpressionResource expressionResource = dataContext.Get<ExpressionResource>();
            Edata first = dataContext.Get<Edata>(AbstractEdataBatchPage.PARM_FIRST);
            if (!first.Entity.HasIdField)
            {
                control.Visible = false;
                return;
            }

            control.As<PostHyperlink>()
                .AddForm(AbstractEdataBatchPage.PARAM_QUERY, XmlUtil.Serialize(Kernel, queryConditions))
                .AddForm(AbstractEdataBatchPage.PARM_EXPRESSION_RESOURCE, expressionResource)
                .AddForm(AbstractEdataBatchPage.PARM_COUNT, dataContext.Get<WritablePagingInfo>().ItemCount)
                .AddForm(AbstractEdataBatchPage.PARM_FIRST, first.DataKey);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

            // 可能存在的全局修正
            foreach (IDataGlobalCorrector globalCorrector in DataGlobalCorrectorManager.GetInstance(Kernel).MatchAll(RunningContext, Bentity.EntityName))
            {
                CreateGlobalCorrectorButtons(head.Right, globalCorrector);
            }

            // 偏移计算
            if (Service<IBentityComputingService>().TryGetTarget<NumericOffsetTarget>(Bentity.EntityName, out _))
            {
                HtmlA.Create<NumericOffsetTargetPage>(RunningContext, GetString<NumericOffsetTarget>())
                    .AddParameter(NumericOffsetTargetPage.PARAM_ENTITY_NAME, Bentity.EntityName)
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                    .AppendTo(head.Right);
            }

            // 依存计算
            if (Service<IBentityComputingService>().TryGetTarget<DependentTarget>(Bentity.EntityName, out _))
            {
                HtmlA.Create<DependentTargetPage>(RunningContext, GetString<DependentTarget>())
                    .AddParameter(DependentTargetPage.PARAM_ENTITY_NAME, Bentity.EntityName)
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                    .AppendTo(head.Right);
            }

            // 修正数据
            if (Bentity.Entity.Tree != null)
            {
                new TreeDataCorrectButton(Bentity.EntityName)
                    .AppendTo<TreeDataCorrectButton>(head.Right)
                    .SetFollowupAction(ButtonFollowupAction.None)
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary);
            }

            // 查看表信息
            HtmlA.Create<TableInfoView>(RunningContext, GetString<TableInfo>())
                .AddParameter(PARAM_ENTITY, Bentity.EntityName)
                //.SetUsualTarget(AnchorTarget.Modal)
                //.SetModal(ModalSize.Middle, ModalReturnAction.None)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineInfo)
                .AppendTo(head.Right);

            // 新增数据
            HtmlA.Create<EdataAdd>(RunningContext, GetString(UsualText.Add))
                .AddParameter(PARAM_ENTITY, Bentity.EntityName)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .SetVisible(Bentity.Entity.Type == EntityType.Table)
                .AppendTo(head.Right);

            // 批量处理
            Create<PostHyperlink>()
                .SetResponder<EdataBatchProcess>()
                .AddParameter(PARAM_ENTITY, Bentity.EntityName)
                .SetContent("批量处理")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSuccess)
                .AddDataBinding(DataBindBatchPagePostHyperlink)
                .AppendTo(head.Right);

            // 批量修改
            Create<PostHyperlink>()
                .SetResponder<EdataBatchModify>()
                .AddParameter(PARAM_ENTITY, Bentity.EntityName)
                .SetContent("批量修改")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlinePrimary)
                .AddDataBinding(DataBindBatchPagePostHyperlink)
                .SetVisible(Bentity.Entity.Type == EntityType.Table)
                .AppendTo(head.Right);

            // 批量删除
            Create<PostHyperlink>()
                .SetResponder<EdataBatchDelete>()
                .AddParameter(PARAM_ENTITY, Bentity.EntityName)
                .SetContent("批量删除")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineDanger)
                .AddDataBinding(DataBindBatchPagePostHyperlink)
                .SetVisible(Bentity.Entity.Type == EntityType.Table)
                .AppendTo(head.Right);

            // 查询区
            HtmlDiv querySection = new HtmlDiv();
            querySection.AddCss(MdiPartCssName.Query).AppendTo(Controls);

            // 条件查询
            HtmlDiv queryArea = new HtmlDiv();
            queryArea.AddCss(QueryCssName.Query, QueryCssName.QueryCeiling).AppendTo(querySection.Controls);

            HtmlDiv formInline = new HtmlDiv().AddCss(LayoutCssName.Row).AppendTo<HtmlDiv>(queryArea.Controls);

            HtmlDiv col1 = new HtmlDiv();
            formInline.Append(col1.AddCss(LayoutCssName.ColAuto));
            col1.Controls.Add(new PatternedQueryPanel()
                .AddDataBinding((dataContext, control) => control.As<PatternedQueryPanel>().EditExpressionResource = dataContext.Get<ExpressionResource>()));

            HtmlDiv col2 = new HtmlDiv();
            formInline.Append(col2.AddCss(LayoutCssName.ColAuto));
            // 提交
            new HtmlClientPostButton()
                .SetContent(GetString(UsualText.Query))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .AppendTo(col2.Controls);
            // 重置
            new HtmlClientResetButton()
                .SetContent(GetString(UsualText.Reset))
                .AddCss(BtnCssName.Btn, BtnCssName.BtnOutlineSecondary, SpacingCssName.MS2)
                .AppendTo(col2.Controls);

            // 查询条件显示
            new QueryConditionsView()
                .AddCss(QueryCssName.QueryConditions, SpacingCssName.MT1)
                .AddDataBinding((dataContext, control) => control.As<QueryConditionsView>().EditExpressionResource = dataContext.Get<ExpressionResource>())
                .AppendTo(queryArea.Controls);

            HtmlDiv body = new HtmlDiv()
                .AddCss(TableCssName.TableResponsive, SpacingCssName.MB1, FlexCssName.FlexGrow1)
                .SetIsShowClientId(true)
                .AppendTo<HtmlDiv>(Controls);

            Table grid = Table.CreateFirst();
            grid.Responsive = false;
            body.Controls.Add(grid);
            grid.FrozenRightColCount = 1;

            if (Bentity.Fields.Id != null)
            {
                CreateColumn(grid, Bentity.Fields.Id);
            }
            if (Bentity.Fields.IntId != null)
            {
                CreateColumn(grid, Bentity.Fields.IntId);
            }
            foreach(Bfield bfield in Bentity.Fields)
            {
                if (bfield is IdBfield || bfield is IntIdBfield
                    || bfield is AbstractLongTextBfield || bfield is not AbstractNativeBfield)
                {
                    continue;
                }
                CreateColumn(grid, bfield);
            }

            // 详情查看
            if (Bentity.Entity.HasIdField)
            {
                grid.ColumnHtmlA<Edata>(GetString(UsualText.Detail),  (a, data) =>
                    {
                        a.SetResponder<EdataDetail>()
                            .AddParameter(PARAM_ENTITY, data.EntityName)
                            .AddParameter(EdataDetail.PARAM_ID, data.Id);
                    }).AddAllCss(TextCssName.TextCenter);
            }
            else if (Bentity.Entity.Type == EntityType.Table)
            {
                // 无标识且类型为表时提供直接删除按钮
                grid.ColumnWith<DeleteButton>(GetString(UsualText.Delete), button =>
                    {
                        button.SetFollowupAction(ButtonFollowupAction.None)
                            .SetConfirmMessage(GetString(UsualText.DeleteConfirm))
                            .SetContent(new EnumText(UsualText.Delete))
                            .AddCss(BtnCssName.Btn, BtnCssName.BtnDanger, BtnCssName.BtnInline);
                    })
                    .AddAllCss(TextCssName.TextCenter)
                    .AddHeadStyle(HtmlStyle.Width, 8);
            }

            Pagination.CreateTableBottom(10).AppendTo(Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="bfield"></param>
        private void CreateColumn(Table grid, Bfield bfield)
        {
            grid.ColumnWith<BfieldText>(bfield.DisplayName.Get(RunningContext) ?? bfield.Name,
                                                 delegate(BfieldText bfieldText)
                                                     {
                                                         bfieldText.EntityName = bfield.Parent.EntityName;
                                                         bfieldText.BfieldName = bfield.Name;
                                                     });
        }

        /// <summary>
        /// 创建数据全局修正按钮集合
        /// </summary>
        /// <param name="container"></param>
        /// <param name="globalCorrector"></param>
        private void CreateGlobalCorrectorButtons(ControlCollection container, IDataGlobalCorrector globalCorrector)
        {
            DataGlobalCorrectorButton button = new DataGlobalCorrectorButton(Bentity.EntityName, globalCorrector);
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnSecondary, BtnCssName.BtnSmall);
            container.Add(button);
        }

        #region 内嵌类 - 删除无标识数据按钮

        /// <summary>
        /// 删除按钮
        /// </summary>
        private sealed class DeleteButton : HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                base.OnPostBackEventRaised(eventArgument);

                Edata data = DataContext.Get<Edata>();
                data.SetStatus(DataStatus.Deleting);
                Transact($"删除无标识数据：{data.EntityName}。", trc => trc.Actuator<IDao>().Save(data));
                DirtyDataContext<Edata>();
            }
        }

        #endregion
    }
}