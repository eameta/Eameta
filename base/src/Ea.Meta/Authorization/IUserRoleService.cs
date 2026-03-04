using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserRoleService: IService
    {
        /// <summary>
        /// 获取用户的所有角色
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        UserRoles GetRoles(IRunningContext runningContext, DataKey userKey);

        /// <summary>
        /// 释放所有缓存
        /// </summary>
        void ReleaseCache();

        /// <summary>
        /// 释放指定用户的缓存
        /// </summary>
        /// <param name="userKey"></param>
        void ReleaseCache(DataKey userKey);
    }
}
