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
using Ea.Expressive;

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
            : base(subscribing.CiteBfield.Id.Xor(TemplateId), subscribing.DependentFields.Entity.Name, DataStatus.Existing, subscribing.DependentFields.Bits, DataTriggerStage.After)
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
            // 冗余字段本身可能是长数据（长文本/二进制），查询引用数据时必须一并加载，
            // 否则回写后会把未加载的值写成空。
            bool includeLob = false;
            foreach (Duality<EntityField, EntityField> fieldPair in subscribing.FieldPairs)
            {
                if (fieldPair.One.IsLob || fieldPair.Two.IsLob)
                {
                    includeLob = true;
                    break;
                }
            }

            // 引用单表按数据标识匹配，字典关联按整数键匹配
            Expression citeCondition;
            if (subscribing.CiteBfield is IntCiteBfield intCiteBfield)
            {
                if (data.IntId == intCiteBfield.TargetBentity.Entity.IntIdEmpty)
                {
                    // 字典数据的整数键为空值，无需回写引用数据
                    return;
                }
                citeCondition = intCiteBfield.EntityIntCite.BuildEq(null, null, data.IntId);
            }
            else
            {
                AbstractSiciteBfield siciteBfield = (AbstractSiciteBfield)subscribing.CiteBfield;
                citeCondition = siciteBfield.EntitySicite.BuildEq(null, null, data.Id);
            }

            List<Edata> redundantTargetDatas = runningContext.Actuator<IDao>()
                .CreateCriteria(subscribing.CiteBfield.Parent.EntityName, includeLob)
                .Add(citeCondition)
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
