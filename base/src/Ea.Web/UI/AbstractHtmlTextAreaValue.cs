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
using Ea.Net;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class AbstractHtmlTextAreaValue<TValue> : AbstractHtmlElementControl, IControlHeight, IFormControl
    {
        private TValue initialValue;
        private bool? postBackValueEnable;

        /// <summary>
        /// 
        /// </summary>
        public AbstractHtmlTextAreaValue()
            : base(HtmlTag.Textarea)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        protected override void OnCssNameCreated(Css.CssName value)
        {
            base.OnCssNameCreated(value);
            value.Add(FormCssName.FormControl);
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public virtual TValue InitialValue
        {
            get { return initialValue; }
            set { initialValue = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool? PostBackValueEnable
        {
            get { return postBackValueEnable; }
            set { postBackValueEnable = value; }
        }

        /// <summary>
        /// 行数
        /// </summary>
        public int Rows
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual int GetRows()
        {
            return Rows > 0 ? Rows : 3;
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
        /// <param name="value"></param>
        protected override void PrepareAttributeJustRender(HtmlAttributes value)
        {
            base.PrepareAttributeJustRender(value);

            value.Add(HtmlAttribute.Name, UniqueId);
            int rows = GetRows();
            if (rows > 0)
            {
                value.Add(HtmlAttribute.Rows, rows.ToString());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderChildren(HtmlWriter writer)
        {
            string valueString;
            if (IsPostBack && GetEnablePostBackValue())
            {
                Form.TryGetString(UniqueId, out valueString);
            }
            else
            {
                valueString = Kernel.Plain.Serialize(InitialValue);
            }

            if (valueString != null)
            {
                HttpUtil.HtmlEncode(valueString, writer);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public TValue GetPostBackValue()
        {
            return Request.Form.Get<TValue>(UniqueId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out TValue value)
        {
            return Request.Form.TryGet(UniqueId, out value);
        }
    }
}
