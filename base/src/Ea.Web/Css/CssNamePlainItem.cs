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
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f0d67403-7df6-4e20-b36a-005a793435aa")] //0374d6f0f67d204eb36a005a793435aa
    public sealed class CssNamePlainItem: CssNameItem
    {
        private string value;

        /// <summary>
        /// 
        /// </summary>
        public CssNamePlainItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal CssNamePlainItem(string value)
        {
            Debug.Assert(value != null);
            this.value = value;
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
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDesignPrompt(IRunningContext runningContext)
        {
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        internal override string Execute(IRunningContext runningContext, Control control)
        {
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override int GetMoreHashCode()
        {
            return Value == null ? 0 : Value.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssNameItem"></param>
        /// <returns></returns>
        protected override bool EqualsMore(CssNameItem cssNameItem)
        {
            return Equals(Value, ((CssNamePlainItem)cssNameItem).Value);
        }
    }
}
