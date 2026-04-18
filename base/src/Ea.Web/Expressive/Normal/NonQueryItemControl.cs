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

using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 非查询项控件，用于在查询面板中插入其它任意控件
    /// </summary>
    [Children]
    [XmlSerializable]
    [GuidAttribute("399f8a03-8e17-4d01-a151-a53772d285ba")] //038a9f39178e014da151a53772d285ba
    [ControlTag(ControlTag.Query)]
    public sealed class NonQueryItemControl: AbstractQueryItemControl
    {
        /// <summary>
        /// 主体区
        /// </summary>
        [Children]
        public override ControlCollection Body
        {
            get => base.Body;
        }
    }
}
