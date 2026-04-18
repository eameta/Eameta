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

using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("ce768203-268f-46f8-9065-eac23ffa49fd")] //038276ce8f26f8469065eac23ffa49fd
    public sealed class SimpleQueryPanelDynamicPresence : AbstractDynamicPresence<SimpleQueryPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, SimpleQueryPanel current)
        {
            if (!parent.DataResource.Items.Contains<QueryConditions>(String.Empty))
            {
                return;
            }

            Kernel kernel = runningContext.Kernel;

            UsualQueryItemControl usualQueryItemControl;
            current.Controls.Add(usualQueryItemControl = new UsualQueryItemControl());

            string entityName = parent.DataResource.Items.Get<QueryConditions>(String.Empty).GetSpec<Bentity>().EntityName;
            foreach(QueryItem queryItem in runningContext.Service<IBentityQueryService>().Get(entityName).Items)
            {
                QueryItemControl control;
                if (QueryItemControlFactory.GetInstance(kernel).TryCreate(kernel, queryItem, out control))
                {
                    control.Inline = true;
                    if (!queryItem.IsShortcut)
                    {
                        control.AddCss(QueryCssName.QueryItemMore);
                    }
                    current.Controls.Add(control);
                }
            }

            // 高级查询
            AdvancedQueryItemControl advancedQueryItemControl;
            current.Controls.Add(advancedQueryItemControl = new AdvancedQueryItemControl());
            advancedQueryItemControl.Inline = true;
            advancedQueryItemControl.AddCss(QueryCssName.QueryItemMore);
        }
    }
}
