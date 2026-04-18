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

namespace Ea.Workflowing
{
    /// <summary>
    /// 无条件转移
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("18d67403-b5e6-4b22-b229-dd0e3a108405")] //0374d618e6b5224bb229dd0e3a108405
    public sealed class UnconditionalTransition : Transition
    {
        /// <summary>
        /// 
        /// </summary>
        public UnconditionalTransition()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="toActivityId"></param>
        public UnconditionalTransition(Comb toActivityId)
        {
            Id = Comb.NewComb();
            ToActivityId = toActivityId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return runningContext.GetString(GetType());
        }
    }
}
