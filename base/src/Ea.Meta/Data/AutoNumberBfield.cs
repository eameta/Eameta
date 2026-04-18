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
using Ea.Data.AutoNumerical;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 自动编号字段
    /// </summary>
    [Bfield(BfieldCategory.Normal)]
    [XmlSerializable]
    [GuidAttribute("7fda6c03-d0ed-4678-bb3e-64ed1af0e617")] //036cda7fedd07846bb3e64ed1af0e617
    public sealed class AutoNumberBfield : AbstractTextBfield
    {
        /// <summary>
        /// 模版
        /// </summary>
        public string Pattern
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override bool GetIsInputable(IRunningContext runningContext)
        {
            return false;
        }
    }
}