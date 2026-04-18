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
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("dbd67403-d638-44ad-a62d-8020a6ccf6ac")] //0374d6db38d6ad44a62d8020a6ccf6ac
    public sealed class OperationRight: RightItemExtensiveRight
    {
        /// <summary>
        /// 
        /// </summary>
        public OperationRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        public OperationRight(Comb operationId): base(operationId)
        {
        }
    }
}
