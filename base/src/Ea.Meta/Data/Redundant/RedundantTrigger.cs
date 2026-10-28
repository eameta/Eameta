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
using Ea.Data.Command;
using Ea.Data.Triggering;

namespace Ea.Data.Redundant
{
    /// <summary>
    /// 
    /// </summary>
    sealed class RedundantTrigger : AbstractDataTrigger
    {
        private static readonly Comb TemplateId = Plain.DeserializeComb("037cf24f89e00f4c9c9bbc21628a9f90");

        private readonly RedundantSubscribing subscribing;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subscribing"></param>
        public RedundantTrigger(RedundantSubscribing subscribing)
            : base(subscribing.SiciteBfield.Id.Xor(TemplateId), subscribing.SiciteBfield.TargetBentity.EntityName, DataStatus.Existing, subscribing.DependentFields.Bits, DataTriggerStage.After)
        {
            this.subscribing = subscribing;
        }

        /// <summary>
        /// 触发
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            List<Edata> redundantTargetDatas = runningContext.Actuator<IDao>()
                .CreateCriteria(subscribing.SiciteBfield.Parent.EntityName)
                .Add(subscribing.SiciteBfield.EntitySicite.BuildEq(null, null, data.Id))
                .List();
            
            foreach(Edata redundantTargetData in redundantTargetDatas)
            {
                subscribing.AssignTo(data, redundantTargetData);
                if (redundantTargetData.IsUpdated())
                {
                    EdataModifyCommand.Execute(runningContext, redundantTargetData);
                }
            }
        }
    }
}
