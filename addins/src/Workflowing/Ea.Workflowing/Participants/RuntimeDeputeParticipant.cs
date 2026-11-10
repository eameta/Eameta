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
using System.Threading.Tasks;

namespace Ea.Workflowing.Participants
{
    /// <summary>
    /// 运行时指定
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("10807c03-17f8-41ae-82ab-4594dcc85f8a")] //037c8010f817ae4182ab4594dcc85f8a
    public sealed class RuntimeDeputeParticipant : ManualActivityParticipant
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(int.MaxValue)]
        public int UpperLimit
        {
            get;
            set;
        } = int.MaxValue;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(1)]
        public int LowerLimit
        {
            get;
            set;
        } = 1;
    }
}
