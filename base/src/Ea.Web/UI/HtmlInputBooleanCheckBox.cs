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
    public class HtmlInputBooleanCheckBox: AbstractHtmlInput
    {
        private string markUniqueId;

        /// <summary>
        /// 
        /// </summary>
        public HtmlInputBooleanCheckBox()
            : base(HtmlInputType.Checkbox)
        {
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
        /// 设置初始是否选中
        /// </summary>
        /// <param name="_value"></param>
        /// <returns></returns>
        public HtmlInputBooleanCheckBox SetInitialChecked(bool _value)
        {
            InitialChecked = _value;
            return this;
        }

        /// <summary>
        /// 当前是否选中（根据情况选用处理初始值以及回发值）
        /// </summary>
        /// <returns></returns>
        public bool IsChecked()
        {
            if (TryGetPost(out bool value))
            {
                return value;
            }
            return InitialChecked;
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
        /// 中间状态
        /// </summary>
        public bool Indeterminate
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
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool IsPostBack => base.IsPostBack && Form.Contains(MarkUniqueId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);

            if (IsChecked())
            {
                attributes.Add(HtmlAttribute.Checked, null);
            }

            attributes.Add(HtmlAttribute.Name, UniqueId);

            JavascriptBuilder onclickJs = new JavascriptBuilder($"document.getElementsByName('{MarkUniqueId}')[0].value=(this.checked?'true':'false');");

            if (IsPostBackOnClick && !IsDesigningControl)
            {
                onclickJs.Append(string.IsNullOrEmpty(PostBackJs) ? Script.GetNoneventPostBackJs() : PostBackJs);
            }
            attributes.Add(HtmlAttribute.Onclick, onclickJs.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        private string MarkUniqueId
        {
            get => markUniqueId ??= Control.JoinUniqueId(UniqueId, "0");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            // 呈现隐藏输入框，用于判断当前是否为回发
            writer.RenderInputHidden(MarkUniqueId, Plain.Serialize(IsChecked()));
            if (Indeterminate)
            {
                writer.RenderInbuiltScript(new JavascriptBuilder($"document.getElementsByName('{UniqueId}')[0].indeterminate=true;").ToString());
            }
        }

        /// <summary>
        /// 获取回发值
        /// </summary>
        /// <param name="isChecked"></param>
        /// <returns></returns>
        public bool TryGetPost(out bool isChecked)
        {
            if (Form.TryGet(MarkUniqueId, out bool value))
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
        public static void SetUsualCss(AbstractHtmlContainerElementControl checkLabel, HtmlInputBooleanCheckBox checkBox, HtmlLabel label, bool asSwitch, bool inline)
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
