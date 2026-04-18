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
using Ea.Data;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class OrgBelongingCalculator : AbstractOrgCalculator
    {
        private readonly OrgSpecification orgSpecification;
        private readonly IEnumerable<string> memberEntityNames;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orgSpecification"></param>
        /// <param name="memberEntityNames"></param>
        public OrgBelongingCalculator(OrgSpecification orgSpecification, IEnumerable<string> memberEntityNames)
        {
            this.orgSpecification = orgSpecification;
            this.memberEntityNames = memberEntityNames;
        }

        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="runningContext"></param>
        public void Calculate(IRunningContext runningContext)
        {
            IDao dao = runningContext.Actuator<IDao>();

            // 清空关系表
            dao.ClearUp(orgSpecification.EntityName);

            // 写入直接归属关系
            foreach (OrgBelonging belonging in orgSpecification.Belongings)
            {
                InsertDirectJoin(dao, orgSpecification.Entity, orgSpecification.FromCite, orgSpecification.ToCite, belonging.Entity, belonging.FromJoinSequence, null, belonging.ToJoinSequence, null, null, null);
            }

            // 计算出传递的归属关系
            SpreadIndirectJoin(dao, orgSpecification.Entity, orgSpecification.FromCite, orgSpecification.ToCite);

            // 写入自己归属自己的关系
            foreach (string memberEntityName in memberEntityNames)
            {
                Entity memberEntity = dao.EntityConfigurator.Get(memberEntityName);
                InsertSelfJoin(dao, orgSpecification.FromCite, orgSpecification.ToCite, null, memberEntity, null);
            }
        }
    }
}
