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
using Ea.Expressive;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SiciteRequirement: CiteRequirement<AbstractSiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public SiciteRequirement(AbstractSiciteBfield bfield)
            : base(bfield, bfield.EntitySicite.TargetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal override Expression CreateCondition(Edata requireData)
        {
            return VariableExpression.Eq(Bfield.EntitySicite.LocalIdFieldName, requireData.Id);
        }

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal override bool Break(Edata requireData, Edata dependantData)
        {
            string idFieldName = Bfield.EntitySicite.LocalIdFieldName;
            if (dependantData.GetComb(idFieldName) == requireData.Id)
            {
                dependantData[idFieldName] = Comb.Empty;
                return true;
            }
            return false;
        }
    }
}
