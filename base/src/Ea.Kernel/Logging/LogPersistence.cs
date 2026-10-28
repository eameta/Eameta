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
    public static class LogPersistence
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_LEVEL = "Level";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_LOGGER = "Logger";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_BRIEF = "Brief";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_MESSAGE = "Message";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_EXCEPTION = "Exception";
        /// <summary>
        /// 补充消息
        /// </summary>
        public const string FIELD_MESSAGE2 = "Message2";
        /// <summary>
        /// 线程唯一标识
        /// </summary>
        public const string FIELD_THREAD_RUN_ID = "ThreadRunId";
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
        /// 
        /// </summary>
        public const string FIELD_META_STORE_TYPE = "MetaStoreType";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_META_ITEM_PATH = "MetaItemPath";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_META_MODEL_SOURCE = "MetaModelSource";
        /// <summary>
        /// 
        /// </summary>
        public const string FIELD_META_MODEL_KEY = "MetaModelKey";
        /// <summary>
        /// 消耗时长
        /// </summary>
        public const string FIELD_TIME_SPAN = "TimeSpan";

        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_THREAD_LENGTH = 30;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_LEVEL_LENGTH = 5;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_LOGGER_LENGTH = 255;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_BRIEF_LENGTH = 200;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_IP_ADDRESS_LENGTH = 45;
        /// <summary>
        /// 
        /// </summary>
        public const int FIELD_META_MODEL_KEY_LENGTH = 500;

        /// <summary>
        /// 
        /// </summary>
        public const string INFO_FIELD_ERROR = "Error";
        /// <summary>
        /// 
        /// </summary>
        public const string INFO_FIELD_FATAL = "Fatal";
    }
}
