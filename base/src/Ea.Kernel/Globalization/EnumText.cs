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
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ea.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("91d77403-5a18-4716-a7e1-68beb07f2e65")] //0374d791185a1647a7e168beb07f2e65
    public sealed class EnumText: AbstractText
    {
        private TypedEnum value;

        /// <summary>
        /// 
        /// </summary>
        public EnumText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public EnumText(object value)
        {
            Value = new TypedEnum(value);
        }

        /// <summary>
        /// 
        /// </summary>
        public TypedEnum Value
        {
            get { return value; }
            set { this.value = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        protected override string InnerGet(IRunningContext runningContext, CultureInfo culture)
        {
            return Value == null || Value.Value == null ? null : runningContext.Kernel.Resource.GetString(Value.Value, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesignPrompt(IRunningContext runningContext)
        {
            return InnerGet(runningContext, Thread.CurrentThread.CurrentUICulture);
        }
    }
}
