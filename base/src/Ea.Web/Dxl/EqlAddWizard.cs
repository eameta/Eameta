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
using Ea.Data.Validating;
using Ea.Operational;
using Ea.Web.Operational;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 新增Eql
    /// </summary>
    [QueryString(PARAM_PARENT_OPERATION, typeof(Comb), false)]
    [QueryString(PARAM_PARENT_ENTITY, typeof(string), false)]
    [QueryString(PARAM_CALLBACK, typeof(string), true)]
    [GuidAttribute("8ea07603-ee4c-407b-a235-5c632ec563e1")] //0376a08e4cee7b40a2355c632ec563e1
    sealed class EqlAddWizard: AbstractPageControl
    {
        internal const string PARAM_PARENT_OPERATION = "parentOperation";
        internal const string PARAM_PARENT_ENTITY = "parentEntity";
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
            if (QueryString.Contains(PARAM_PARENT_OPERATION))
            {
                BentityOperation bentityOperation = GetOperation<BentityOperation>(QueryString.Get<Comb>(PARAM_PARENT_OPERATION));
                current.Set(PARAM_PARENT_OPERATION, bentityOperation);
                current.Set(PARAM_PARENT_ENTITY, bentityOperation.Bentity);
            }
            else if (QueryString.Contains(PARAM_PARENT_ENTITY))
            {
                current.Set(PARAM_PARENT_ENTITY, GetBentity(QueryString.Get<string>(PARAM_PARENT_ENTITY)));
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
            current.Add<Result>().Add<Bentity>(PARAM_PARENT_ENTITY).Add<BentityOperation>(PARAM_PARENT_OPERATION);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!DataContext.Contains<BentityOperation>(PARAM_PARENT_OPERATION))
            {
                joinCells.All(cell => !(cell.Visible = false));
            }

            Script.RegisterModalCallback($"f{ClientId}", null, QueryString.Get<string>(PARAM_CALLBACK), 3);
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
                if (!dataContext.Contains<Bentity>(PARAM_PARENT_ENTITY))
                {
                    return;
                }

                PropertySelect<Result, string> select = control.As<PropertySelect<Result, string>>();
                Bentity parentBentity = dataContext.Get<Bentity>(PARAM_PARENT_ENTITY);
                select.AddOption(Formatter.String(Kernel, UsualTextTemplate.AngleBrackets0, UsualText.Empty), string.Empty);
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
            operationInput = new PropertyOperationInput<Result>(nameof(Result.OperationId));
            operationInput.AddDataBinding((dataContext, control) =>
            {
                if (!dataContext.Contains<Bentity>(PARAM_PARENT_ENTITY))
                {
                    return;
                }
                string startEntityName = dataContext.Get<Bentity>(PARAM_PARENT_ENTITY).EntityName;
                string endEntityName = null;
                string joinSequenceString = joinSelect.GetCurrentValue((string)null);
                if (!String.IsNullOrEmpty(joinSequenceString))
                {
                    endEntityName = JoinSequence.Parse(control.RunningContext, startEntityName, joinSequenceString).EndEntity.Name;
                }
                operationInput.Filter = new QueryOperationFilter() { EntityName = endEntityName };
            });
            cellPanel.CreateFormContent(operationInput);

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

            if (result.OperationId.IsEmpty)
            {
                if (!String.IsNullOrEmpty(result.Join))
                {
                    string startEntityName = DataContext.Get<Bentity>(PARAM_PARENT_ENTITY).EntityName;
                    Bentity bentity = GetBentity(JoinSequence.Parse(RunningContext, startEntityName, result.Join).EndEntity.Name);
                    if (bentity.NonoperationInquiry == NonoperationInquiryMode.None)
                    {
                        throw new ValidatingException(String.Format("{0}不支持无操作查询，请指定操作！", bentity.GetDesigningDisplayName(RunningContext)));
                    }
                }
                else
                {
                    throw new ValidatingException("请指定操作或选择关联！");
                }
            }

            if (String.IsNullOrEmpty(result.Key))
            {
                if (!String.IsNullOrEmpty(result.Join))
                {
                    result.Key = result.Join;
                }
                else
                {
                    result.Key = Service<IOperationService>().Get<BentityOperation>(result.OperationId).EntityName;
                }
            }

            HttpContext.WriteJson4Func($"f{ClientId}",
                new Json.JsonArray()
                    .Add(result.Key)
                    .Add(result.OperationId.ToString())
                    .Add(result.Join));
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
