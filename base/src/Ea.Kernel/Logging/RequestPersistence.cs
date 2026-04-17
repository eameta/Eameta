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
using System.Data;
using System.IO;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public static class RequestPersistence
    {
        /// <summary>
        /// 请求开始时间（存储时，直接取代日志时间即可）
        /// </summary>
        public const string FIELD_START = "Start";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_METHOD = "Method";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_PATH = "Path";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_USER_AGENT = "UserAgent";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_REQUEST = "Request";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_RESPONSE = "Response";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_IP_ADDRESS = "IpAddress";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_HTTP_STATUS_CODE = "HttpStatusCode";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_RESPONDER_MOLD_ID = "ResponderMoldId";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_RESPONDER_ID = "ResponderId";
        /// <summary>
        /// 消耗时长
        /// </summary>
        public const string FIELD_TIME_SPAN = "TimeSpan";

        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_METHOD_LENGTH = 30;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_PATH_LENGTH = 500;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_USER_AGENT_LENGTH = 200;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_IP_ADDRESS_LENGTH = 45;
    }
}
