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
using Ea.Extensive;
using Ea.Web.Responsive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Api
{
    /// <summary>
    /// API详情
    /// </summary>
    [QueryString(PARAM_KEY, typeof(ResponderKey), true)]
    public abstract class AbstractApiDoc: AbstractPageControl
    {
        internal const string PARAM_KEY = "key";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Responder responder = Responder.Get(RunningContext, QueryString.Get<ResponderKey>(PARAM_KEY));

            current.Set(responder.Mold);
            current.Set(responder.GetExtension(RunningContext));
            current.Set(responder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<ResponderMold>().Add<Responder>().Add<ResponderExtension>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PageSubtitle = DataContext.Get<ResponderExtension>().GetDesigningDisplayName(RunningContext);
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
            CreateProperties(cellPanel);

            CreateQueryStringsPanel(body.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        protected virtual void CreateQueryStringsPanel(ControlCollection container)
        {
            // 请求参数编辑
            container.Add(new ApiQueryStringsPanel());
            container.Add(new ApiParametersPanel());

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected virtual void CreateProperties(OneDimCellPanel cellPanel)
        {
            cellPanel.CreateFormTitle(GetString(UsualText.Name));
            cellPanel.CreateFormContent(HtmlText.EvalDesigningDisplayName<ResponderExtension>(null));

            cellPanel.CreateFormTitle(GetString(UsualText.Url));
            cellPanel.CreateFormContent(
                new HtmlText().AddDataBinding<Responder>((control, responder) =>
                {
                    control.As<HtmlText>().Value = new UrlBuilder(responder).ToAbsoluteUrl(RunningContext, Request);
                }),
                new HtmlA().AddDataBinding<Responder>((htmlA, responder) =>
                {
                    if (responder.Mold.QueryStrings.IsRequired)
                    {
                        htmlA.Visible = false;
                    }
                    else
                    {
                        htmlA.ResponderKey = responder.Key;
                        htmlA.SetTarget(AnchorTarget.Blank).SetContent(htmlA.GetString(UsualText.Visit)).AddCss(SpacingCssName.PS1);
                    }
                }));

            cellPanel.CreateFormTitle(GetPropertyString<ResponderExtension>(UsualProperty.MODULE));
            cellPanel.CreateFormContent(HtmlText.DisplayName<ResponderExtension>(UsualProperty.MODULE));

            cellPanel.CreateFormTitle(GetPropertyString<ResponderMold>(nameof(ResponderMold.ApiMethod)));
            cellPanel.CreateFormContent(HtmlText.EvalResource<ResponderMold>(nameof(ResponderMold.ApiMethod)));

            cellPanel.CreateFormTitle(GetString(UsualText.Addin));
            cellPanel.CreateFormContent(new HtmlText().AddDataBinding<Responder>((control, responder) =>
            {
                control.As<HtmlText>().Value = responder.Mold.GetAddin(control.Kernel).Title;
            }));

            CreateInOutputPanel(cellPanel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected virtual void CreateInOutputPanel(OneDimCellPanel cellPanel)
        {
            cellPanel.CreateFormTitle("输入类型");
            cellPanel.CreateFormContent(new ApiInputPanel());

            cellPanel.CreateFormTitle("输出类型");
            cellPanel.CreateFormContent(new ApiOutputPanel());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static ProductFactory GetDocFactory(Kernel kernel)
        {
            return ProductFactory.GetCached<AbstractApiDoc>(kernel);
        }
    }
}
