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

using Ea.Json;
using Ea.Web.Iconic;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 显示名及值的弹出输入控件基类
    /// </summary>
    public abstract class AbstractValueDisplayPopupInput<T>: Control
    {
        private readonly HtmlInputString valueInput;
        private readonly HtmlInputString displayInput;
        private readonly HtmlClientButton clearButton;
        private readonly HtmlClientButton popupButton;

        /// <summary>
        /// 
        /// </summary>
        public AbstractValueDisplayPopupInput()
        {
            HtmlDiv group = new HtmlDiv().AddCss(InputGroupCssName.InputGroup).AppendTo<HtmlDiv>(Controls);

            group.Controls.Add(valueInput = new HtmlInputString(HtmlInputType.Hidden));
            valueInput.IsShowClientId = true;

            group.Controls.Add(displayInput = new HtmlInputString());
            displayInput.IsShowClientId = true;
            displayInput.AddAttribute(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);

            group.Controls.Add(clearButton = new HtmlClientButton());
            clearButton.SetIcon(Icons.Close).AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl);
            clearButton.IsShowClientId = true;

            group.Controls.Add(popupButton = new HtmlClientButton());
            popupButton.AddCss(BtnCssName.Btn, BtnCssName.BtnFormControl);
            popupButton.IsShowClientId = true;
            SetIcon(popupButton);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual void SetIcon(HtmlClientButton button)
        {
            button.SetIcon(Icons.Menu);
        }

        /// <summary>
        /// 
        /// </summary>
        public T InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual T GetInitialValue()
        {
            return InitialValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual bool IsValueEmpty(T value)
        {
            return Equals(value, default(T));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected abstract string GetDisplay(T value);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected abstract string GetPopupUrl(T value);

        /// <summary>
        /// 
        /// </summary>
        public bool PostBackOnChange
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

            T value = GetInitialValue();

            if (!IsValueEmpty(value))
            {
                valueInput.InitialValue = Kernel.Plain.Serialize(value);
                displayInput.InitialValue = GetDisplay(value);
            }

            JsonObject options = new JsonObject()
                .AddValue("valueInput", valueInput.ClientId)
                .AddValue("displayInput", displayInput.ClientId)
                .AddValue("clearButton", clearButton.ClientId)
                .AddValue("popupButton", popupButton.ClientId)
                .AddValue("popupUrl", GetPopupUrl(value))
                .AddValueIf("postBackOnChange", PostBackOnChange, PostBackOnChange);

            Script.RegisterAfterJs(new JavascriptBuilder().VarEq(ClientId).Append("new Ea.UI.ValueDisplayPopup.Input(").Append(options).Append(");"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetPostBackValue()
        {
            T value;
            string valueString;
            if (valueInput.TryGetPostBackValue(out valueString) && !String.IsNullOrEmpty(valueString))
            {
                value = Kernel.Plain.Deserialize<T>(valueString);
            }
            else
            {
                value = default(T);
            }
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetCurrentValue()
        {
            valueInput.InitialValue = Kernel.Plain.Serialize(GetInitialValue());
            string valueString = valueInput.GetCurrentValue();
            return valueString == null ? default(T) : Kernel.Plain.Deserialize<T>(valueString);
        }
    }
}
