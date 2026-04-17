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
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DmFiltercondition: AbstractLogFiltercondition
    {
        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataStatus? DataStatus
        {
            get;
            set;
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        sealed class PlainSerializer : AbstractPlainSerializer<DmFiltercondition>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, DmFiltercondition value)
            {
                string[] args = new string[6];
                args[0] = Plain.Serialize(value.CurrentRun);
                args[1] = Plain.Serialize(value.TraceId);
                args[2] = value.BackupName;
                args[3] = Plain.Serialize(value.EntitySn);
                args[4] = Plain.Serialize(value.DataId);
                args[5] = value.DataStatus == null ? "-1" :Plain.SerializeEnum(value.DataStatus);
                return Plain.Serialize(args);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override DmFiltercondition Deserialize(Kernel kernel, string text)
            {
                string[] args = Plain.DeserializeStringArray(text);
                DmFiltercondition condition = new DmFiltercondition();
                condition.CurrentRun = Plain.DeserializeBoolean(args[0]);
                condition.TraceId = Plain.DeserializeComb(args[1]);
                condition.BackupName = args[2];
                condition.EntitySn = Plain.DeserializeInt32(args[3]);
                condition.DataId = Plain.DeserializeComb(args[4]);
                condition.DataStatus = args[5] == "-1" ? null : Plain.DeserializeEnum<DataStatus>(args[5]);
                return condition;
            }
        }

        #endregion
    }
}
