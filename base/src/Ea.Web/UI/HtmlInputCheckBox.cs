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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class HtmlInputCheckBox: AbstractHtmlInput
    {
        private string name;

        /// <summary>
        /// 
        /// </summary>
        public HtmlInputCheckBox()
            : base(HtmlInputType.Checkbox)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 初始是否选中
        /// </summary>
        [XmlIgnore]
        public virtual bool InitialChecked
        {
            get;
            set;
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
        /// 设置初始是否选中
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public HtmlInputCheckBox SetInitialChecked(bool _value)
        {
            InitialChecked = _value;
            return this;
        }

        /// <summary>
        /// 处理名称和初始是否选中
        /// </summary>
        private void ProcessNameAndInitialChecked()
        {
            if (DataContext.Contains<CheckBoxListOptions>(OptionsName))
            {
                CheckBoxListOptions listOptions = DataContext.Get<CheckBoxListOptions>(OptionsName);
                name = listOptions.Name;
                InitialChecked = listOptions.InitialCheckedValues.Contains(Value);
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
        [XmlIgnore]
        public string OptionsName
        {
            get;
            set;
        }

        /// <summary>
        /// 点击时自动回发
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsPostBackOnClick
        {
            get;
            set;
        }

        /// <summary>
        /// 自定义回发脚本
        /// </summary>
        [XmlIgnoreValue("")]
        public string PostBackJs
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
            ProcessNameAndInitialChecked();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool IsPostBack => base.IsPostBack && Form.Contains(MarkUnqiueId);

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

            if (!String.IsNullOrEmpty(Value))
            {
                attributes.Add(HtmlAttribute.Value, Value);
            }

            bool isChecked;
            if (IsPostBack && GetEnablePostBackValue())
            {
                if (name == UniqueId)
                {
                    isChecked = Form.NullableGetString(UniqueId) != null;
                }
                else
                {
                    isChecked = Value != null && CUtil.Contains(Form.GetValues(name), Value);
                }
            }
            else
            {
                isChecked = InitialChecked;
            }

            if (isChecked)
            {
                attributes.Add(HtmlAttribute.Checked, null);
            }

            JavascriptBuilder onclickJs = new JavascriptBuilder($"document.getElementsByName('{MarkUnqiueId}')[0].value=(this.checked?'true':'false');");

            if (IsPostBackOnClick && !IsDesigningControl)
            {
                onclickJs.Append(string.IsNullOrEmpty(PostBackJs) ? Script.GetNoneventPostBackJs() : PostBackJs);
            }
            attributes.Add(HtmlAttribute.Onclick, onclickJs.ToString());
        }

        private string markUniqueId;

        /// <summary>
        /// 
        /// </summary>
        private string MarkUnqiueId
        {
            get => markUniqueId ??= Control.JoinUniqueId(UniqueId, "1");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            // 呈现隐藏输入框，用于判断当前是否为回发
            writer.RenderInputHidden(MarkUnqiueId, Plain.Serialize(InitialChecked));
        }

        /// <summary>
        /// 获取回发值
        /// </summary>
        /// <param name="isChecked"></param>
        /// <returns></returns>
        public bool TryGetPost(out bool isChecked)
        {
            if (Form.TryGet(MarkUnqiueId, out bool value))
            {
                isChecked = value;
                return true;
            }

            isChecked = default;
            return false;
        }

        #region 包装

        /// <summary>
        /// 
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv WrapLabel(string labelText, bool inline)
        {
            return WrapLabel(labelText, false, inline);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="asSwitch"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv WrapLabel(string labelText, bool asSwitch, bool inline)
        {
            HtmlDiv checkLabel = new HtmlDiv();
            checkLabel.Controls.Add(this);

            HtmlLabel label = new HtmlLabel();
            label.ForControl = this;
            label.SetContent(labelText);
            checkLabel.Controls.Add(label);

            SetUsualCss(checkLabel, this, label, asSwitch, inline);
            return checkLabel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="label"></param>
        /// <param name="asSwitch"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv WrapLabel(HtmlLabel label, bool asSwitch, bool inline)
        {
            HtmlDiv checkLabel = new HtmlDiv();
            checkLabel.Controls.Add(this);

            label.ForControl = this;
            checkLabel.Controls.Add(label);

            SetUsualCss(checkLabel, this, label, asSwitch, inline);
            return checkLabel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv ToSwitch(bool inline)
        {
            HtmlDiv checkLabel = new HtmlDiv();
            checkLabel.Controls.Add(this);

            SetUsualCss(checkLabel, this, null, true, inline);
            return checkLabel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="labelText"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv ToSwitch(string labelText, bool inline)
        {
            HtmlDiv checkLabel = new HtmlDiv();
            checkLabel.Controls.Add(this);

            HtmlLabel label = new HtmlLabel();
            label.ForControl = this;
            label.SetContent(labelText);
            checkLabel.Controls.Add(label);

            SetUsualCss(checkLabel, this, label, true, inline);
            return checkLabel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="label"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public HtmlDiv ToSwitch(HtmlLabel label, bool inline)
        {
            HtmlDiv checkLabel = new HtmlDiv();
            checkLabel.Controls.Add(this);

            label.ForControl = this;
            checkLabel.Controls.Add(label);

            SetUsualCss(checkLabel, this, label, true, inline);
            return checkLabel;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkLabel"></param>
        /// <param name="checkBox"></param>
        /// <param name="label"></param>
        /// <param name="asSwitch"></param>
        /// <param name="inline"></param>
        /// <returns></returns>
        public static void SetUsualCss(AbstractHtmlContainerElementControl checkLabel, HtmlInputCheckBox checkBox, HtmlLabel label, bool asSwitch, bool inline)
        {
            if (asSwitch)
            {
                checkBox.DefaultCssNameEnable = false;
            }

            if (!checkBox.DefaultCssNameEnable)
            {
                if (asSwitch)
                {
                    checkLabel.AddCss(FormCssName.FormCheck, FormCssName.FormSwitch);
                }
                else
                {
                    checkLabel.AddCss(FormCssName.FormCheck);
                }

                checkLabel.AddCss(inline, FormCssName.FormCheckInline);
                checkBox.AddCss(FormCssName.FormCheckInput);
                if (label != null)
                {
                    label.CssName.Add(FormCssName.FormCheckLabel);
                }
            }
            else
            {
                checkLabel.AddCss(FormCssName.FormCheck).AddCss(inline, FormCssName.FormCheckInline);
                if (label != null)
                {
                    label.CssName.Add(FormCssName.FormCheckLabel);
                }
            }
        }

        #endregion
    }
}
