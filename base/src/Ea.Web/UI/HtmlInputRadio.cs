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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class HtmlInputRadio: AbstractHtmlInput
    {
        private string value;
        private bool initialChecked;
        private string name;

        /// <summary>
        /// 
        /// </summary>
        public HtmlInputRadio()
            : base(HtmlInputType.Radio)
        {
        }

        /// <summary>
        /// 指定名称
        /// </summary>
        [XmlIgnoreValue("")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public HtmlInputRadio SetValue(string v)
        {
            Value = v;
            return this;
        }

        /// <summary>
        /// 初始是否选中
        /// </summary>
        public bool InitialChecked
        {
            get { return initialChecked; }
            set { initialChecked = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string OptionsName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="v"></param>
        /// <returns></returns>
        public HtmlInputRadio SetInitialChecked(bool v)
        {
            InitialChecked = v;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            ProcessNameAndInitialChecked();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);

            if (!String.IsNullOrEmpty(name))
            {
                attributes.Add(HtmlAttribute.Name, name);
            }

            if (!String.IsNullOrEmpty(value))
            {
                attributes.Add(HtmlAttribute.Value, value);
            }

            if (InitialChecked)
            {
                attributes.Add(HtmlAttribute.Checked, null);
            }
        }

        /// <summary>
        /// 处理名称和初始是否选中
        /// </summary>
        private void ProcessNameAndInitialChecked()
        {
            if (string.IsNullOrEmpty(Name) && DataContext.Contains<RadioListOptions>(OptionsName))
            {
                RadioListOptions listOptions = DataContext.Get<RadioListOptions>(OptionsName);
                name = listOptions.Name;
                // 没有值时，对比是否相等没有意义
                InitialChecked = (Value != null && listOptions.InitialCheckedValue == Value);
            }
            else
            {
                name = string.IsNullOrEmpty(Name) ? UniqueId : Name;
            }
        }

        /// <summary>
        /// 当前是否选中（根据情况选用处理初始值以及回发值）
        /// </summary>
        /// <returns></returns>
        public bool IsChecked()
        {
            ProcessNameAndInitialChecked();

            if (IsPostBack)
            {
                if (name == UniqueId)
                {
                    return Form.NullableGetString(UniqueId) != null;
                }
                return Value != null && CUtil.Contains(Form.GetValues(name), Value);
            }
            return InitialChecked;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv WrapLable(string labelText, bool inline)
        {
            HtmlLabel label = new HtmlLabel();
            label.Content = labelText;
            return WrapLable(label, inline);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="label"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv WrapLable(HtmlLabel label, bool inline)
        {
            HtmlDiv formCheck = new HtmlDiv();

            if (!DefaultCssNameEnable)
            {
                formCheck.AddCss(FormCssName.FormCheck).AddCss(inline, FormCssName.FormCheckInline);

                formCheck.Controls.Add(this);
                formCheck.Controls.Add(label);
                label.ForControl = this;
                label.AddCss(FormCssName.FormCheckLabel);

                AddCss(FormCssName.FormCheckInput);
            }
            else
            {
                formCheck.AddCss(FormCssName.FormCheck).AddCss(inline, FormCssName.FormCheckInline);

                formCheck.Controls.Add(this);
                formCheck.Controls.Add(label);
                label.ForControl = this;
                label.AddCss(FormCssName.FormCheckLabel);
            }

            return formCheck;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="labelText"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public static HtmlDiv CreateLable(string value, string labelText, bool inline)
        {
            HtmlInputRadio radio = new HtmlInputRadio();
            radio.Value = value;
            return radio.WrapLable(labelText, inline);
        }
    }
}
