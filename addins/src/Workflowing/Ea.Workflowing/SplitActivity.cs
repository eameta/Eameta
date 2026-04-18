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
using System.Runtime.InteropServices;
using Ea.Workflowing.Runtime;
using Ea.Xml;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [GuidAttribute("92d77403-70df-4f4f-92a4-ffce8edbd383")] //0374d792df704f4f92a4ffce8edbd383
    public sealed class SplitActivity : AbstractAutomaticActivity
    {
        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.Split;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="workflowRunner"></param>
        /// <param name="instance"></param>
        /// <param name="isInstantiating"></param>
        protected override void OnExecute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
        {
            instance.StartingAt = DateTimeUtil.Now();
            instance.OnComplete();
        }
    }
}