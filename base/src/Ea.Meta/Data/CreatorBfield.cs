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
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Auto, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("e1d57403-a11f-4020-a163-356cdf8a1619")] //0374d5e11fa12040a163356cdf8a1619
    public sealed class CreatorBfield : AbstractUserBfield, IAutoBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override bool GetIsInputable(IRunningContext runningContext)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected override void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            data.SetDataKey(EntityBicite, Principal.Current.Identity.UserKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void FillOnAdd(IRunningContext runningContext, Edata data)
        {
            data.SetDataKey(EntityBicite, Principal.Current.Identity.UserKey);
        }
    }
}
