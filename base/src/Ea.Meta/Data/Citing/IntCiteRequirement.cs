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
    public sealed class IntCiteRequirement: CiteRequirement<IntCiteBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public IntCiteRequirement(IntCiteBfield bfield)
            : base(bfield, bfield.EntityIntCite.TargetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal override Expression CreateCondition(Edata requireData)
        {
            return VariableExpression.Eq(Bfield.EntityIntCite.LocalIdFieldName, requireData.IntId);
        }

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal override bool Break(Edata requireData, Edata dependantData)
        {
            string idFieldName = Bfield.EntityIntCite.LocalIdFieldName;
            if (dependantData.GetInt32(idFieldName) == requireData.IntId)
            {
                dependantData[idFieldName] = Entity.EMPTY_INT_CITE;
                return true;
            }
            return false;
        }

    }
}
