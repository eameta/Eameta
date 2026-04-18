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

using System.Collections.Generic;
using System.Globalization;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CheckSystemRolesEdit: AbstractCheckBoxList<string>
    {
        /// <summary>
        /// 
        /// </summary>
        public string[] InitialValue
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            List<ControlDataItem<string>> dataItems = new List<ControlDataItem<string>>();
            foreach (SystemRoles role in EnumUtil.GetSingles(typeof(SystemRoles)))
            {
                dataItems.Add(new ControlDataItem<string>(GetString(role), role.ToString()));
            }
            foreach(string entityName in Service<ISystemRoleService>().MemberEntityNames)
            {
                dataItems.Add(new ControlDataItem<string>(GetBentity(entityName).GetDesigningDisplayName(RunningContext), entityName));
            }
            current.SetMulti(dataItems);

            SetCheckBoxListOptions(current, InitialValue);
        }
    }
}
