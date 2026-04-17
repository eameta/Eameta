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
    public sealed class RequestFiltercondition: AbstractLogFiltercondition
    {
        /// <summary>
        /// 状态码，-1表示不限制
        /// </summary>
        public int StatusCode
        {
            get;
            set;
        } = -1;

        /// <summary>
        /// 
        /// </summary>
        public string Method
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Path
        {
            get;
            set;
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        sealed class PlainSerializer : AbstractPlainSerializer<RequestFiltercondition>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, RequestFiltercondition value)
            {
                string[] args = new string[8];
                args[0] = value.Path;
                args[1] = Plain.Serialize(value.CurrentRun);
                args[2] = Plain.Serialize(value.TraceId);
                args[3] = value.BackupName;
                args[4] = Plain.Serialize(value.StatusCode);
                args[5] = value.Method;
                args[6] = Plain.Serialize(value.Start);
                args[7] = Plain.Serialize(value.End);
                return Plain.Serialize(args);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override RequestFiltercondition Deserialize(Kernel kernel, string text)
            {
                string[] args = Plain.DeserializeStringArray(text);
                RequestFiltercondition condition = new RequestFiltercondition();
                condition.Path = args[0];
                condition.CurrentRun = Plain.DeserializeBoolean(args[1]);
                condition.TraceId = Plain.DeserializeComb(args[2]);
                condition.BackupName = args[3];
                condition.StatusCode = Plain.DeserializeInt32(args[4]);
                condition.Method = args[5];
                condition.Start = Plain.DeserializeDateTime(args[6]);
                condition.End = Plain.DeserializeDateTime(args[7]);
                return condition;
            }
        }

        #endregion
    }
}
