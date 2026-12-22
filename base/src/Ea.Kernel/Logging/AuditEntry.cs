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
using Ea.Data;

namespace Ea.Logging
{
    /// <summary>
    /// 审核日志条目
    /// </summary>
    public sealed class AuditEntry
    {
        /// <summary>
        /// 类别
        /// </summary>
        public AuditCategory Category
        {
            get;
            set;
        }

        /// <summary>
        /// 操作类型
        /// </summary>
        public AuditAction Action
        {
            get;
            set;
        }

        /// <summary>
        /// 结果
        /// </summary>
        public AuditResult Result
        {
            get;
            set;
        } = AuditResult.Success;

        /// <summary>
        /// 客户端类型
        /// </summary>
        public AuditClient Client
        {
            get;
            set;
        } = AuditClient.Other;

        /// <summary>
        /// 客户端标识
        /// </summary>
        public string ClientKey
        {
            get;
            set;
        } = String.Empty;

        /// <summary>
        /// 实体标识
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 数据标识
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus? DataStatus
        {
            get;
            set;
        }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity
        {
            get;
            set;
        } = 1;

        /// <summary>
        /// 耗时（毫秒）
        /// </summary>
        public long DurationMs
        {
            get;
            set;
        }

        /// <summary>
        /// 明细
        /// </summary>
        public string Detail
        {
            get;
            set;
        } = String.Empty;

        /// <summary>
        /// 客体类型（Data/Session/Tool/Api/RoleRight/UserRole/Job 等）
        /// </summary>
        public string TargetType
        {
            get;
            set;
        } = String.Empty;

        /// <summary>
        /// 客体标识
        /// </summary>
        public string TargetId
        {
            get;
            set;
        } = String.Empty;

        /// <summary>
        /// 创建一条数据变更审核记录
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="action"></param>
        /// <param name="dataStatus"></param>
        /// <param name="quantity"></param>
        /// <param name="detail"></param>
        /// <returns></returns>
        public static AuditEntry ForData(DataKey dataKey, AuditAction action, DataStatus? dataStatus, int quantity, string detail)
        {
            return new AuditEntry()
            {
                Category = AuditCategory.Data,
                Action = action,
                Result = AuditResult.Success,
                Client = (LogContext.Current.UserKey ?? String.Empty).StartsWith("Job:", StringComparison.Ordinal) ? AuditClient.Job : AuditClient.Web,
                EntitySn = dataKey.EntitySn,
                DataId = dataKey.Id,
                TargetType = "Data",
                TargetId = dataKey.Id.IsEmpty ? String.Empty : dataKey.Id.ToString(),
                DataStatus = dataStatus,
                Quantity = quantity,
                Detail = detail ?? String.Empty
            };
        }

        /// <summary>
        /// 创建一条事件审核记录
        /// </summary>
        /// <param name="category"></param>
        /// <param name="action"></param>
        /// <param name="result"></param>
        /// <param name="client"></param>
        /// <param name="clientKey"></param>
        /// <param name="durationMs"></param>
        /// <param name="detail"></param>
        /// <returns></returns>
        public static AuditEntry ForEvent(AuditCategory category, AuditAction action, AuditResult result, AuditClient client, string clientKey, long durationMs, string detail, string targetType = null, string targetId = null)
        {
            return new AuditEntry()
            {
                Category = category,
                Action = action,
                Result = result,
                Client = client,
                ClientKey = clientKey ?? String.Empty,
                DurationMs = durationMs,
                Detail = detail ?? String.Empty,
                TargetType = targetType ?? String.Empty,
                TargetId = targetId ?? String.Empty
            };
        }
    }
}
