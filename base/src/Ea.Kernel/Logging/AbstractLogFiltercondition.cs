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

using Ea.Data.Primitive;
using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractLogFiltercondition
    {
        /// <summary>
        /// 备份名（为空表示当前活动日志）
        /// </summary>
        public string BackupName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime Start
        {
            get;
            set;
        } = DateTimeType.Default.MinValue;

        /// <summary>
        /// 
        /// </summary>
        public DateTime End
        {
            get;
            set;
        } = DateTimeType.Default.MaxValue;

        /// <summary>
        /// 本次运行
        /// </summary>
        public bool CurrentRun
        {
            get;
            set;
        }

        /// <summary>
        /// TraceId
        /// </summary>
        public Comb TraceId
        {
            get;
            set;
        }

        /// <summary>
        /// 排序字段
        /// </summary>
        public string OrderField
        {
            get;
            set;
        }

        /// <summary>
        /// 是否逆序排序
        /// </summary>
        public bool OrderDesc
        {
            get;
            set;
        }
    }
}
