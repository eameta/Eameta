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

using Ea.Data.Expressive.Normal;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 整数字段基类
    /// </summary>
    public abstract class AbstractIntegerBfield : AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(IntegerQueryType.Auto)]
        public IntegerQueryType QueryType
        {
            get;
            set;
        } = IntegerQueryType.Auto;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(IntegerFormat.None)]
        public IntegerFormat UsualFormat
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if (UsualFormat == IntegerFormat.FileSizeIec)
            {
                if (value is long int64)
                {
                    return int64.ToFileSizeIec();
                }
                else
                {
                    return ((int)value).ToFileSizeIec();
                }
            }
            return base.InnerFormat(runningContext, value, formatString);
        }
    }
}