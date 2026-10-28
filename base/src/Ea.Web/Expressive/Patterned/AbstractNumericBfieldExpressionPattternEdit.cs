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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    abstract class AbstractNumericBfieldExpressionPattternEdit<TF> : AbstractFieldBfieldExpressionPattternEdit<TF> where TF: AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="operatorSelect"></param>
        protected override void AddOperators(HtmlSelect<RelationalOperator> operatorSelect)
        {
            base.AddOperators(operatorSelect);
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Lt), RelationalOperator.Lt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Le), RelationalOperator.Le));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Gt), RelationalOperator.Gt));
            operatorSelect.Options.Add(new ControlDataItem<RelationalOperator>(GetString(RelationalOperator.Ge), RelationalOperator.Ge));
        }
    }
}
