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

using Ea.Globalization;
using Ea.Xml;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [Childfree]
    [HtmlTag(HtmlTag.Input)]
    public abstract class AbstractHtmlInput : AbstractHtmlElementControl, IFormControl
    {
        private readonly HtmlInputType type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        protected AbstractHtmlInput(HtmlInputType type) : base(HtmlTag.Input)
        {
            this.type = type;
        }

        /// <summary>
        /// 类型
        /// </summary>
        public HtmlInputType Type
        {
            get { return type; }
        }

        /// <summary>
        /// 允许空白输入
        /// </summary>
        [XmlIgnoreValue(false)]
        public virtual bool EmptyInputEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 启用默认Css样式名
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool DefaultCssNameEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 启用默认Css样式名
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlInput SetEnableDefaultCssName(bool value)
        {
            DefaultCssNameEnable = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void OnCssNameCreated(Css.CssName value)
        {
            base.OnCssNameCreated(value);

            if (!DefaultCssNameEnable)
            {
                return;
            }

            switch(Type)
            {
                case HtmlInputType.Text:
                case HtmlInputType.Password:
                case HtmlInputType.Number:
                    value.Add(FormCssName.FormControl);
                    break;

                case HtmlInputType.Checkbox:
                case HtmlInputType.Radio:
                    value.Add(FormCssName.FormCheckInput);
                    break;

                case HtmlInputType.File:
                    value.Add(FormCssName.FormControl);
                    break;

                case HtmlInputType.Range:
                    value.Add(FormCssName.FormRange);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText PlaceHolder
        {
            get;
            set;
        }

        /// <summary>
        /// 设置占位文字
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public AbstractHtmlInput SetPlaceHolder(string value)
        {
            PlaceHolder = value;
            return this;
        }

        /// <summary>
        /// 仅用作运行时控制，所以不允许序列化
        /// </summary>
        public bool? PostBackValueEnable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected bool GetEnablePostBackValue()
        {
            if (PostBackValueEnable.HasValue)
            {
                return PostBackValueEnable.Value;
            }

            PostBackValueEnableOptions options;
            return !TryGetOptions(out options) || options.Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributes"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes attributes)
        {
            base.PrepareAttributeJustRender(attributes);

            // number有bug，输入小数点有障碍，而且无法处理空为0等类似处理
            // 所以考虑是否改用text类型
            if (Type != HtmlInputType.None)
            {
                attributes.Add(HtmlAttribute.Type, Type.ToString().ToLower());
            }

            if (PlaceHolder != null)
            {
                string evaluatedPlaceHolder = PlaceHolder.Get(RunningContext);
                if (!string.IsNullOrEmpty(evaluatedPlaceHolder))
                {
                    attributes.Add("placeholder", evaluatedPlaceHolder);
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool FocusInEnable
        {
            get { return Type != HtmlInputType.Hidden; }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class XmlIgnoreDynamicEnableEmptyInput : IXmlIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="xmlProperty"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            public bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object instance, object propertyValue)
            {
                return ((AbstractHtmlInput)instance).EmptyInputEnable == false;
            }
        }

        /// <summary>
        /// 默认初值
        /// </summary>
        internal sealed class XmlIgnoreDynamicInitialValue : IXmlIgnoreDynamicPredict
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="xmlClass"></param>
            /// <param name="xmlProperty"></param>
            /// <param name="instance"></param>
            /// <param name="propertyValue"></param>
            /// <returns></returns>
            public bool Predict(Kernel kernel, XmlClass xmlClass, XmlProperty xmlProperty, object instance, object propertyValue)
            {
                if (propertyValue == null)
                {
                    // null
                    return true;
                }

                Type propertyType = xmlProperty.DataType;
                if (propertyType == BaseTypeUtil.TypeString)
                {
                    // 文本为空值
                    return string.IsNullOrEmpty((string)propertyValue);
                }

                if (propertyType.IsValueType)
                {
                    // 值类型为默认值 default(T)
                    return propertyValue == Activator.CreateInstance(propertyType);
                }

                return false;
            }
        }
    }
}