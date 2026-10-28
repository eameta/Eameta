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
using System;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DateTimeOffsetExpressionDisplayTextPlainAdapter: AbstractExpressionDisplayTextPlainAdapter<DateTimeOffsetExpressionDisplayText>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected override void Write(IRunningContext runningContext, ExpressionResource resource, DateTimeOffsetExpressionDisplayText displayText, StringBuilder writer)
        {
            DateTimeOffset dateTimeOffset = displayText.Value;

            if (dateTimeOffset == DateTimeOffsetType.High.MinValue)
            {
                writer.Append("下限值");
            }
            else if (dateTimeOffset == DateTimeOffsetType.High.MaxValue)
            {
                writer.Append("上限值");
            }
            else
            {
                writer.Append(Plain.Serialize(dateTimeOffset));
            }
        }
    }
}
