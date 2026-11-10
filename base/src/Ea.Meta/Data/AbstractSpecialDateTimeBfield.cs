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

namespace Ea.Data
{
    /// <summary>
    /// 系统时间字段基类
    /// </summary>
    public abstract class AbstractSystemDateTimeBfield : AbstractDateTimeOffsetHighBfield, IAutoBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            if (!EntityField.DataType.IsActual(value))
            {
                return string.Empty;
            }

            if (string.IsNullOrEmpty(formatString))
            {
                return ((DateTimeOffset)value).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            }
            return base.InnerFormat(runningContext, value, formatString);
        }
    }
}
