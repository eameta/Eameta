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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话历史表规格
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("0e467e03-493a-471f-b697-0a8c56d1717a")] //037e460e3a491f47b6970a8c56d1717a
    public sealed class IdentityHistoryBentitySpec : AbstractIdentityBentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string ReasonBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield ReasonBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LogoutAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
        public DateTimeOffsetHighBfield LogoutAtBfield
        {
            get;
            private set;
        }
    }
}
