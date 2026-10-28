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
using Ea.Expressive;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BiciteRequirement : CiteRequirement<AbstractBiciteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="require"></param>
        public BiciteRequirement(AbstractBiciteBfield bfield, string require)
            : base(bfield, require)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal override Expression CreateCondition(Edata requireData)
        {
            return Expression.And(VariableExpression.Eq(Bfield.EntityBicite.LocalIdFieldName, requireData.Id),
                                         VariableExpression.Eq(Bfield.EntityBicite.LocalTargetFieldName, requireData.EntitySn));
        }

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal override bool Break(Edata requireData, Edata dependantData)
        {
            string idFieldName = Bfield.EntityBicite.LocalIdFieldName;
            string targetFieldName = Bfield.EntityBicite.LocalTargetFieldName;
            if (dependantData.GetComb(idFieldName) == requireData.Id
                 && dependantData.GetInt32(targetFieldName) == requireData.EntitySn)
            {
                dependantData[idFieldName] = Comb.Empty;
                dependantData[targetFieldName] = 0;
                return true;
            }
            return false;
        }
    }
}