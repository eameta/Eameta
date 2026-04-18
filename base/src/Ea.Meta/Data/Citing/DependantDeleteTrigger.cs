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
using System.Text;
using Ea.Data.Triggering;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DependantDeleteTrigger : AbstractDataTrigger
    {
        private static readonly Comb TemplateId = Plain.DeserializeComb("0374d662d261834c98be62e6064fd930");

        private readonly BentityDependant dependant;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dependant"></param>
        public DependantDeleteTrigger(BentityDependant dependant)
            : base(dependant.Bentity.Id.Xor(TemplateId), dependant.EntityName, DataStatus.Deleting, null, DataTriggerStage.Before)
        {
            this.dependant = dependant;
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            foreach (BentityRequirement requirement in dependant.Requirements)
            {
                requirement.DeleteAll(runningContext, data);
            }
        }
    }
}
