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
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e4d57403-aa98-414f-b779-c6cd73c8839a")] //0374d5e498aa4f41b779c6cd73c8839a
    public sealed class CssNameEnumItem: CssNameItem
    {
        private TypedEnum typedValue;

        /// <summary>
        /// 
        /// </summary>
        public CssNameEnumItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal CssNameEnumItem(object value)
        {
#if DEBUG
            Debug.AssertIsNotNull(value);
#endif
            typedValue = new TypedEnum(value);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public object Value
        {
            get { return typedValue == null ? null : typedValue.Value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public TypedEnum TypedValue
        {
            get { return typedValue; }
            set { typedValue = value; }
        }

        /// <summary>
        /// 获取设计提示
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesignPrompt(IRunningContext runningContext)
        {
            return Value == null ? null : runningContext.Kernel.Resource.GetString(Value) ?? Value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        internal override string Execute(IRunningContext runningContext, Control control)
        {
            if (Value == null || (control.IsDesigningControl && ContainsDesigningCssName(Value)))
            {
                // 忽略不适合在设计时呈现的样式，如：collapse
                return null;
            }

            EnumCssName enumCssName;
            if (EnumCssName.GetHelper(runningContext.Kernel).TryGetByValue(Value, out enumCssName))
            {
                return enumCssName.Name;
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private bool ContainsDesigningCssName(object value)
        {
            return CollapseCssName.Collapse.Equals(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override int GetMoreHashCode()
        {
            return TypedValue == null ? 0 : TypedValue.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssNameItem"></param>
        /// <returns></returns>
        protected override bool EqualsMore(CssNameItem cssNameItem)
        {
            return Equals(TypedValue, ((CssNameEnumItem)cssNameItem).TypedValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="precondition"></param>
        /// <returns></returns>
        public static CssNameEnumItem Create(object value, Expression precondition)
        {
            CssNameEnumItem item = new CssNameEnumItem();
            item.TypedValue = new TypedEnum(value);
            item.Precondition = precondition;
            return item;
        }
    }
}
