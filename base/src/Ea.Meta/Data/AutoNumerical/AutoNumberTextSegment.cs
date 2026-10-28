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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a0117003-8ba7-4bce-994e-1026e8070b66")] //037011a0a78bce4b994e1026e8070b66
    public sealed class AutoNumberTextSegment: AutoNumberSegment
    {
        /// <summary>
        /// 
        /// </summary>
        public string Text
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override int Length
        {
            get { return String.IsNullOrEmpty(Text) ? 0 : Text.Length; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <param name="autoNumberContext"></param>
        /// <returns></returns>
        protected override string EvaluateImpl(IRunningContext runningContext, Edata data, DateTime referenceTime, AutoNumberContext autoNumberContext)
        {
            return Text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Text;
        }
    }
}
