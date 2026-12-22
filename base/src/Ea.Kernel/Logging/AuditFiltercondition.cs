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

using Ea.Data;
using Ea.PlainSerialization;
using System;

namespace Ea.Logging
{
    /// <summary>
    /// 审核日志的查询条件
    /// </summary>
    public class AuditFiltercondition : AbstractLogFiltercondition
    {
        /// <summary>
        /// 表序号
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
        /// 操作类型
        /// </summary>
        public AuditAction? Action
        {
            get;
            set;
        }

        /// <summary>
        /// 类别
        /// </summary>
        public AuditCategory? Category
        {
            get;
            set;
        }

        /// <summary>
        /// 结果
        /// </summary>
        public AuditResult? Result
        {
            get;
            set;
        }

        /// <summary>
        /// 客户端类型
        /// </summary>
        public AuditClient? Client
        {
            get;
            set;
        }

        /// <summary>
        /// 客体类型
        /// </summary>
        public string TargetType
        {
            get;
            set;
        }

        /// <summary>
        /// 主体账号
        /// </summary>
        public string UserKey
        {
            get;
            set;
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        sealed class PlainSerializer : AbstractPlainSerializer<AuditFiltercondition>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, AuditFiltercondition value)
            {
                string[] args = new string[12];
                args[0] = Plain.Serialize(value.CurrentRun);
                args[1] = Plain.Serialize(value.TraceId);
                args[2] = value.BackupName;
                args[3] = Plain.Serialize(value.EntitySn);
                args[4] = Plain.Serialize(value.DataId);
                args[5] = value.DataStatus == null ? "-1" : Plain.SerializeEnum(value.DataStatus);
                args[6] = value.Action == null ? "-1" : Plain.SerializeEnum(value.Action);
                args[7] = value.Category == null ? "-1" : Plain.SerializeEnum(value.Category);
                args[8] = value.Result == null ? "-1" : Plain.SerializeEnum(value.Result);
                args[9] = value.Client == null ? "-1" : Plain.SerializeEnum(value.Client);
                args[10] = value.TargetType ?? String.Empty;
                args[11] = value.UserKey ?? String.Empty;
                return Plain.Serialize(args);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override AuditFiltercondition Deserialize(Kernel kernel, string text)
            {
                string[] args = Plain.DeserializeStringArray(text);
                AuditFiltercondition condition = new AuditFiltercondition();
                condition.CurrentRun = Plain.DeserializeBoolean(args[0]);
                condition.TraceId = Plain.DeserializeComb(args[1]);
                condition.BackupName = args[2];
                condition.EntitySn = Plain.DeserializeInt32(args[3]);
                condition.DataId = Plain.DeserializeComb(args[4]);
                condition.DataStatus = args[5] == "-1" ? null : Plain.DeserializeEnum<DataStatus>(args[5]);
                condition.Action = args.Length > 6 && args[6] != "-1" ? Plain.DeserializeEnum<AuditAction>(args[6]) : (AuditAction?)null;
                condition.Category = args.Length > 7 && args[7] != "-1" ? Plain.DeserializeEnum<AuditCategory>(args[7]) : (AuditCategory?)null;
                condition.Result = args.Length > 8 && args[8] != "-1" ? Plain.DeserializeEnum<AuditResult>(args[8]) : (AuditResult?)null;
                condition.Client = args.Length > 9 && args[9] != "-1" ? Plain.DeserializeEnum<AuditClient>(args[9]) : (AuditClient?)null;
                condition.TargetType = args.Length > 10 ? args[10] : null;
                condition.UserKey = args.Length > 11 ? args[11] : null;
                return condition;
            }
        }

        #endregion
    }
}
