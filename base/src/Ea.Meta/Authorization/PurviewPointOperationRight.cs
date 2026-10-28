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
    [GuidAttribute("d9d67403-103e-4736-93c1-3d4eca6e51fb")] //0374d6d93e10364793c13d4eca6e51fb
    public sealed class PurviewPointOperationRight : RightItemRight
    {
        /// <summary>
        /// 
        /// </summary>
        public PurviewPointOperationRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purviewPointId"></param>
        public PurviewPointOperationRight(Comb purviewPointId): base(purviewPointId)
        {
        }
    }
}
