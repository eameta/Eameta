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
    [QueryString(PARAM_LOGINABLE, typeof(Comb), true)]
    [GuidAttribute("5e0c7703-1976-4357-b530-4fa45065b47f")] //03770c5e76195743b5304fa45065b47f
    internal sealed class LoginableSpecializationItemModify : AbstractLoginableSpecializationItemEdit
    {
        public const string PARAM_LOGINABLE = "loginable";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(current.Get<AuthenticationConfiguration>().LoginableSpecialization.Items.Get(QueryString.Get<Comb>(PARAM_LOGINABLE)));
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
            AuthenticationConfiguration ac = DataContext.Get<AuthenticationConfiguration>();
            Transact($"修改配置项：修改“{GetString<AuthenticationConfiguration>()}”中的“{GetString<LoginableSpecializationItem>()}({item.GetLoginableName(RunningContext)})”。", ac.Save);
        }
    }
}