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
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Xml;

namespace Ea.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("df177703-5c89-4c66-821d-abe49d186373")] //037717df895c664c821dabe49d186373
    public sealed class DateTimeMetaParameter : AbstractMetaParameter<DateTime>
    {
        /// <summary>
        /// 最大值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictDateTimeMax))]

        public DateTime UpperLimit
        {
            get;
            set;
        } = DateTimeType.Default.MaxValue;

        /// <summary>
        /// 最小值
        /// </summary>
        [XmlIgnoreDynamic(typeof(XmlIgnoreDynamicPredictDateTimeMin))]
        public DateTime LowerLimit
        {
            get; set;
        } = DateTimeType.Default.MinValue;

        /// <summary>
        /// 
        /// </summary>
        public override DateTime DefaultValue { get; set; } = DateTimeType.Default.MinValue;

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return DateTimeType.Default;
        }
    }
}
