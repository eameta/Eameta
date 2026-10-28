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

using System.Globalization;
using Ea.Json;
using Ea.Web.Properties;
using Ea.Web.Script;

namespace Ea.Web.Data
{
    /// <summary>
    /// 动态表格的 Javascript 多语言常量提供者（常量路径：Ea.$$.Data.DynamicTable）
    /// </summary>
    internal sealed class DynamicTableJsLang: AbstractJavascriptNameObjectProvider, IJavascriptAddinLangProvider
    {
        /// <summary>
        /// 常量在 Ea.$$ 中的路径
        /// </summary>
        public override string[] Names
        {
            get { return new string[] { "Data", "DynamicTable" }; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public JsonObject Create(IRunningContext runningContext, CultureInfo culture)
        {
            JsonObject root = new JsonObject()
                .AddValue("ADD_ROW_TIP", Resources.TypeRes_Ea_Web_Data_DynamicTableJsLang_AddRowTip);
            return root;
        }
    }
}
