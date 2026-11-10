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

using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PerformanceFiltercondition: AbstractLogFiltercondition
    {
        /// <summary>
        /// 
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 层级筛选（空表示全部，0 表示仅根跨度）
        /// </summary>
        public int? Level
        {
            get;
            set;
        }

        /// <summary>
        /// 最低耗时（毫秒，0 表示不限制）
        /// </summary>
        public int MinDurationMs
        {
            get;
            set;
        }

        /// <summary>
        /// 是否只看根跨度（每个请求一行）
        /// </summary>
        public bool OnlyRoot
        {
            get;
            set;
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        sealed class PlainSerializer : AbstractPlainSerializer<PerformanceFiltercondition>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, PerformanceFiltercondition value)
            {
                string[] args = new string[7];
                args[0] = value.Comment;
                args[1] = Plain.Serialize(value.CurrentRun);
                args[2] = Plain.Serialize(value.TraceId);
                args[3] = value.BackupName;
                args[4] = value.Level.HasValue ? value.Level.Value.ToString() : String.Empty;
                args[5] = value.MinDurationMs.ToString();
                args[6] = Plain.Serialize(value.OnlyRoot);
                return Plain.Serialize(args);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override PerformanceFiltercondition Deserialize(Kernel kernel, string text)
            {
                string[] args = Plain.DeserializeStringArray(text);
                PerformanceFiltercondition condition = new PerformanceFiltercondition();
                condition.Comment = args[0];
                condition.CurrentRun = Plain.DeserializeBoolean(args[1]);
                condition.TraceId = Plain.DeserializeComb(args[2]);
                condition.BackupName = args[3];
                if (args.Length > 4)
                {
                    int value;
                    condition.Level = int.TryParse(args[4], out value) ? value : (int?)null;
                    condition.MinDurationMs = args.Length > 5 && int.TryParse(args[5], out value) ? value : 0;
                    condition.OnlyRoot = args.Length > 6 && Plain.DeserializeBoolean(args[6]);
                }
                return condition;
            }
        }

        #endregion
    }
}
