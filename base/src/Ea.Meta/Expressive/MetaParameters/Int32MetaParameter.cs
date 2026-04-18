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
    [GuidAttribute("87177703-7441-414f-b3b0-22f78bff7dcb")] //0377178741744f41b3b022f78bff7dcb
    public sealed class Int32MetaParameter: AbstractMetaParameter<Int32>
    {
        /// <summary>
        /// 最大值
        /// </summary>
        [XmlIgnoreValue(int.MaxValue)]
        public int UpperLimit
        {
            get;
            set;
        } = Int32.MaxValue;

        /// <summary>
        /// 最小值
        /// </summary>
        [XmlIgnoreValue(int.MinValue)]
        public int LowerLimit
        {
            get; set;
        } = Int32.MinValue;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override object Validate(IRunningContext runningContext, ExpressionContext expressionContext, object value)
        {
            int intValue = (int)value;

            // 确保不大于上限
            if (intValue > UpperLimit)
            {
                return UpperLimit;
            }

            // 确保不小于下限
            if (intValue < LowerLimit)
            {
                return LowerLimit;
            }

            return value;
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return Int32Type.Default;
        }
    }
}
