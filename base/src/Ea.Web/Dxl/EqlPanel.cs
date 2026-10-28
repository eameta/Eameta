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
using Ea.Web.Expressive;
using Ea.Web.Expressive.Patterned;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EqlPanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public EqlPanel(): base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            KeyValuePair<string, Eql> pair = current.Get<KeyValuePair<string, Eql>>();
            current.Set(pair.Value);
            current.Set(Service<IOperationService>().Get<BentityOperation>(pair.Value.Operation));
            current.Set(pair.Value.Children);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Eql>().Add<BentityOperation>().Add<Eqls>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            HtmlDiv card = new HtmlDiv().AddCss(CardCssName.Card, SpacingCssName.MB1).AppendTo<HtmlDiv>(Controls);

            Create<HtmlDiv>(
                new HtmlText().AddDataBinding((dataContext, control) =>
                {
                    KeyValuePair<string, Eql> pair = dataContext.Get<KeyValuePair<string, Eql>>();
                    control.As<HtmlText>().Value = String.Format("{0}: {1}", pair.Key, dataContext.Get<BentityOperation>().GetDesigningDisplayName(control.RunningContext));
                }),
                HtmlButton.CreateDanger(GetString(UsualText.Delete)).AddSubmit(Delete).SetFollowupAction(ButtonFollowupAction.None).AddCss(BtnCssName.BtnInline, FloatCssName.FloatEnd),
                new HtmlSpan().AddCss(FloatCssName.FloatEnd, SpacingCssName.PE2).AddDataBinding((dataContext, control) =>
                {
                    Eql eql = dataContext.Get<Eql>();
                    control.As<HtmlSpan>().SetContent(eql.Join);
                })
            ).AddCss(CardCssName.CardHeader).AppendTo(card.Controls);

            HtmlDiv cardBody = new HtmlDiv().AddCss(CardCssName.CardBody).AppendTo<HtmlDiv>(card.Controls);

            // 先决条件
            HtmlDiv preconditionGroupPanel = new HtmlDiv().AddCss(FormCssName.FormGroup).AppendTo<HtmlDiv>(cardBody.Controls);
            Create<HtmlLabel>().SetContent(GetPropertyString<Eql>(nameof(Eql.Precondition))).AppendTo(preconditionGroupPanel.Controls);
            new PropertyConditionEdit<Eql>(nameof(Eql.Precondition))
                .AddDataBinding<Eql>((control, eql) =>
                {
                    control.As<AbstractConditionEdit>().EditExpressionResource = eql.CreatePreconditionExpressionResource(control.RunningContext);
                }).AppendTo(preconditionGroupPanel.Controls);

            // 条件
            HtmlDiv conditionGroupPanel = new HtmlDiv().AddCss(FormCssName.FormGroup).AppendTo<HtmlDiv>(cardBody.Controls);
            Create<HtmlLabel>().SetContent(GetPropertyString<Eql>(nameof(Eql.Condition))).AppendTo(conditionGroupPanel.Controls);
            new PropertyConditionEdit<Eql>(nameof(Eql.Condition))
                .AddDataBinding<Eql>((control, eql) =>
                {
                    control.As<AbstractConditionEdit>().EditExpressionResource = eql.CreateConditionExpressionResource(control.RunningContext);
                }).AppendTo(conditionGroupPanel.Controls);

            // 视图主表条件
            HtmlDiv primaryConditionGroupPanel = new HtmlDiv().AddCss(FormCssName.FormGroup).AppendTo<HtmlDiv>(cardBody.Controls);
            Create<HtmlLabel>().SetContent(GetPropertyString<Eql>(nameof(Eql.PrimaryCondition))).AppendTo(primaryConditionGroupPanel.Controls);
            new PropertyConditionEdit<Eql>(nameof(Eql.PrimaryCondition))
                .AddDataBinding<Eql>((control, eql) =>
                {
                    if (eql.IsView(control.RunningContext))
                    {
                        control.As<AbstractConditionEdit>().EditExpressionResource = eql.CreatePrimaryConditionExpressionResource(control.RunningContext);
                    }
                    else
                    {
                        control.SetVisible(false);
                    }
                }).AppendTo(primaryConditionGroupPanel.Controls);
            primaryConditionGroupPanel.AddDataBinding<Eql>((control, eql) =>
                {
                    control.SetVisible(eql.IsView(control.RunningContext));
                });

            // 排序
            HtmlDiv ordersGroupPanel = new HtmlDiv().AddCss(FormCssName.FormGroup).AppendTo<HtmlDiv>(cardBody.Controls);
            Create<HtmlLabel>().SetContent(GetPropertyString<Eql>(nameof(Eql.Orders))).AppendTo(ordersGroupPanel.Controls);
            new PropertyOrdersEdit<Eql>(nameof(Eql.Orders))
                .AddDataBinding<Eql>((control, eql) =>
                {
                    control.As<AbstractOrdersEdit>().EditExpressionResource = eql.CreateConditionExpressionResource(control.RunningContext);
                }).AppendTo(ordersGroupPanel.Controls);

            // 翻页参数
            cardBody.Controls.Add(new EqlPagingEdit());

            // 启用总记录数
            HtmlDiv enableTotalGroupPanel = new HtmlDiv().AddCss(FormCssName.FormGroup).AppendTo<HtmlDiv>(cardBody.Controls);
            new PropertyBooleanCheckBox<Eql>(nameof(Eql.EnableTotal)).WrapLabel(GetPropertyString<Eql>(nameof(Eql.EnableTotal)), false).AppendTo(enableTotalGroupPanel.Controls);

            ButtonsBar buttonsBar = ButtonsBar.Create().AddCss(SpacingCssName.MB1).AppendTo<ButtonsBar>(cardBody.Controls);

            // 提交按钮
            HtmlButton submitButton = HtmlButton.CreatePrimary(GetString(UsualText.Update));
            buttonsBar.Right.Add(submitButton);
            submitButton.Submit += Submit;
            submitButton.FollowupAction = ButtonFollowupAction.None;
            submitButton.AddCss(BtnCssName.BtnSmall);

            cardBody.Controls.Add(new EqlsPanel());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Submit(object sender, ButtonEventArgs args)
        {
            Collect();
            DataContext.Get<RootEqls>().SaveToRoot(RunningContext);
            DirtyDataContext<RootEqls>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Delete(object sender, ButtonEventArgs args)
        {
            Collect();
            Eql eql = DataContext.Get<Eql>();
            eql.Container.Remove(eql.KeyInContainer);
            DataContext.Get<RootEqls>().SaveToRoot(RunningContext);
            DirtyDataContext<RootEqls>();
        }
    }
}
