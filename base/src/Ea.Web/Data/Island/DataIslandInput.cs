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
using Ea.Data;
using Ea.Web.Configuration;
using Ea.Web.UI;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DataIslandInput : Control
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            string paramName = WebConfiguration.GetCurrent(Kernel).DataIslandParamName;

            Comb dataIslandId;
            if (!TryGetDataIslandId(paramName, out dataIslandId))
            {
                return;
            }

            JavascriptBuilder js = new JavascriptBuilder().Append("(function(){")
                .Append("Ea.Island=new Ea.Data.Island(").Comb(dataIslandId).Append(");")
                .Append("})();");
            Script.RegisterAfterJs(js);

            writer.RenderInputHidden(paramName, Plain.Serialize(dataIslandId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paramName"></param>
        /// <param name="dataIslandId"></param>
        /// <returns></returns>
        private bool TryGetDataIslandId(string paramName, out Comb dataIslandId)
        {
            if (IsPostBack)
            {
                if (Form.TryGet(paramName, out dataIslandId))
                {
                    return true;
                }
            }
            else
            {
                if (QueryString.TryGet(paramName, out dataIslandId))
                {
                    return true;
                }
            }

            IDataIsland island = DataIsland;
            if (island != null)
            {
                dataIslandId = island.Id;
                return true;
            }

            dataIslandId = Comb.Empty;
            return false;
        }
    }
}