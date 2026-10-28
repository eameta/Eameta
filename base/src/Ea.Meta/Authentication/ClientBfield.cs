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

using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication;

/// <summary>
/// 客户端字段（表示访问系统的客户端类型）
/// </summary>
[Bfield(BfieldCategory.Other)]
[XmlSerializable]
[GuidAttribute("4b89a103-a4a2-4cfb-a754-3deb55fbf78b")] //03a1894ba2a4fb4ca7543deb55fbf78b
public class ClientBfield: AbstractTextBfield
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="value"></param>
    /// <param name="formatString"></param>
    /// <returns></returns>
    protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
    {
        if (value is string clientKey && !string.IsNullOrEmpty(clientKey))
        {
            IClient client = ClientManager.GetInstance(runningContext.Kernel).Get(clientKey);
            return client.GetDisplayName(runningContext);
        }
        return base.InnerFormat(runningContext, value, formatString);
    }
}
