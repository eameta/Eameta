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
using Ea.Globalization;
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
    [GuidAttribute("709b7603-9eb1-4cc8-bc71-60056a4964ab")] //03769b70b19ec84cbc7160056a4964ab
    sealed class DxlSampleEqlsConfig: AbstractPageControl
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
        internal string EqlsJson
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

            DxlSampleEqls sampleEqls;
            Eqls eqls;
            Comb sampleId;
            if (QueryString.TryGet(PARAM_SAMPLE, out sampleId))
            {
                sampleEqls = Service<IDxlSampleService>().Get<DxlSampleEqls>(sampleId);
                eqls = sampleEqls.Dxl;
            }
            else
            {
                sampleEqls = new DxlSampleEqls() { Id = Comb.NewComb() };

                eqls = new Eqls();
                BentityOperation operation = Service<IOperationService>().Get<BentityOperation>(QueryString.Get<Comb>(PARAM_OPERATION));
                eqls.Add(operation.EntityName, new Eql(operation) { Paging = new EqlNumberPaging() { Number = 1, Size = 20 } });
                sampleEqls.Json = JsonUtil.Serialize(Kernel, true, eqls).ToString();
                sampleEqls.DisplayName.AddCandidate(operation.FullDisplayName);
            }

            if (IsPostBack)
            {
                if (EqlsJson != null)
                {
                    eqls = JsonUtil.Deserialize<Eqls>(Kernel, EqlsJson);
                }
                else
                {
                    string jsonString;
                    if (eqlsInput.TryGetPostBackValue(out jsonString))
                    {
                        eqls = JsonUtil.Deserialize<Eqls>(Kernel, jsonString);
                    }
                }
            }

            current.Set(eqls);
            current.Set(new RootEqls() { Eqls = eqls, Page = this });
            current.Set(sampleEqls);
            current.Set(eqls.SimulateDoQuery(RunningContext));

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<DxlSampleEqls>().Add<Eqls>().Add<RootEqls>().Add<Eqrs>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageSubtitle = DataContext.Get<DxlSampleEqls>().DisplayName.Get(RunningContext);
            eqlsInput.InitialValue = JsonUtil.Serialize(Kernel, DataContext.Get<Eqls>()).ToString();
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
                new HtmlFieldset().AddTitle("编辑").AddBody(new EqlsPanel()).AddCss(FieldsetCssName.Normal)
                ).SetColspan(2);

            // Sample属性编辑面板
            OneDimCellPanel sampleCellPanel = OneDimCellPanel.CreateOneGroupForm();
            cell.Controls.Add(sampleCellPanel);
            // 显示名
            sampleCellPanel.CreateFormTitle(GetString(UsualText.DisplayName));
            sampleCellPanel.CreateBody(new MetaMultilingualTextEdit<DxlSampleEqls>(nameof(DxlSample.DisplayName)));

            ButtonsBar buttonsBar = ButtonsBar.Create().AppendTo<ButtonsBar>(cell.Controls);

            // 提交按钮
            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            buttonsBar.Right.Add(button);
            button.Submit += Submit;
            button.FollowupAction = ButtonFollowupAction.Return;

            cellPanel.CreateBody(
                new HtmlFieldset().AddTitle("输入").AddBody(new QueryInputPanel()).AddCss(FieldsetCssName.Normal),
                new HtmlFieldset().AddTitle("输出（并非实际查询）").AddBody(new QueryOutputPanel()).AddCss(FieldsetCssName.Normal)
                ).SetColspan(2);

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

            DxlSampleEqls sampleEqls = DataContext.Get<DxlSampleEqls>();
            Eqls eqls = DataContext.Get<Eqls>();
            sampleEqls.Json = JsonUtil.Serialize(Kernel, eqls).ToString();
            if (eqls.Count > 0)
            {
                sampleEqls.OperationId = CUtil.First(eqls).Value.Operation;
            }

            Transact("", MetaUtil.CreateSetCommand(sampleEqls));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class DeleteButton: HtmlButton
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
                Visible = DataContext.Get<DxlSampleEqls>().Operation != null;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventArgument"></param>
            protected override void OnPostBackEventRaised(string eventArgument)
            {
                DxlSampleEqls sampleEqls = DataContext.Get<DxlSampleEqls>();
                Transact("", MetaUtil.CreateDeleteCommand(sampleEqls));
            }
        }
    }
}
