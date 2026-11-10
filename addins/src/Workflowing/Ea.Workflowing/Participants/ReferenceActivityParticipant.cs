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
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("89667c03-6c1f-4fbd-bd93-84330fe581a7")] //037c66891f6cbd4fbd9384330fe581a7
    public sealed class ReferenceActivityParticipant: ManualActivityParticipant
    {
        /// <summary>
        /// 
        /// </summary>
        public Comb ReferenceActivityId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ManualActivity ReferenceActivity
        {
            get;
            private set;
        }
    }
}
