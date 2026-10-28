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
using Ea.Customization.Configuration;
using Ea.Extensive;
using Ea.Web.UI;

namespace Ea.Web.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    public abstract class AbstractConfigurationSectionPage<T>: AbstractPageControl where T: Ea.Customization.Configuration.EaConfigurationSection, new()
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(Ea.Data.DataContext parent, Ea.Data.DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(Kernel.Configuration.GetSection<T>(new T().SectionName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(Ea.Data.DataResource parent, Ea.Data.DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<T>();
        }
    }
}
