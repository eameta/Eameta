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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyDynamicTextEdit<TData>: Control
    {
        private readonly HtmlTextArea textArea;
        private readonly HtmlA helperEntry;

        /// <summary>
        /// 
        /// </summary>
        public PropertyDynamicTextEdit()
        {
            HtmlDiv container = new HtmlDiv()
                //.AddCss(SpacingCssName.MB1)
                .AppendTo<HtmlDiv>(Controls);

            textArea = new HtmlTextArea()
                .AppendTo<HtmlTextArea>(container.Controls);

            // 帮助
            helperEntry = new HtmlA()
                .SetEnableHistory(false)
                .AddCss(BtnCssName.Btn, BtnCssName.BtnLink, BtnCssName.BtnInline, SpacingCssName.ME3)
                .AppendTo<HtmlA>(Controls);

            new HtmlSpan()
                .SetContent("<% 与 %>之间的内容为表达式，会进行估值计算并呈现结果")
                .AddCss(ColorCssName.TextSecondary, TextCssName.Small)
                .AppendTo(Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyDynamicTextEdit(string propertyName): this()
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource EditExpressionResource
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (EditExpressionResource == null)
            {
                SetVisible(false);
                return;
            }

            // 帮助
            helperEntry.SetResponder<ExpressionReferPage>().AddParameter(ExpressionReferPage.PARAM_RESOURCE, EditExpressionResource)
                .SetModal(ModalSize.ExtraLarge, ModalReturnAction.None).SetContent(GetString(UsualText.Help));

            TData target = DataContext.Get<TData>(DataName);
            string dynamicText = Eval.Do<string>(Kernel, target, PropertyName);
            textArea.InitialValue = dynamicText;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            string dynamicText;
            if (!textArea.TryGetPostBackValue(out dynamicText))
            {
                return;
            }

            TData target = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, target, PropertyName, dynamicText);
        }
    }
}
