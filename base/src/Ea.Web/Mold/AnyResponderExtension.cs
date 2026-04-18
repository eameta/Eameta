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
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bbd37403-755d-4310-817e-e1a76579b2f7")] //0374d3bb5d751043817ee1a76579b2f7
    public sealed class AnyResponderExtension : WebFormResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public AnyResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="responderId"></param>
        public AnyResponderExtension(Kernel kernel, Comb responderId) : base(kernel, typeof(Any), responderId)
        {
        }
    }
}
