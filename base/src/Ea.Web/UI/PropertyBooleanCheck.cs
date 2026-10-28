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

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyBooleanCheck<TData> : AbstractHtmlContainerElementControl, IDataControl, IFormControl
    {
        readonly PropertyBooleanCheckBox<TData> checkbox;
        readonly HtmlLabel falseLabel;
        readonly HtmlLabel trueLabel;

        /// <summary>
        /// 
        /// </summary>
        public PropertyBooleanCheck(): base(HtmlTag.Div)
        {
            Controls.Add(falseLabel = new HtmlLabel());
            falseLabel.IsShowClientId = true;

            Controls.Add(checkbox = new PropertyBooleanCheckBox<TData>());

            Controls.Add(trueLabel = new HtmlLabel());
            trueLabel.IsShowClientId = true;

            falseLabel.ForControl = checkbox;
            trueLabel.ForControl = checkbox;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyBooleanCheck(string propertyName): this()
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get => checkbox.PropertyName;
            set => checkbox.PropertyName = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get => checkbox.DataName;
            set => checkbox.DataName = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FalseText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TrueText
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BooleanMeaning UsualMeaning
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsSwitch
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Inline
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsPostBackOnClick
        {
            get => checkbox.IsPostBackOnClick;
            set => checkbox.IsPostBackOnClick = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public PropertyBooleanCheckBox<TData> CheckBox
        {
            get => checkbox;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetTrueText(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            if (UsualMeaning != BooleanMeaning.None)
            {
                return BooleanUtil.GetDisplayName(kernel, UsualMeaning, true) ?? TrueText;
            }
            else
            {
                return BooleanUtil.GetDisplayName<TData>(kernel, PropertyName, true) ?? TrueText;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetFalseText(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            if (UsualMeaning != BooleanMeaning.None)
            {
                return BooleanUtil.GetDisplayName(kernel, UsualMeaning, false) ?? FalseText;
            }
            else
            {
                return BooleanUtil.GetDisplayName<TData>(kernel, PropertyName, false) ?? FalseText;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            base.CreateChildControls();
            falseLabel.SetContent(GetFalseText(RunningContext));
            trueLabel.SetContent(GetTrueText(RunningContext));
            HtmlInputBooleanCheckBox.SetUsualCss(this, checkbox, trueLabel, IsSwitch, Inline);
            falseLabel.AddCss(FormCssName.FormCheckLabel);
            AddCss(FormCssName.FormSwitch2Label);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsChecked()
        {
            return checkbox.IsChecked();
        }
    }
}
