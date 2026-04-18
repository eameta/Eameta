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
    sealed class EmlPanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public EmlPanel(): base(DataResourceCreatingType.Inherit)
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
            KeyValuePair<string, Eml> pair = current.Get<KeyValuePair<string, Eml>>();
            current.Set(pair.Value);
            current.Set(Service<IOperationService>().Get<BentityOperation>(pair.Value.Operation));
            current.Set(pair.Value.Follows);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Eml>().Add<BentityOperation>().Add<Emls>();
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
                    KeyValuePair<string, Eml> pair = dataContext.Get<KeyValuePair<string, Eml>>();
                    control.As<HtmlText>().Value = String.Format("{0}: {1}", pair.Key, dataContext.Get<BentityOperation>().GetDesigningDisplayName(control.RunningContext));
                }),
                HtmlButton.CreateDanger(GetString(UsualText.Delete)).AddSubmit(Delete).SetFollowupAction(ButtonFollowupAction.None).AddCss(BtnCssName.BtnInline, FloatCssName.FloatEnd)
            ).AddCss(CardCssName.CardHeader).AppendTo(card.Controls);

            HtmlDiv cardBody = new HtmlDiv().AddCss(CardCssName.CardBody).AppendTo<HtmlDiv>(card.Controls);

            // 先决条件
            HtmlDiv preconditionGroupPanel = new HtmlDiv().AddCss(FormCssName.FormGroup).AppendTo<HtmlDiv>(cardBody.Controls);
            Create<HtmlLabel>().SetContent(GetPropertyString<Eml>(nameof(Eml.Precondition))).AppendTo(preconditionGroupPanel.Controls);
            new PropertyConditionEdit<Eml>(nameof(Eml.Precondition))
                .AddDataBinding<Eml>((control, eml) =>
                {
                    control.As<AbstractConditionEdit>().EditExpressionResource = eml.CreatePreconditionExpressionResource(control.RunningContext);
                }).AppendTo(preconditionGroupPanel.Controls);

            ButtonsBar buttonsBar = ButtonsBar.Create().AddCss(SpacingCssName.MY1).AppendTo<ButtonsBar>(cardBody.Controls);

            // 提交按钮
            HtmlButton submitButton = HtmlButton.CreatePrimary(GetString(UsualText.Update));
            buttonsBar.Right.Add(submitButton);
            submitButton.Submit += Submit;
            submitButton.FollowupAction = ButtonFollowupAction.None;
            submitButton.AddCss(BtnCssName.BtnSmall);

            cardBody.Controls.Add(new EmlsPanel());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Submit(object sender, ButtonEventArgs args)
        {
            Collect();
            DataContext.Get<RootEmls>().SaveToRoot(RunningContext);
            DirtyDataContext<RootEmls>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        void Delete(object sender, ButtonEventArgs args)
        {
            Collect();
            Eml eml = DataContext.Get<Eml>();
            eml.Container.Remove(eml.KeyInContainer);
            DataContext.Get<RootEmls>().SaveToRoot(RunningContext);
            DirtyDataContext<RootEmls>();
        }
    }
}
