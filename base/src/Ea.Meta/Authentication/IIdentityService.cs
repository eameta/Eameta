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
using System.Net;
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
        /// 根据登录账号登录，如果已登录（直接返回已有会话 或 先注销旧会话再登录）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <param name="client"></param>
        /// <param name="appendixKey">补充键</param>
        /// <param name="isAuthenticated"></param>
        /// <param name="forceNew"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        Identity Login(IRunningContext runningContext, Comb loginableId, IClient client, string appendixKey, bool isAuthenticated, bool forceNew, IPAddress ip, bool isLocal);

        /// <summary>
        /// 仅根据用户登录，如果已登录直接返回已有会话（注意本方法无需用户有登录账号，仅用于后台执行时模拟身份）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="client"></param>
        /// <param name="appendixKey">补充键</param>
        /// <returns></returns>
        Identity LoginByUser(IRunningContext runningContext, DataKey userKey, IClient client, string appendixKey);

        /// <summary>
        /// 根据指定客户端和API密钥登录
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="apiKey"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        Identity LoginByApiKey(IRunningContext runningContext, IClient client, Comb apiKey, IPAddress ip, bool isLocal);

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
