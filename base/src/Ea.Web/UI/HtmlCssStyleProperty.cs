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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("acd77403-e5c9-4563-9b95-af3486f96a41")] //0374d7acc9e563459b95af3486f96a41
    public sealed class HtmlCssStyleProperty
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlCssStyleProperty()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public HtmlCssStyleProperty(string name, string value)
        {
            Name = name;
            Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public HtmlCssStyleProperty(HtmlStyle name, string value)
        {
            EnumName = name;
            Name = HtmlWriter.GetStyleName(name);
            Value = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public HtmlStyle EnumName
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 所属组标识
        /// </summary>
        public Comb GroupId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="builder"></param>
        internal void InternalWrite(IRunningContext runningContext, HttpRequest httpRequest, StringBuilder builder)
        {
            builder.Append(Name ?? HtmlWriter.GetStyleName(EnumName)).Append(':').Append(CssParser.InternalProcessUrl(runningContext, httpRequest, Value));
        }
    }
}