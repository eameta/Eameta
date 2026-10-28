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
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Operational;
using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 新增Eql
    /// </summary>
    [QueryString(PARAM_PARENT, typeof(Comb), false)]
    [QueryString(PARAM_CALLBACK, typeof(string), true)]
    [GuidAttribute("c5a87603-e6f3-4f98-9be8-7102c98d8ff0")] //0376a8c5f3e6984f9be87102c98d8ff0
    sealed class EmlAddWizard: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_PARENT = "parent";
        /// <summary>
        /// 
        /// </summary>
        internal const string PARAM_CALLBACK = "callback";

        private OneDimCell[] joinCells;
        PropertySelect<Result, string> joinSelect;
        PropertyOperationInput<Result> operationInput;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            if (QueryString.Contains(PARAM_PARENT))
            {
                current.Set(PARAM_PARENT, GetOperation<BentityOperation>(QueryString.Get<Comb>(PARAM_PARENT)));
            }
            current.Set(new Result());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Result>().Add<BentityOperation>(PARAM_PARENT);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<BentityOperation>(PARAM_PARENT))
            {
                joinCells.All(cell => !(cell.Visible = false));
            }

            Script.RegisterModalCallback($"f{ClientId}", null, QueryString.Get<string>(PARAM_CALLBACK), 2);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default);

            HtmlDiv body = CreateBody(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            body.Controls.Add(cellPanel);

            cellPanel.CreateFormTitle("Key");
            cellPanel.CreateFormContent(new PropertyStringInput<Result>(nameof(Result.Key)).SetPlaceHolder(GetString(UsualText.Default)));

            joinCells = new OneDimCell[2];
            joinCells[0] = cellPanel.CreateFormTitle("关联");
            joinCells[1] = cellPanel.CreateFormContent(joinSelect = new PropertySelect<Result, string>(nameof(Result.Join))
                .SetIsPostBackOnChanged(true).AddDataBinding((dataContext, control) =>
            {
                if (!dataContext.Contains<BentityOperation>(PARAM_PARENT))
                {
                    return;
                }

                PropertySelect<Result, string> select = control.As<PropertySelect<Result, string>>();
                Bentity parentBentity = dataContext.Get<BentityOperation>(PARAM_PARENT).Bentity;
                select.AddOption(string.Empty, string.Empty);
                foreach (JoinSequence sequence in JoinSequence.GetPositives(control.GetDao().EntityConfigurator, parentBentity.EntityName))
                {
                    select.AddOption(JoinSequenceUtil.GetDisplayName(control.RunningContext, sequence), sequence.ToString(), "+");
                }
                foreach(EntityChild entityChild in parentBentity.Entity.Children)
                {
                    JoinSequence sequence = entityChild.ChildSicite.CreateNegativeJoinSegment().ToSequence();
                    select.AddOption(JoinSequenceUtil.GetDisplayName(control.RunningContext, sequence), sequence.ToString(), "-");
                }
            }).As<PropertySelect<Result, string>>());

            cellPanel.CreateFormTitle(GetString(UsualMetaModel.Operation));
            cellPanel.CreateFormContent(operationInput = new PropertyOperationInput<Result>(nameof(Result.OperationId)) { Filter = new MutateOperationFilter() });

            ButtonsBar buttonsBar = ButtonsBar.Create().AppendTo<ButtonsBar>(body.Controls);

            // 提交按钮
            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Add));
            buttonsBar.Right.Add(button);
            button.Submit += Submit;
            button.FollowupAction = ButtonFollowupAction.None;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Submit(object sender, ButtonEventArgs args)
        {
            Collect();

            Result result = DataContext.Get<Result>();
            ArgumentValidation.CheckEmpty(nameof(Result.OperationId), result.OperationId);

            if (String.IsNullOrEmpty(result.Key))
            {
                result.Key = Service<IOperationService>().Get<BentityOperation>(result.OperationId).EntityName;
            }
            ArgumentValidation.CheckVariableName(nameof(Result.Key), result.Key);

            HttpContext.WriteJson4Func($"f{ClientId}", new Json.JsonArray().Add(result.Key).Add(result.OperationId.ToString()));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class Result
        {
            public Comb OperationId
            {
                get;
                set;
            }

            public string Key
            {
                get;
                set;
            }

            public string Join
            {
                get;
                set;
            }
        }
    }
}
