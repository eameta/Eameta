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
using Ea.Data.Command;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    sealed class TreeDataCorrectButton: HtmlButton
    {
        private readonly string entityName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public TreeDataCorrectButton(string entityName)
        {
            this.entityName = entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EntityTree entityTree = GetBentity(entityName).Entity.Tree;
            if (entityTree == null || entityTree.FilterSicite != null)
            {
                Visible = false;
                return;
            }

            SetContent(GetString(UsualText.Correct));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            base.OnPostBackEventRaised(eventArgument);

            BentityTreeUtil.RecalculateTreecode(RunningContext, entityName);

            EntityTree entityTree = GetBentity(entityName).Entity.Tree;
            if (entityTree.Spread)
            {
                Transact($"重算树形数据的扩展数据：{entityName}。", trc => entityTree.RecalculateSpread(trc.Actuator<IDao>()));
            }
        }
    }
}
