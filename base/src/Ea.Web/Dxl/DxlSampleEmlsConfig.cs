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
using Ea.Data.Operational;
using Ea.Dxl;
using Ea.Operational;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(PARAM_SAMPLE, typeof(Comb), false)]
    [QueryString(PARAM_OPERATION, typeof(Comb), false)]
    [GuidAttribute("93a87603-7ff4-4235-88dc-e934e0f971da")] //0376a893f47f354288dce934e0f971da
    sealed class DxlSampleEmlsConfig: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_OPERATION = "operation";
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_SAMPLE = "sample";

        private HtmlInputString eqlsInput;

        /// <summary>
        /// 
        /// </summary>
        internal string EmlsJson
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            DxlSampleEmls sampleEmls;
            Emls emls;
            Comb sampleId;
            if (QueryString.TryGet(PARAM_SAMPLE, out sampleId))
            {
                sampleEmls = Service<IDxlSampleService>().Get<DxlSampleEmls>(sampleId);
                emls = sampleEmls.Dxl;
            }
            else
            {
                sampleEmls = new DxlSampleEmls() { Id = Comb.NewComb() };

                emls = new Emls();
                MutateOperation operation = Service<IOperationService>().Get<MutateOperation>(QueryString.Get<Comb>(PARAM_OPERATION));
                emls.Add(operation.EntityName, new Eml(RunningContext, operation));
                sampleEmls.Json = JsonUtil.Serialize(Kernel, true, emls).ToString();
                sampleEmls.DisplayName.AddCandidate(operation.FullDisplayName);
            }

            if (IsPostBack)
            {
                if (EmlsJson != null)
                {
                    emls = JsonUtil.Deserialize<Emls>(Kernel, EmlsJson);
                }
                else
                {
                    string jsonString;
                    if (eqlsInput.TryGetPostBackValue(out jsonString))
                    {
                        emls = JsonUtil.Deserialize<Emls>(Kernel, jsonString);
                    }
                }
            }

            current.Set(emls);
            current.Set(sampleEmls);
            current.Set(new RootEmls() { Emls = emls, Page = this });
            current.Set(emls.Simulate(RunningContext));

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DxlSampleEmls>().Add<Emls>().Add<RootEmls>().Add<Emrs>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageSubtitle = DataContext.Get<DxlSampleEmls>().DisplayName.Get(RunningContext);
            eqlsInput.InitialValue = JsonUtil.Serialize(Kernel, true, DataContext.Get<Emls>()).ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default);
            new DeleteButton().AppendTo(head.Right);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateTwoGroupForm();
            body.Controls.Add(cellPanel);

            OneDimCell cell = cellPanel.CreateBody(
                new HtmlFieldset().AddTitle("编辑").AddBody(new EmlsPanel()).AddCss(FieldsetCssName.Normal)
                ).SetColspan(2);

            // Sample属性编辑面板
            OneDimCellPanel sampleCellPanel = OneDimCellPanel.CreateOneGroupForm();
            cell.Controls.Add(sampleCellPanel);
            // 显示名
            sampleCellPanel.CreateFormTitle(GetString(UsualText.DisplayName));
            sampleCellPanel.CreateBody(new MetaMultilingualTextEdit<DxlSampleEmls>(nameof(DxlSample.DisplayName)));

            ButtonsBar buttonsBar = ButtonsBar.Create().AppendTo<ButtonsBar>(cell.Controls);

            // 提交按钮
            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            buttonsBar.Right.Add(button);
            button.Submit += Submit;
            button.FollowupAction = ButtonFollowupAction.Return;

            cellPanel.CreateBody(new HtmlFieldset().AddTitle("输入").AddBody(new MutateInputPanel()).AddCss(FieldsetCssName.Normal),
                new HtmlFieldset().AddTitle("输出").AddBody(new MutateOutputPanel()).AddCss(FieldsetCssName.Normal)).SetColspan(2);

            Controls.Add(eqlsInput = new HtmlInputString(HtmlInputType.Hidden));
            eqlsInput.PostBackValueEnable = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Submit(object sender, ButtonEventArgs args)
        {
            Collect();

            DxlSampleEmls sampleEmls = DataContext.Get<DxlSampleEmls>();
            Emls emls = DataContext.Get<Emls>();
            sampleEmls.Json = JsonUtil.Serialize(Kernel, emls).ToString();
            if (emls.Count > 0)
            {
                sampleEmls.OperationId = CUtil.First(emls).Value.Operation;
            }

            Transact("", MetaUtil.CreateSetCommand(sampleEmls));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DeleteButton : HtmlButton
        {
            /// <summary>
            /// 
            /// </summary>
            public DeleteButton()
            {
                AddCss(BtnCssName.Btn, BtnCssName.BtnDanger);
                SetFollowupAction(ButtonFollowupAction.Return);
            }

            /// <summary>
            /// 
            /// </summary>
            protected internal override void PreRender()
            {
                base.PreRender();
                SetContent(GetString(UsualText.Delete));
                SetConfirmMessage(GetString(UsualText.DeleteConfirm));
                Visible = DataContext.Get<DxlSampleEmls>().Operation != null;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                DxlSampleEmls sampleEmls = DataContext.Get<DxlSampleEmls>();
                Transact("", MetaUtil.CreateDeleteCommand(sampleEmls));
            }
        }
    }
}
