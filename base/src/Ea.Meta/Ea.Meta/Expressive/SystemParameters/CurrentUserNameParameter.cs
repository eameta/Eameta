using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Primitive;

namespace Ea.Expressive.SystemParameters
{
    /// <summary>
    /// 当前用户名
    /// </summary>
    public sealed class CurrentUserNameParameter : AbstractStringParameter
    {
        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Identity identity = Principal.Current.Identity;
            if (identity.UserKey.IsEmpty)
            {
                // 非用户则使用登录名
                return Inquiry.GetToken(runningContext, identity.LoginableKey);
            }

            if (Inquiry.TryGetToken(runningContext, Principal.Current.Identity.UserKey, out string token))
            {
                return token;
            }
            return string.Empty;
        }
    }
}
