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

using Ea.Web.Css;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.UI
{
    /// <summary>
    /// 仅用于记录表体行运行时生成的属性值
    /// </summary>
    public sealed class TableRow
    {
        private HtmlAttributes attributes;
        private HtmlInlineCssStyle style;
        private CssName cssName;

        /// <summary>
        /// 属性集合
        /// </summary>
        public HtmlAttributes Attributes
        {
            get { return attributes ??= new HtmlAttributes(); }
            set { attributes = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow AddAttribute(HtmlAttribute key, string value)
        {
            Attributes.Add(key, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow AddAttribute(string name, string value)
        {
            Attributes.Add(name, value);
            return this;
        }

        #region 内嵌样式相关

        /// <summary>
        /// 
        /// </summary>
        public HtmlInlineCssStyle Style
        {
            get { return style ??= new HtmlInlineCssStyle(); }
            set { style = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow AddStyle(string name, string value)
        {
            Style.Add(name, value);
            return this;
        }

        /// <summary>
        /// 加入样式，数值单位为rem
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow AddStyle(string name, int value)
        {
            Style.Add(name, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow AddStyle(HtmlStyle key, string value)
        {
            Style.Add(key, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow AddStyle(HtmlStyle key, int value)
        {
            Style.Add(key, value);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public TableRow SetStyleWidthRem(int value)
        {
            if (value > 0)
            {
                Style.Add(HtmlStyle.Width, string.Format("{0}rem", value));
            }

            return this;
        }

        #endregion

        #region 类名相关

        /// <summary>
        /// Css样式名（支持多样式名称）
        /// </summary>
        public CssName CssName
        {
            get
            {
                if (cssName == null)
                {
                    cssName = new CssName();
                }
                return cssName;
            }
            set { cssName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="className"></param>
        /// <returns></returns>
        public TableRow AddCss(string className)
        {
            ArgumentValidation.CheckEmpty(nameof(className), className);
            CssName.Add(className);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public TableRow AddCss(params object[] classNames)
        {
            CssName.Add(classNames);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precondition"></param>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public TableRow AddCss(bool precondition, params object[] classNames)
        {
            if (precondition)
            {
                CssName.Add(classNames);
            }
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="classNames"></param>
        /// <returns></returns>
        public TableRow AddCss(IEnumerable<object> classNames)
        {
            CssName.Add(classNames);
            return this;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <param name="writer"></param>
        internal void AddAll(IRunningContext runningContext, Control control, HtmlWriter writer)
        {
            Attributes.RenderAddAllAttribute(runningContext, control, writer);

            string css = CssName.Execute(runningContext, control);
            if (!string.IsNullOrEmpty(css))
            {
                writer.AddAttribute(HtmlAttribute.Class, css);
            }

            if (!Style.IsEmpty())
            {
                Style.InternalAddAttribute(runningContext, control.Request, writer);
            }
        }
    }
}
