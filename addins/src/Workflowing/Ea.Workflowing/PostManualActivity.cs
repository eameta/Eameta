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

using Ea.Globalization;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 后加签
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("10ac9c03-3c54-4ac9-b974-a00b6da53315")] //039cac10543cc94ab974a00b6da53315
    public sealed class PostManualActivity : AbstractPrePostManualActivity
    {
        /// <summary>
        /// 模版
        /// </summary>
        public static readonly Comb TemplateId = Comb.NewComb("039ce64cdffe4240bacfa5b46051a0a0");

        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.PostManual;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override MultilingualText GetDisplayNameCandidate()
        {
            return new ObjectMultilingualText(ActivityType.PostManual);
        }
    }
}
