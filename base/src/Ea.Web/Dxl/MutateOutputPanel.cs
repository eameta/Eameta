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

using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ea.Xml;
using Ea.Json;
using Ea.Dxl;
using Ea.Web.Api;
using Ea.Api;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MutateOutputPanel : AbstractApiInputOutputPanel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary GetJson()
        {
            Emrs emrs = DataContext.Get<Emrs>();
            return JsonUtil.Serialize(Kernel, true, ApiReturn.Create<ApiEmrReturn, Emrs>(emrs));
        }
    }
}
