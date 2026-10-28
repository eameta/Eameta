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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 身份认证结果
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c6d37403-3119-4879-946c-124a13dcc954")] //0374d3c619317948946c124a13dcc954
    public sealed class AuthenticatingResult
    {
        /// <summary>
        /// 
        /// </summary>
        public AuthenticatingResult()
        {
        }

        /// <summary>
        /// 身份认证结果
        /// </summary>
        /// <param name="success"></param>
        /// <param name="loginableId"></param>
        /// <param name="loginName"></param>
        /// <param name="userKey"></param>
        /// <param name="clientKey"></param>
        /// <param name="reason"></param>
        private AuthenticatingResult(bool success, Comb loginableId, string loginName, DataKey userKey, string clientKey, string reason)
        {
            Success = success;
            LoginableId = loginableId;
            LoginName = loginName;
            UserKey = userKey;
            ClientKey = clientKey;
            Reason = reason;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Success
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Failure
        {
            get { return !Success; }
        }

        /// <summary>
        /// 身份或会话标识
        /// </summary>
        public Comb IdentityId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb LoginableId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LoginName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey UserKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ClientKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Reason
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityQueryStringName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginableId"></param>
        /// <param name="loginName"></param>
        /// <param name="userKey"></param>
        /// <param name="clientKey"></param>
        /// <returns></returns>
        public static AuthenticatingResult CreateSuccess(Comb loginableId, string loginName, DataKey userKey, string clientKey)
        {
            ArgumentValidation.CheckEmpty(nameof(loginableId), loginableId);
            ArgumentValidation.CheckEmpty(nameof(loginName), loginName);
            return new AuthenticatingResult(true, loginableId, loginName, userKey, clientKey, null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reason"></param>
        /// <returns></returns>
        public static AuthenticatingResult CreateFailure(string reason)
        {
            return new AuthenticatingResult(false, Comb.Empty, null, DataKey.Empty, null, reason);
        }
    }
}
