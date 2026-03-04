using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话服务
    /// </summary>
    public interface IIdentityService: IService
    {
        /// <summary>
        /// 尝试获取指定标识的会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        bool TryGet(IRunningContext runningContext, Comb id, out Identity identity);

        /// <summary>
        /// 根据指定客户端和登录账号创建会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="loginableId"></param>
        /// <param name="loginName"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        Identity CreateByLoginable(IRunningContext runningContext, IClient client, Comb loginableId, string loginName, DataKey userKey);

        /// <summary>
        /// 根据指定客户端和登录账号创建会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="loginableId"></param>
        /// <returns></returns>
        Identity EnsureByLoginable(IRunningContext runningContext, IClient client, Comb loginableId);

        /// <summary>
        /// 根据指定客户端和用户创建会话（即登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="userKey"></param>
        /// <returns></returns>
        Identity EnsureByUser(IRunningContext runningContext, IClient client, DataKey userKey);

        /// <summary>
        /// 根据指定客户端和API密钥创建会话
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="apiKey"></param>
        /// <returns></returns>
        Identity EnsureByApiKey(IRunningContext runningContext, IClient client, Comb apiKey);

        /// <summary>
        /// 删除指定标识的会话
        /// </summary>
        /// <param name="runningContex"></param>
        /// <param name="id"></param>
        /// <param name="reason"></param>
        /// <param name="reasonDetail"></param>
        void Delete(IRunningContext runningContex, Comb id, LogoutReason reason, string reasonDetail);
    }
}
