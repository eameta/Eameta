using System;
using System.Runtime.InteropServices;
using Ea.Api;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Json;
using Ea.Web.Configuration;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [GuidAttribute("e5d67403-9d5e-4ded-90c7-a4fa7e443e9c")] //0374d6e55e9ded4d90c7a4fa7e443e9c
    public sealed class Logout : AbstractApiHandler<ApiStringReturn, string>
    {
        /// <summary>
        /// 
        /// </summary>
        protected override string Process()
        {
            Comb identityId = Principal.Current.Identity.Id;
            if (identityId == Comb.Empty)
            {
                // 无会话标识，不需要注销会话（比如未登录）
                return identityId.ToString();
            }

            try
            {
                RunningContext.Transact($"手动注销会话：{identityId}。", trc =>
                    {
                        // 
                        trc.Service<IIdentityService>().Delete(trc, identityId, LogoutReason.Logout, null);
                    });
            }
            finally
            {
                // 删除Cookie
                WebConfiguration.GetCurrent(Kernel).Authentication.DeleteIdentityCookie(HttpContext);
            }
            return identityId.ToString();
        }
    }
}