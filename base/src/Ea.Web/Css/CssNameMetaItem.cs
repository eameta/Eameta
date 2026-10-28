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
    [GuidAttribute("f0d67403-c4a8-435e-a43f-879fc6e308e8")] //0374d6f0a8c45e43a43f879fc6e308e8
    public sealed class CssNameMetaItem: CssNameItem
    {
        private Comb value;

        /// <summary>
        /// 
        /// </summary>
        public CssNameMetaItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        internal CssNameMetaItem(Comb value)
        {
            Debug.Assert(value != Comb.Empty);
            this.value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Value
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
            return runningContext.Service<IMetaCssItemService>().Get(Value).DesignPrompt;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        internal override string Execute(IRunningContext runningContext, Control control)
        {
            return runningContext.Service<IMetaCssItemService>().Get(Value).Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override int GetMoreHashCode()
        {
            return Value.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cssNameItem"></param>
        /// <returns></returns>
        protected override bool EqualsMore(CssNameItem cssNameItem)
        {
            return Equals(Value, ((CssNameMetaItem)cssNameItem).Value);
        }
    }
}
