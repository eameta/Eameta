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

using Ea.Data.Expressive.Normal;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class QueryItemBfieldControl: QueryItemControl
    {
        /// <summary>
        /// 
        /// </summary>
        protected QueryItemBfield QueryItemBfield
        {
            get => (QueryItemBfield)QueryItem;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (DataContext.Contains<BentityRuntimeAccess>())
            {
                BentityRuntimeAccess bentityRuntimeAccess = DataContext.Get<BentityRuntimeAccess>();
                if (!bentityRuntimeAccess.EnsureGet(QueryItemBfield.BfieldName).IsReadable())
                {
                    Visible = false;
                }
            }
        }
    }
}
