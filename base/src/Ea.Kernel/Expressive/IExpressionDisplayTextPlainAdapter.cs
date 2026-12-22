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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public interface IExpressionDisplayTextPlainAdapter
    {
        /// <summary>
        /// 显示文本类型
        /// </summary>
        Type Type
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        void Write(IRunningContext runningContext, ExpressionResource resource, ExpressionDisplayText displayText, StringBuilder writer);

        /// <summary>
        /// 写入友好文本（纯文本，带显示选项）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <remarks>默认实现忽略显示选项，直接调用不带选项的重载，以兼容已有的适配器实现。</remarks>
        void Write(IRunningContext runningContext, ExpressionResource resource, ExpressionDisplayText displayText, StringBuilder writer, ExpressionDisplayOptions options)
        {
            Write(runningContext, resource, displayText, writer);
        }
    }
}
