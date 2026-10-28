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
    [GuidAttribute("a3117003-471f-4087-8a17-15d1011b7551")] //037011a31f4787408a1715d1011b7551
    public sealed class AutoNumberCountingSegment: AutoNumberSegment
    {
        private char paddingChar = '0';

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsCountingReference
        {
            get { return false; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        public override char PaddingChar
        {
            get { return paddingChar; }
            set { paddingChar = value; }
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
            return Plain.Serialize(autoNumberContext.Next(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return new string('n', Length);
        }
    }
}
