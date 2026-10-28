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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.UI.Presentation.Dynamic
{
    /// <summary>
    /// 表动态布局的外观项选项提供器
    /// </summary>
    public interface ITableDynamicPresenceAppearanceItemProvider
    {
        /// <summary>
        /// 获取所有可用的外观项
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parent"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        ICollection<ValueDisplay<Comb>> GetAppearanceItems(IRunningContext runningContext, Control parent, Table table);
    }
}
