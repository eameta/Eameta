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

using System.Runtime.InteropServices;
using Ea.Authentication.Configuration;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("eed67403-acf9-4784-ae3f-20e63662e11f")] //0374d6eef9ac8447ae3f20e63662e11f
    internal sealed class LoginableSpecializationItemAdd : AbstractLoginableSpecializationItemEdit
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(new LoginableSpecializationItem());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        protected override void Save(object sender, ButtonEventArgs args)
        {
            Collect();
            LoginableSpecializationItem item = DataContext.Get<LoginableSpecializationItem>();
            Collect(item);
            item.UserKey = item.GetUserKeyByLoginable(RunningContext);
            AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
            ac.LoginableSpecialization.Items.Add(item);
            Transact($"设置配置：为“{GetString<AuthenticationConfiguration>()}”添加“{GetString<LoginableSpecializationItem>()}({item.GetLoginableName(RunningContext)})”。", ac.Save);
        }
    }
}