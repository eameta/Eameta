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
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 内联Css样式，作为style属性内嵌入对象标记中
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b0d77403-53e8-41c7-97c0-7da88d008719")] //0374d7b0e853c74197c07da88d008719
    public sealed class HtmlInlineCssStyle: IXmlIgnoreDynamic
    {
        private HtmlCssStylePropertyCollection properties;
        private HtmlCssStylePropertyGroupCollection groups;

        /// <summary>
        /// 属性集合
        /// </summary>
        public HtmlCssStylePropertyCollection Properties
        {
            get { return properties ??= new HtmlCssStylePropertyCollection(); }
        }

        /// <summary>
        /// 属性组集合
        /// </summary>
        public HtmlCssStylePropertyGroupCollection Groups
        {
            get { return groups ??= new HtmlCssStylePropertyGroupCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsEmpty()
        {
            return properties == null || properties.Count == 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlInlineCssStyle Add(string name, string value)
        {
            ArgumentValidation.CheckEmpty(nameof(value), name);
            ArgumentValidation.CheckNull(nameof(value), value);
            Properties.Add(new HtmlCssStyleProperty(name, value));
            return this;
        }

        /// <summary>
        /// 加入样式，数值单位为rem
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlInlineCssStyle Add(string name, int value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            Properties.Add(new HtmlCssStyleProperty(name, string.Concat(value, "rem")));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlInlineCssStyle Add(HtmlStyle name, string value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            Properties.Add(new HtmlCssStyleProperty(name, value));
            return this;
        }

        /// <summary>
        /// 加入样式，数值单位为rem
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public HtmlInlineCssStyle Add(HtmlStyle name, int value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            Properties.Add(new HtmlCssStyleProperty(name, string.Concat(value, "rem")));
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            Properties.Clear();
            Groups.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="writer"></param>
        internal void InternalAddAttribute(IRunningContext runningContext, HttpRequest httpRequest, HtmlWriter writer)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(writer);
#endif
            if (properties != null)
            {
                writer.AddAttribute(HtmlAttribute.Style, properties.GetStyle(runningContext, httpRequest));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesignPrompt(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (IsEmpty())
            {
                return runningContext.GetString(UsualText.EmptyBrackets);
            }

            return string.Format("{0}项，{1}组", Properties.Count, Groups.Count + 1);
        }

        #region IXmlIgnoreDynamic.IsXmlIgnore

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty();
        }

        #endregion
    }
}