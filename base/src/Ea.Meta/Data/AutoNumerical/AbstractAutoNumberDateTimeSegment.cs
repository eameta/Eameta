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
    public abstract class AbstractAutoNumberDateTimeSegment : AutoNumberSegment
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override int Length
        {
            get { return 2; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override char PaddingChar
        {
            get { return base.PaddingChar; }
            set { base.PaddingChar = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsRightPadded
        {
            get { return base.IsRightPadded; }
            set { base.IsRightPadded = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract DateTimePrecise Precise
        {
            get;
        }
    }
}
