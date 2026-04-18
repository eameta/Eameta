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

using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Web;
using Ea.Web.Data.Field;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web
{
    /// <summary>
    /// 多选流程参与人页面基类
    /// </summary>
    [PageType(PageType.Mdi, FormType.Auto, PageStyle = PageStyle.Height100R | PageStyle.Fluid, EnableDataIsland = NullableBoolean.True)]
    [QueryString(WebParms.ACTIVITY_INSTANCE, typeof(Comb), true)]
    [QueryString(WebParms.WORKFLOW_INSTANCE, typeof(Comb), true)]
    public abstract class AbstractMultipleSelectParticipants: AbstractPageControl
    {
        const string JS = @"(function(select, label, content){
function toggle(){
  if (select.val() === '0'){
    label.hide();
    content.hide();
  }else{
    label.show();
    content.show();
  }
}
select.on('change', toggle);
toggle();
})";

        private HtmlLabel unselectedLabel;
        private HtmlDiv unselectedQueryPanel;
        private HtmlSelect<DataKey> unselectedSelect;
        private HtmlLabel selectedLabel;
        private HtmlSelect<DataKey> selectedSelect;
        private HtmlInputString selectedInput;

        private HtmlClientButton transferBtn;
        private HtmlClientButton untransferBtn;
        private HtmlClientButton upBtn;
        private HtmlClientButton downBtn;

        EnumBfieldSelect workTypeSelect;
        HtmlLabel orderLabel;
        HtmlDiv orderContent;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            WorkflowInstance workflowInstance = WorkflowPersistence.Get(RunningContext, QueryString.Get<Comb>(WebParms.WORKFLOW_INSTANCE));
            current.Set(workflowInstance);
            ActivityInstance activityInstance = workflowInstance.Activities.Get(QueryString.Get<Comb>(WebParms.ACTIVITY_INSTANCE));
            current.Set(activityInstance);
            // 加签实例表
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(RunningContext);
            if (!Form.TryGet(UniqueId, out Comb dataId))
            {
                dataId = Comb.NewComb();
            }
            Edata data = bentitySpec.Bentity.CreateNew(RunningContext, dataId);
            current.Set(data);
            BentityRuntimeAccess bentityRuntimeAccess = BentityRuntimeAccess.CreateAll(RunningContext, bentitySpec.Bentity);
            current.Set(bentityRuntimeAccess);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(RunningContext);
            current.Add<WorkflowInstance>().Add<ActivityInstance>()
                // 加签实例表
                .Add<Edata>(string.Empty, bentitySpec.Bentity.ToSpecs())
                .Add<BentityRuntimeAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            unselectedLabel.SetContent("候选");
            selectedLabel.SetContent("已选");

            JsonDictionary options = new JsonDictionary()
                .Add("spec", Service<IWorkflowSpecService>().Model.GetJson(RunningContext))
                .Add("getUrl", UrlBuilder.Create<GetParticipants>(Kernel).ToAbsoluteUrl(RunningContext, Request))
                .Add("unselectedQueryPanel", JsonValue.Raw(unselectedQueryPanel.Jquery()))
                .Add("unselectedSelect", JsonValue.Raw(unselectedSelect.Jquery()))
                .Add("selectedSelect", JsonValue.Raw(selectedSelect.Jquery()))
                .Add("selectedInput", JsonValue.Raw(selectedInput.Jquery()))
                .Add("transferBtn", JsonValue.Raw(transferBtn.Jquery()))
                .Add("untransferBtn", JsonValue.Raw(untransferBtn.Jquery()))
                .Add("upBtn", JsonValue.Raw(upBtn.Jquery()))
                .Add("downBtn", JsonValue.Raw(downBtn.Jquery()));

            Script.RegisterAfterJs(new JavascriptBuilder("Ea.Workflowing.MultipleSelectParticipants(").Append(options).Append(");"));

            Script.RegisterAfterJs(new JavascriptBuilder(JS).Append("(")
                .JQuery(workTypeSelect)
                .Comma().JQuery(orderLabel)
                .Comma().JQuery(orderContent)
                .Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            base.RenderChildren(writer);
            if (IsRunningControl)
            {
                writer.RenderInputHidden(UniqueId, Plain.Serialize(DataContext.Get<Edata>().Id));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default);

            HtmlDiv body = CreateBody(Controls);
            body.AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden, SpacingCssName.MB1);

            HtmlDiv row = new HtmlDiv()
                .AddCss(LayoutCssName.Row, SpacingCssName.MXAuto, SizingCssName.H100)
                .AddStyle(HtmlStyle.Width, 60)
                .AppendTo<HtmlDiv>(body.Controls);

            HtmlDiv unselectedCol = new HtmlDiv()
                .AddCss(LayoutCssName.Col5, DisplayCssName.DFlex, FlexCssName.FlexColumn)
                .AppendTo<HtmlDiv>(row.Controls);
            // 标题
            unselectedLabel = new HtmlLabel()
                .AddCss(FormCssName.ColFormLabel)
                .AppendTo<HtmlLabel>(unselectedCol.Controls);
            // 查询面板
            unselectedQueryPanel = new HtmlDiv()
                .SetIsShowClientId(true)
                .AppendTo<HtmlDiv>(unselectedCol.Controls);
            // 内容
            unselectedSelect = new HtmlSelect<DataKey>(){ Multiple = true, EnhancePluginEnable = false }
                .AddCss(FormCssName.FormSelect, SizingCssName.W100, SizingCssName.H100)
                .SetIsShowClientId(true)
                .AppendTo<HtmlSelect<DataKey>>(new HtmlDiv().AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden).AppendTo(unselectedCol.Controls).Controls);

            HtmlDiv transferCol = new HtmlDiv()
                .AddCss(LayoutCssName.Col1, DisplayCssName.DFlex, FlexCssName.FlexColumn, FlexCssName.JustifyContentCenter)
                .AppendTo<HtmlDiv>(row.Controls);

            CreateTransferButtons(new HtmlDiv().AddCss(TextCssName.TextCenter).AppendTo(transferCol.Controls).Controls);

            HtmlDiv selectedCol = new HtmlDiv()
                .AddCss(LayoutCssName.Col5, DisplayCssName.DFlex, FlexCssName.FlexColumn)
                .AppendTo<HtmlDiv>(row.Controls);
            // 标题
            selectedLabel = new HtmlLabel()
                .AddCss(FormCssName.ColFormLabel)
                .AppendTo<HtmlLabel>(selectedCol.Controls);
            // 内容
            selectedSelect = new HtmlSelect<DataKey>() { Multiple = true, EnhancePluginEnable = false }
                .AddCss(FormCssName.FormSelect, SizingCssName.W100, SizingCssName.H100)
                .SetIsShowClientId(true)
                .AppendTo<HtmlSelect<DataKey>>(new HtmlDiv().AddCss(FlexCssName.FlexGrow1, OverflowCssName.OverflowHidden).AppendTo(selectedCol.Controls).Controls);

            HtmlDiv upDownCol = new HtmlDiv()
                .AddCss(LayoutCssName.Col1, DisplayCssName.DFlex, FlexCssName.FlexColumn, FlexCssName.JustifyContentCenter)
                .AppendTo<HtmlDiv>(row.Controls);

            CreateUpDownButtons(new HtmlDiv().AddCss(TextCssName.TextCenter).AppendTo(upDownCol.Controls).Controls);

            ButtonsBar bottom = new ButtonsBar();
            bottom.AddCss(ButtonsBarCssName.Base, ButtonsBarCssName.Bottom, SpacingCssName.MXAuto)
                .AddStyle(HtmlStyle.Width, 60);
            Controls.Add(bottom);

            // 补充信息表单
            HtmlDiv bottomRow = new HtmlDiv().AddCss(LayoutCssName.Row, FlexCssName.AlignItemsCenter, LayoutCssName.G2).AppendTo<HtmlDiv>(bottom.Left);
            WorkflowActivityBentitySpec bentitySpec = BentitySpec.Get<WorkflowActivityBentitySpec>(RunningContext);

            // 加签说明
            bottomRow.Controls.Add(Create<HtmlDiv>(new TextBfieldInput()
            {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.CommentBfieldName
            }).AddCss(LayoutCssName.ColAuto));

            // 加签协作方式
            bottomRow.Controls.Add(Create<HtmlLabel>(new Literal(GetPropertyString<ManualActivity>(nameof(ManualActivity.WorkType)))).AddCss(LayoutCssName.ColAuto));
            bottomRow.Controls.Add(Create<HtmlDiv>(workTypeSelect = new EnumBfieldSelect() {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.PrePostWorkTypeBfieldName,
                EnhancePluginEnable = false
            }.SetIsShowClientId(true).As<EnumBfieldSelect>()).AddCss(LayoutCssName.ColAuto));

            // 加签协作顺序
            bottomRow.Controls.Add(orderLabel = Create<HtmlLabel>(new Literal(GetPropertyString<ManualActivity>(nameof(ManualActivity.WorkOrder))))
                .AddCss(LayoutCssName.ColAuto).SetIsShowClientId(true).As<HtmlLabel>());
            bottomRow.Controls.Add(orderContent = Create<HtmlDiv>(new EnumBfieldSelect()
            {
                EntityName = bentitySpec.EntityName,
                BfieldName = bentitySpec.PrePostWorkOrderBfieldName,
                EnhancePluginEnable = false
            }).AddCss(LayoutCssName.ColAuto).SetIsShowClientId(true).As<HtmlDiv>());

            selectedInput = new HtmlInputString(HtmlInputType.Hidden)
                .SetIsShowClientId(true)
                .AppendTo<HtmlInputString>(bottom.Left);

            HtmlButton button = new HtmlButton();
            button.AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary);
            button.SetContent(GetString(UsualText.Save));
            bottom.Right.Add(button);
            button.Submit += Button_Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        private void CreateTransferButtons(ControlCollection container)
        {
            transferBtn = new HtmlClientButton()
                .SetContent("→")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, SpacingCssName.MB4)
                .SetIsShowClientId(true)
                .AppendTo<HtmlClientButton>(container);

            container.Add(new HtmlDiv());

            untransferBtn = new HtmlClientButton()
                .SetContent("←")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .SetIsShowClientId(true)
                .AppendTo<HtmlClientButton>(container);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        private void CreateUpDownButtons(ControlCollection container)
        {
            upBtn = new HtmlClientButton()
                .SetContent("↑")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary, SpacingCssName.MB4)
                .SetIsShowClientId(true)
                .AppendTo<HtmlClientButton>(container);

            container.Add(new HtmlDiv());

            downBtn = new HtmlClientButton()
                .SetContent("↓")
                .AddCss(BtnCssName.Btn, BtnCssName.BtnPrimary)
                .SetIsShowClientId(true)
                .AppendTo<HtmlClientButton>(container);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Button_Submit(object sender, ButtonEventArgs args)
        {
            string personKeysString = selectedInput.GetPostBackValue();
            if (string.IsNullOrEmpty(personKeysString))
            {
                throw new ArgumentException("请选择人员后再提交。");
            }
            DataKey[] personKeys = Kernel.Plain.Deserialize<DataKey[]>(personKeysString);
            if (personKeys.Length == 0)
            {
                throw new ArgumentException("请选择人员后再提交。");
            }
            OnSubmit(personKeys);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="personKeys"></param>
        protected abstract void OnSubmit(DataKey[] personKeys);
    }
}
