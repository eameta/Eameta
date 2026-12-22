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
using System.Text;
using Ea.Expressive;

namespace Ea.Data.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    public interface IBfieldExpressionPattern: IExpressionPattern
    {
        /// <summary>
        /// 模板优先级（数值越大越优先），默认为 0
        /// </summary>
        /// <remarks>
        /// 仅用于决定同一业务元素下多个表达式样板的展示顺序，不影响表达式匹配裁决；
        /// 表达式匹配裁决使用 <see cref="IExpressionPattern.Priority"/>。
        /// 字段类型专属的常用模式保持默认 0，通用/兜底模板应显式声明为较低优先级。
        /// </remarks>
        int TemplatePriority => 0;

        /// <summary>
        /// 尝试用给定业务元素来匹配当前模式。匹配时返回真值，并创建表达式样板；否则返回假。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="bfield"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        bool Match(IRunningContext runningContext, ExpressionResource resource, string sourcePrefix, string joinPrefix, Bfield bfield, out Expression template);
    }
}
