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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Globalization;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 选择弹窗页头的功能按钮（关闭、清空）
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("7c0f4a52-1d3e-4b8e-9a61-2f5d8c1b7e34")] //524a0f7c3e1d8e4b9a612f5d8c1b7e34
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Typography, nameof(TypographyControlTag.Button))]
    public sealed class PickerPopupFunctionButton : HtmlClientButton
    {
        private PickerPopupFunction function = PickerPopupFunction.Close;

        /// <summary>
        /// 功能
        /// </summary>
        [PropertyDesigner(InstantSaving = true)]
        [XmlIgnoreValue(PickerPopupFunction.Close)]
        public PickerPopupFunction Function
        {
            get { return function; }
            set
            {
                if (function == value)
                {
                    return;
                }
                function = value;
                ApplyFunctionAppearance();
            }
        }

        /// <summary>
        /// 创建子控件（在此统一设置设计时与运行时的文案和样式）
        /// </summary>
        protected internal override void CreateChildControls()
        {
            base.CreateChildControls();
            ApplyFunctionAppearance();
        }

        /// <summary>
        /// 应用功能对应的默认文案与样式（允许设计器覆盖）
        /// </summary>
        private void ApplyFunctionAppearance()
        {
            bool isClear = Function == PickerPopupFunction.Clear;

            if (Content == null || Content is EnumText)
            {
                Content = new EnumText(isClear ? UsualText.Clear : UsualText.Close);
            }

            CssName.Remove(BtnCssName.BtnPrimary, BtnCssName.BtnSecondary, BtnCssName.BtnWarning);
            CssName.Add(BtnCssName.Btn, isClear ? BtnCssName.BtnWarning : BtnCssName.BtnSecondary);
            CssName.Add(isClear ? BtnCssName.BtnModalMultiSelectClear : BtnCssName.BtnModalClose);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (Function != PickerPopupFunction.Clear)
            {
                AddAttribute(HtmlAttribute.Onclick, "Ea.closeModal();");
                return;
            }

            // 设计态不能访问数据上下文
            if (IsDesigningControl)
            {
                return;
            }

            if (!DataContext.Contains<MultiplePickerOptions>())
            {
                AddAttribute(HtmlAttribute.Onclick, "Ea.closeModal();");
                return;
            }

            MultiplePickerOptions pickerOptions = DataContext.Get<MultiplePickerOptions>();
            if (string.IsNullOrEmpty(pickerOptions.Picker))
            {
                AddAttribute(HtmlAttribute.Onclick, "Ea.closeModal();");
                return;
            }

            // 清空宿主选择器中的已选数据，并重置弹窗内的勾选状态（不关闭弹窗）
            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("(function(){const p=Ea.getOpener()[")
                .String(pickerOptions.Picker)
                .Append("];if(p&&p.get&&p.unset){const v=p.get().slice(0);for(let i=0;i<v.length;i++){p.unset(v[i]);}}")
                // 清除弹窗表格中的行勾选与高亮，并同步表头全选状态
                .Append("document.querySelectorAll('tbody>tr>td.row-checkbox>input[type=checkbox]').forEach(function(cb){cb.checked=false;cb.indeterminate=false;cb.dispatchEvent(new Event('change',{bubbles:true}));});")
                .Append("document.querySelectorAll('thead>tr>td.row-checkbox>input[type=checkbox]').forEach(function(cb){cb.checked=false;cb.indeterminate=false;});")
                .Append("document.querySelectorAll('tbody>tr.table-active').forEach(function(tr){tr.classList.remove('table-active');});")
                .Append("})();");
            AddAttribute(HtmlAttribute.Onclick, jsBuilder.ToString());
        }

        /// <summary>
        /// 设置功能（快捷方法）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PickerPopupFunctionButton SetFunction(PickerPopupFunction value)
        {
            Function = value;
            return this;
        }

        /// <summary>
        /// 创建功能按钮
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="function"></param>
        /// <returns></returns>
        public static PickerPopupFunctionButton Create(IRunningContext runningContext, PickerPopupFunction function)
        {
            return ControlAnatomy.Create<PickerPopupFunctionButton>(runningContext).SetFunction(function);
        }

        /// <summary>
        /// 在页头右侧补齐功能按钮（已存在同功能按钮时跳过）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="head"></param>
        /// <param name="functions"></param>
        public static void EnsureOnHead(IRunningContext runningContext, MdiHead head, params PickerPopupFunction[] functions)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(head), head);

            HashSet<PickerPopupFunction> existed = new HashSet<PickerPopupFunction>();
            foreach (Control control in head.Right)
            {
                if (control is PickerPopupFunctionButton button)
                {
                    existed.Add(button.Function);
                }
            }

            foreach (PickerPopupFunction function in functions)
            {
                if (existed.Contains(function))
                {
                    continue;
                }
                existed.Add(function);
                head.Right.Add(ControlAnatomy.Create<PickerPopupFunctionButton>(runningContext).SetFunction(function));
            }
        }
    }
}
