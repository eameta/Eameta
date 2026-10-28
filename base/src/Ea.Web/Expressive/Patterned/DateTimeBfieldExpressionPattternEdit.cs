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
using Ea.Data.Expressive.Patterned;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(DateTimeBfieldExpressionPattern))]
    sealed class DateTimeBfieldExpressionPattternEdit : AbstractDateTimeBfieldExpressionPattternEdit<AbstractDateTimeBfield>
    {
        DateTimeBfieldExpressionShortcutSelect edit;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            RelationalExpression relational = (RelationalExpression)Expression;
            Expression left = relational.Left;
            Expression right = relational.Right;

            EntityField field = EntityVariable.GetField(Service<IEntityService>().Configurator, EditExpressionResource, left.As<VariableExpression>().VariableName);
            Bentity bentity = GetBentity(field.Parent.Name);
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(field.Name, out bfield))
            {
                edit.Bfield = (AbstractDateTimeBfield)bfield;
            }

            edit.EditExpressionResource = EditExpressionResource;
            edit.InitialValue = right;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Control CreateRightEdit()
        {
            return edit = new DateTimeBfieldExpressionShortcutSelect();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetRightPostBackValue()
        {
            return edit.GetPostBackValue();
        }
    }
}
