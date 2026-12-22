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

using Ea.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 表达式模式，用于提供友好的表达式编辑功能
    /// </summary>
    public interface IExpressionPattern
    {
        /// <summary>
        /// 支持的表达式类型集合（用于快速排除不匹配模式，提高匹配效率）
        /// </summary>
        IEnumerable<Type> SupportTypes { get; }

        /// <summary>
        /// 优先级（数值越大越优先），默认为 0
        /// </summary>
        /// <remarks>
        /// 同一表达式类型下有多个模式同时匹配时，取优先级最高者；优先级相同的模式保持扩展扫描顺序。
        /// 通用/兜底性质的模式应显式声明为较低优先级，避免抢占更具体的模式。
        /// </remarks>
        int Priority => 0;

        /// <summary>
        /// 指定表达式是否匹配当前模式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression);

        /// <summary>
        /// 写入Html格式的友好文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, HtmlWriter writer);

        /// <summary>
        /// 写入友好文本（无格式）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, StringWriter writer);

        /// <summary>
        /// 写入Html格式的友好文本（带显示选项）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <remarks>默认实现忽略显示选项，直接调用不带选项的重载，以兼容已有的模式实现。</remarks>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, HtmlWriter writer, ExpressionDisplayOptions options)
        {
            WriteDisplay(runningContext, resource, flattenedExpression, writer);
        }

        /// <summary>
        /// 写入友好文本（无格式，带显示选项）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        /// <param name="options">显示选项，空引用时按默认选项处理</param>
        /// <remarks>默认实现忽略显示选项，直接调用不带选项的重载，以兼容已有的模式实现。</remarks>
        void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, StringWriter writer, ExpressionDisplayOptions options)
        {
            WriteDisplay(runningContext, resource, flattenedExpression, writer);
        }
    }
}
