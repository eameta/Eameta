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
using Ea.Data.Computing;
using Ea.Web.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Data.Computing
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class BentityComputingListView : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public bool EnableBentityColumn
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Table grid = Table.CreateFirst();
            Controls.Add(grid);

            grid.ColumnModelComment<BentityComputing>(GetPropertyString<BentityComputing>(nameof(BentityComputing.ModelComment)), null);
            grid.ColumnEvalResource<BentityComputing>(GetString(UsualText.Type), null).AddAllCss(TextCssName.TextCenter);
            if (EnableBentityColumn)
            {
                grid.ColumnDisplayName<BentityComputing>(GetString<Bentity>(), UsualProperty.SOURCE_BENTITY).AddAllCss(TextCssName.TextCenter);
            }

            // 先决条件
            grid.ColumnWith<PropertyExpressionView<BentityComputing>, BentityComputing>(GetPropertyString<BentityComputing>(UsualProperty.SOURCE_CONDITION),
                                                                                                                          delegate(PropertyExpressionView<BentityComputing> view, BentityComputing computing)
                                                                                                                              {
                                                                                                                                  view.PropertyName = UsualProperty.SOURCE_CONDITION;
                                                                                                                                  view.EditExpressionResource = computing.ExpressionResource;
                                                                                                                              });
        }
    }
}
