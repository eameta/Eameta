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
    /// 审核日志的字段与常量
    /// </summary>
    public static class AuditPersistence
    {
        /// <summary>
        /// 实体标识（表序号）
        /// </summary>
        public const string FIELD_ENTITY = "Entity";
        /// <summary>
        /// 数据标识（无具体数据时为空）
        /// </summary>
        public const string FIELD_DATA_ID = "DataId";
        /// <summary>
        /// 数据状态（仅增删改有值）
        /// </summary>
        public const string FIELD_DATA_STATUS = "DataStatus";
        /// <summary>
        /// 操作类型
        /// </summary>
        public const string FIELD_ACTION = "Action";
        /// <summary>
        /// 数量（增删改为 1，导入/导出/打印为涉及的数据行数）
        /// </summary>
        public const string FIELD_QUANTITY = "Quantity";
        /// <summary>
        /// 细节
        /// </summary>
        public const string FIELD_DETAIL = "Detail";
        /// <summary>
        /// 类别
        /// </summary>
        public const string FIELD_CATEGORY = "Category";
        /// <summary>
        /// 结果
        /// </summary>
        public const string FIELD_RESULT = "Result";
        /// <summary>
        /// 客户端类型
        /// </summary>
        public const string FIELD_CLIENT = "Client";
        /// <summary>
        /// 客户端标识
        /// </summary>
        public const string FIELD_CLIENT_KEY = "ClientKey";
        /// <summary>
        /// 耗时（毫秒）
        /// </summary>
        public const string FIELD_DURATION = "Duration";
        /// <summary>
        /// 客户端标识长度
        /// </summary>
        public const int FIELD_CLIENT_KEY_LENGTH = 50;
        /// <summary>
        /// 客体类型（Data/Session/Tool/Api/RoleRight/UserRole/Job 等）
        /// </summary>
        public const string FIELD_TARGET_TYPE = "TargetType";
        /// <summary>
        /// 客体标识
        /// </summary>
        public const string FIELD_TARGET_ID = "TargetId";
        /// <summary>
        /// 客体类型长度
        /// </summary>
        public const int FIELD_TARGET_TYPE_LENGTH = 50;
        /// <summary>
        /// 客体标识长度
        /// </summary>
        public const int FIELD_TARGET_ID_LENGTH = 200;
    }
}
