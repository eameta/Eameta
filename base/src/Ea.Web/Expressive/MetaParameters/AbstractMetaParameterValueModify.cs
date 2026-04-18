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

using Ea.Customization;
using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Individual;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ea.ValueRanging.BentityGetter;

namespace Ea.Web.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractMetaParameterValueModify<T> : AbstractMetaParameterValueModify where T: AbstractMetaParameter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            T metaParameter = (T)Service<IMetaParameterService>().Get(QueryString.Get<Comb>(PARAM_PARAMETER));
            current.Set(metaParameter);

            MetaParameterValue parameterValue = new MetaParameterValue(metaParameter.Id);
            parameterValue.Value = metaParameter.GetValue(RunningContext, CreateExpressionContext());
            current.Set(parameterValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<T>().Add<MetaParameterValue>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            T metaParameter = DataContext.Get<T>();
            PageTitle = Formatter.String(Resource.GetString(UsualTextTemplate.Modify0), GetString(metaParameter.GetType()));
            PageSubtitle = metaParameter.GetFullDisplayName(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);
            OnHeadCreated(head);

            HtmlDiv body = CreateBody(Controls);
            CreateBodyChildren(body);

            ButtonsBar bottom = CreateFoot(Controls);

            OnBottomCreated(bottom);

            HtmlButton button = HtmlButton.CreatePrimary(GetString(UsualText.Save));
            bottom.Right.Add(button);
            button.Submit += Submit;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="head"></param>
        protected virtual void OnHeadCreated(MdiHead head)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected virtual void CreateBodyChildren(HtmlDiv body)
        {
            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm().AppendTo<OneDimCellPanel>(body.Controls);

            cellPanel.CreateFormTitle(GetString(UsualText.Type));
            cellPanel.CreateFormContent(new HtmlText().AddDataBinding<T>(delegate (Control control, T model) { control.As<HtmlText>().Value = control.GetString(model.GetType()); }));

            cellPanel.CreateFormTitle(GetPropertyString<T>(nameof(AbstractMetaParameter.Module)));
            cellPanel.CreateFormContent(HtmlText.DisplayName<T>(nameof(AbstractMetaParameter.Module)));

            cellPanel.CreateFormTitle(GetPropertyString<T>(UsualProperty.DISPLAY_NAME));
            cellPanel.CreateFormContent(HtmlText.DisplayName<T>(null));

            cellPanel.CreateFormTitle(GetPropertyString<T>(nameof(AbstractMetaParameter.IsUser)));
            cellPanel.CreateFormContent(HtmlText.Boolean<T>(nameof(AbstractMetaParameter.IsUser), BooleanMeaning.YesNo));

            cellPanel.CreateFormTitle(GetString(UsualText.DefaultValue));
            cellPanel.CreateFormContent(new HtmlText()
                .AddDataBinding<T>((control, parameter) =>
                {
                    control.As<HtmlText>().Value = control.Kernel.Plain.Serialize(parameter.GetDefaultValue(control.RunningContext));
                }));

            CreateProperties(cellPanel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected virtual void CreateProperties(OneDimCellPanel cellPanel)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bottom"></param>
        protected virtual void OnBottomCreated(ButtonsBar bottom)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <param name="parameterValue"></param>
        protected virtual void Collect(T parameter, MetaParameterValue parameterValue)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void Submit(object sender, ButtonEventArgs args)
        {
            Collect();
            T metaParameter = DataContext.Get<T>();
            MetaParameterValue parameterValue = DataContext.Get<MetaParameterValue>();
            Collect(DataContext.Get<T>(), parameterValue);
            if (metaParameter.IsUser)
            {
                MetaParameterValueIndividuality individuality;
                if (!MetaParameterValueIndividuality.TryGet(RunningContext, metaParameter, out individuality))
                {
                    individuality = new MetaParameterValueIndividuality(metaParameter);
                }
                individuality.SetValue(Kernel, metaParameter, parameterValue.Value);
                Transact($"设置参数{metaParameter.Id}的值为{Kernel.Plain.Serialize(individuality.TypedValue)}", new IndividualitySetCommand(individuality));
            }
            else
            {
                MetaParameterValueCustom custom;
                if (!Service<ICustomService>().TryGet(RunningContext, metaParameter.Id.ToString(), out custom))
                {
                    custom = new MetaParameterValueCustom(metaParameter.Id);
                }
                custom.TypedValue = parameterValue.Value;
                Transact($"设置参数{metaParameter.Id}的值为{Kernel.Plain.Serialize(custom.TypedValue)}", Service<ICustomService>().CreateSetCommand(custom));
            }

            OnSubmitted();
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void OnSubmitted()
        {
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_PARAMETER, typeof(Comb), true)]
    public abstract class AbstractMetaParameterValueModify: AbstractPageControl
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_PARAMETER = "parameter";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ProductFactory GetModifyFactory(Kernel kernel)
        {
            return ProductFactory.GetCached<AbstractMetaParameterValueModify>(kernel, AddinTypes.Web | AddinTypes.Design);
        }
    }
}
